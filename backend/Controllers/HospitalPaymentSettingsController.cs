using System;
using System.Linq;
using System.Data;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AuthDemo.Data;
using AuthDemo.Models;
using AuthDemo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AuthDemo.Controllers;

public class CreateHospitalPaymentSettingsDto
{
    [Required, MaxLength(150)] public string MerchantName { get; set; } = "";
    [Required, RegularExpression("^(Test|Live)$")] public string Mode { get; set; } = "Test";
    [Required, MaxLength(500)] public string AppId { get; set; } = "";
    [Required, MaxLength(1000)] public string SecretKey { get; set; } = "";
    [MaxLength(200)] public string? CredentialReference { get; set; }
}

public class UpdateHospitalPaymentSettingsDto
{
    [Required, MaxLength(150)] public string MerchantName { get; set; } = "";
    [Required, RegularExpression("^(Test|Live)$")] public string Mode { get; set; } = "Test";
    public bool IsEnabled { get; set; }
    [MaxLength(200)] public string? CredentialReference { get; set; }
    [MaxLength(500)] public string? AppId { get; set; }
    [MaxLength(1000)] public string? SecretKey { get; set; }
}

public class TestHospitalCashfreeCredentialsDto
{
    [Required, RegularExpression("^(Test|Live)$")] public string Mode { get; set; } = "Test";
    [Range(1, int.MaxValue)] public int? CredentialId { get; set; }
    [MaxLength(100), RegularExpression("^[a-zA-Z0-9_-]+$")]
    public string? OrderId { get; set; }
}

[ApiController]
[Route("api/hospital/payment-settings")]
[Authorize(Roles = "Admin")]
public class HospitalPaymentSettingsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly CashfreeCredentialStore _credentialStore;
    private readonly IHttpClientFactory _httpClientFactory;

    public HospitalPaymentSettingsController(AppDbContext db, IConfiguration configuration,
        CashfreeCredentialStore credentialStore, IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _configuration = configuration;
        _credentialStore = credentialStore;
        _httpClientFactory = httpClientFactory;
    }

    private bool IsFinancialEnvironmentAllowed(string mode)
    {
        var server = _configuration["Payments:SandboxIsolation:Server"]?.Trim();
        var database = _configuration["Payments:SandboxIsolation:Database"]?.Trim();
        var hasServer = !string.IsNullOrWhiteSpace(server);
        var hasDatabase = !string.IsNullOrWhiteSpace(database);
        if (hasServer != hasDatabase) return false;
        if (!hasServer) return mode == "Live";
        if (mode != "Test") return false;
        var connection = _db.Database.GetDbConnection();
        return string.Equals(server, connection.DataSource, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(database, connection.Database, StringComparison.OrdinalIgnoreCase);
    }

    // Hospital ownership must be verified separately
    // from the Admin role.
    // Configure:
    // MerchantOwners:Hospitals:<hospitalId>:UserId
    private async Task<int?> GetOwnedHospitalIdAsync(CancellationToken ct)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
            return null;

        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, ct);

        if (user == null ||
            !user.IsActive ||
            user.Role != "Admin")
            return null;

        // Convert handles both int and int? HospitalId.
        var hospitalId = Convert.ToInt32(user.HospitalId);

        if (hospitalId <= 0)
            return null;

        var ownerKey =
            $"MerchantOwners:Hospitals:{hospitalId}:UserId";

        if (!int.TryParse(
            _configuration[ownerKey], out var ownerId))
            return null;

        return ownerId == userId ? hospitalId : null;
    }

    private IQueryable<CashfreeMerchantCredential> Credentials(int hospitalId) => _db.CashfreeMerchantCredentials
        .Where(x => x.MerchantType == CashfreeMerchantCredential.MerchantTypeHospital && x.HospitalId == hospitalId);

    private Task<CashfreeMerchantCredential?> Active(int hospitalId, string mode, CancellationToken ct) =>
        Credentials(hospitalId).SingleOrDefaultAsync(x => x.Mode == mode && x.IsActive && x.IsVerified && x.RetiredAt == null, ct);

    private Task<HospitalMerchantSetting?> Setting(int hospitalId, CancellationToken ct) =>
        _db.HospitalMerchantSettings.SingleOrDefaultAsync(x => x.HospitalId == hospitalId, ct);

    private void Audit(int hospitalId, string action, string details)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actorId)) return;
        var now = DateTime.UtcNow;
        _db.AuditLogs.Add(new AuditLog
        {
            UserId = actorId,
            UserName = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name ?? "Hospital Owner",
            Role = "Admin",
            ClinicId = hospitalId,
            Action = action,
            SystemAction = details,
            IsLoginActivity = false,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            Browser = Request.Headers.UserAgent.ToString(),
            Timestamp = now,
            LoginTime = now
        });
    }

    private async Task<CashfreeMerchantCredential> Stage(int hospitalId, string mode, string appId, string secretKey, CancellationToken ct)
    {
        mode = PaymentModePolicy.NormalizeMode(mode);
        var version = (await Credentials(hospitalId).Where(x => x.Mode == mode).MaxAsync(x => (int?)x.Version, ct) ?? 0) + 1;
        var now = DateTime.UtcNow;
        var credential = new CashfreeMerchantCredential
        {
            MerchantType = CashfreeMerchantCredential.MerchantTypeHospital,
            HospitalId = hospitalId,
            Mode = mode,
            Version = version,
            EncryptedAppId = _credentialStore.EncryptAppId(appId.Trim()),
            EncryptedSecretKey = _credentialStore.EncryptSecretKey(secretKey.Trim()),
            IsActive = false,
            IsVerified = false,
            CreatedAt = now,
            UpdatedAt = now
        };
        _db.CashfreeMerchantCredentials.Add(credential);
        return credential;
    }

    private static void ResetVerification(HospitalMerchantSetting setting)
    {
        setting.IsEnabled = false;
        setting.IsCredentialVerified = false;
        setting.LastCredentialVerifiedAt = null;
        setting.CredentialVerificationMessage = null;
        setting.DeactivatedAt = DateTime.UtcNow;
    }

    private static void ResetKyc(HospitalMerchantSetting setting)
    {
        setting.KycStatus = HospitalMerchantSetting.KycNotStarted;
        setting.ProviderMerchantAccountId = null;
        setting.KycNotes = null;
        setting.KycSubmittedAt = null;
        setting.KycReviewedAt = null;
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var ownedHospitalId = await GetOwnedHospitalIdAsync(ct);
        if (!ownedHospitalId.HasValue) return Forbid();
        var hospitalId = ownedHospitalId.Value;
        var setting = await Setting(hospitalId, ct);
        if (setting == null || setting.Provider != "Cashfree")
            return Ok(new { exists = false, hospitalId, provider = "Cashfree", merchantName = "Hospital Owner", mode = "Test", isEnabled = false, credentialConfigured = false });
        return Ok(new
        {
            exists = true,
            setting.Id,
            setting.HospitalId,
            setting.Provider,
            setting.MerchantName,
            setting.Mode,
            setting.IsEnabled,
            setting.KycStatus,
            setting.ProviderMerchantAccountId,
            setting.KycSubmittedAt,
            setting.KycReviewedAt,
            setting.CredentialReference,
            credentialConfigured = await Credentials(hospitalId).AnyAsync(x => x.Mode == setting.Mode && x.RetiredAt == null, ct),
            setting.IsCredentialVerified,
            setting.LastCredentialVerifiedAt,
            setting.CredentialVerificationMessage,
            setting.UpdatedAt
        });
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [HttpGet("credentials")]
    public async Task<IActionResult> GetCredentials(CancellationToken ct)
    {
        var ownedHospitalId = await GetOwnedHospitalIdAsync(ct);
        if (!ownedHospitalId.HasValue) return Forbid();
        var hospitalId = ownedHospitalId.Value;
        var rows = await Credentials(hospitalId).AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
        return Ok(rows.Select(x => new {
            x.Id,
            x.Mode,
            x.Version,
            maskedAppId = Mask(x.EncryptedAppId),
            x.IsActive,
            x.IsVerified,
            x.LastVerifiedAt,
            x.VerificationMessage,
            x.CreatedAt,
            x.ActivatedAt,
            x.RetiredAt
        }));
    }

    private string Mask(string encrypted)
    {
        try { return _credentialStore.MaskAppId(_credentialStore.DecryptAppId(encrypted)); }
        catch (CryptographicException) { return "Unavailable"; }
        catch (InvalidOperationException) { return "Unavailable"; }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHospitalPaymentSettingsDto dto, CancellationToken ct)
    {
        var ownedHospitalId = await GetOwnedHospitalIdAsync(ct);
        if (!ownedHospitalId.HasValue) return Forbid();
        var hospitalId = ownedHospitalId.Value;
        if (!PaymentModePolicy.IsValidMode(dto.Mode))
            return BadRequest(new { message = "Merchant mode must be Test or Live." });
        if (string.IsNullOrWhiteSpace(dto.MerchantName) || string.IsNullOrWhiteSpace(dto.AppId) || string.IsNullOrWhiteSpace(dto.SecretKey))
            return BadRequest(new { message = "Merchant name, App ID and Secret Key are required." });
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var setting = await Setting(hospitalId, ct);
        if (setting != null && setting.Provider == "Cashfree") return Conflict(new { message = "Merchant exists. Use PUT." });
        if (setting == null)
        {
            setting = new HospitalMerchantSetting { HospitalId = hospitalId };
            _db.HospitalMerchantSettings.Add(setting);
        }
        setting.Provider = "Cashfree";
        setting.MerchantName = dto.MerchantName.Trim();
        setting.Mode = dto.Mode;
        setting.CredentialReference = dto.CredentialReference?.Trim();
        ResetVerification(setting);
        ResetKyc(setting);
        setting.UpdatedAt = DateTime.UtcNow;
        var credential = await Stage(hospitalId, dto.Mode, dto.AppId, dto.SecretKey, ct);
        Audit(hospitalId, "Hospital Cashfree Merchant Created", $"Mode={dto.Mode}; pending verification");
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return StatusCode(201, new { message = "Credentials saved. Verify before enabling.", credentialId = credential.Id, hospitalId, setting.Mode, setting.IsEnabled });
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateHospitalPaymentSettingsDto dto, CancellationToken ct)
    {
        var ownedHospitalId = await GetOwnedHospitalIdAsync(ct);
        if (!ownedHospitalId.HasValue) return Forbid();
        var hospitalId = ownedHospitalId.Value;
        if (!PaymentModePolicy.IsValidMode(dto.Mode))
            return BadRequest(new { message = "Merchant mode must be Test or Live." });
        if (string.IsNullOrWhiteSpace(dto.MerchantName)) return BadRequest(new { message = "Merchant name is required." });
        var hasAppId = !string.IsNullOrWhiteSpace(dto.AppId);
        var hasSecretKey = !string.IsNullOrWhiteSpace(dto.SecretKey);
        var rotating = hasAppId || hasSecretKey;
        if (rotating && (!hasAppId || !hasSecretKey))
            return BadRequest(new { message = "Supply both App ID and Secret Key." });
        if (rotating && dto.IsEnabled) return Conflict(new { message = "Stage new keys before enabling." });
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var setting = await Setting(hospitalId, ct);
        if (setting == null || setting.Provider != "Cashfree") return NotFound(new { message = "Cashfree merchant not found. Use POST." });
        if (setting.IsEnabled && (rotating || setting.Mode != dto.Mode))
            return Conflict(new { message = "Disable merchant before rotating or changing mode." });
        var active = await Active(hospitalId, dto.Mode, ct);
        var hasPendingRotation = active != null &&
            await Credentials(hospitalId).AnyAsync(x => x.Mode == dto.Mode &&
                x.RetiredAt == null && x.Version > active.Version, ct);
        if (dto.IsEnabled && !IsFinancialEnvironmentAllowed(dto.Mode))
            return Conflict(new { message = "Selected mode does not match the configured financial environment." });
        if (dto.IsEnabled && (active == null || !active.HasStoredCredentials() || hasPendingRotation))
            return Conflict(new { message = "Verified active credentials are required." });
        if (dto.IsEnabled && dto.Mode == "Live" && (setting.Mode != dto.Mode || setting.KycStatus != "Approved" || string.IsNullOrWhiteSpace(setting.ProviderMerchantAccountId)))
            return Conflict(new { message = "Live merchant KYC approval is required." });
        if (setting.Mode != dto.Mode || rotating) ResetKyc(setting);
        var now = DateTime.UtcNow;
        setting.MerchantName = dto.MerchantName.Trim();
        setting.Mode = dto.Mode;
        if (dto.CredentialReference != null) setting.CredentialReference = dto.CredentialReference.Trim();
        CashfreeMerchantCredential? candidate = null;
        if (rotating) candidate = await Stage(hospitalId, dto.Mode, dto.AppId!, dto.SecretKey!, ct);
        setting.IsEnabled = dto.IsEnabled;
        // A staged replacement must not be represented as verified by an older key.
        var verified = !rotating && !hasPendingRotation && active != null && active.HasStoredCredentials();
        setting.IsCredentialVerified = verified;
        setting.LastCredentialVerifiedAt = verified ? active?.LastVerifiedAt : null;
        setting.CredentialVerificationMessage = verified ? active?.VerificationMessage : null;
        if (dto.IsEnabled) setting.ActivatedAt = now; else setting.DeactivatedAt = now;
        setting.UpdatedAt = now;
        Audit(hospitalId, "Hospital Cashfree Merchant Updated", $"Mode={dto.Mode}; Enabled={dto.IsEnabled}; RotationStaged={rotating}");
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Ok(new { message = rotating ? "New credentials staged for verification." : "Merchant updated.", credentialId = candidate?.Id, hospitalId, setting.Mode, setting.IsEnabled });
    }

    // Automatically select the latest saved hospital credential. In Test mode,
    // create an unpaid verification order if no existing order ID is supplied.
    // Live mode uses a payment-method eligibility query without creating an order.
    // Explicit order lookup remains available for backward compatibility.
    [HttpPost("test-connection")]
    public async Task<IActionResult> TestConnection([FromBody] TestHospitalCashfreeCredentialsDto dto, CancellationToken ct)
    {
        var ownedHospitalId = await GetOwnedHospitalIdAsync(ct);
        if (!ownedHospitalId.HasValue) return Forbid();
        var hospitalId = ownedHospitalId.Value;
        if (!PaymentModePolicy.IsValidMode(dto.Mode))
            return BadRequest(new { message = "Merchant mode must be Test or Live." });

        var snapshot = await _db.HospitalMerchantSettings.AsNoTracking()
            .SingleOrDefaultAsync(x => x.HospitalId == hospitalId, ct);
        if (snapshot == null || snapshot.Provider != "Cashfree")
            return NotFound(new { message = "Cashfree merchant not found. Save credentials first." });
        if (snapshot.IsEnabled || snapshot.Mode != dto.Mode)
            return Conflict(new { message = "Merchant must be disabled and configured for the requested mode." });

        var candidate = await Credentials(hospitalId).AsNoTracking()
            .Where(x => x.Mode == dto.Mode && x.RetiredAt == null)
            .OrderByDescending(x => x.Version).ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);
        if (candidate == null) return NotFound(new { message = "Credential not found. Save credentials first." });
        if (dto.CredentialId.HasValue && dto.CredentialId.Value != candidate.Id)
            return Conflict(new { message = "Verify the latest credential version." });
        if (!candidate.HasStoredCredentials())
            return Conflict(new { message = "Stored credentials are missing." });

        if (!IsFinancialEnvironmentAllowed(dto.Mode))
            return Conflict(new { message = "Selected mode does not match the configured financial environment." });

        var orderReference = dto.OrderId?.Trim();
        var automatic = string.IsNullOrWhiteSpace(orderReference);
        var eligibilityProbe = automatic && dto.Mode == "Live";
        var sandboxOrder = automatic && dto.Mode == "Test";
        if (sandboxOrder)
            orderReference = $"hosp_verify_{Guid.NewGuid():N}";

        var probeError = await ProbeCashfreeAsync(
            hospitalId, dto.Mode, candidate, automatic, eligibilityProbe, sandboxOrder, orderReference, ct);
        if (probeError != null) return probeError;

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (await GetOwnedHospitalIdAsync(ct) != hospitalId) return Forbid();
        var setting = await Setting(hospitalId, ct);
        var current = await Credentials(hospitalId).SingleOrDefaultAsync(x => x.Id == candidate.Id && x.Mode == dto.Mode && x.RetiredAt == null, ct);
        if (setting == null || setting.Provider != "Cashfree" || setting.Mode != dto.Mode || setting.IsEnabled || setting.UpdatedAt != snapshot.UpdatedAt || current == null || current.UpdatedAt != candidate.UpdatedAt ||
            current.Version != candidate.Version ||
            current.EncryptedAppId != candidate.EncryptedAppId ||
            current.EncryptedSecretKey != candidate.EncryptedSecretKey)
            return Conflict(new { message = "Merchant must be disabled and credentials unchanged during verification." });
        var latest = await Credentials(hospitalId).Where(x => x.Mode == dto.Mode).MaxAsync(x => x.Version, ct);
        if (current.Version != latest) return Conflict(new { message = "Verify the latest credential version." });
        var now = DateTime.UtcNow;
        var old = await Credentials(hospitalId).Where(x => x.Mode == dto.Mode && x.Id != current.Id && x.RetiredAt == null).ToListAsync(ct);
        foreach (var row in old) { row.IsActive = false; row.RetiredAt = now; row.UpdatedAt = now; }
        await _db.SaveChangesAsync(ct);
        if (!current.IsActive && dto.Mode == "Live") ResetKyc(setting);
        current.IsActive = true; current.IsVerified = true; current.LastVerifiedAt = now;
        current.VerificationMessage = eligibilityProbe ? "Cashfree Live payment-method eligibility query succeeded." :
            sandboxOrder ? "Cashfree Sandbox verification order created successfully." : "Cashfree order lookup succeeded.";
        current.ActivatedAt = now; current.UpdatedAt = now;
        setting.IsCredentialVerified = true; setting.LastCredentialVerifiedAt = now;
        setting.CredentialVerificationMessage = current.VerificationMessage; setting.UpdatedAt = now;
        Audit(hospitalId, "Hospital Cashfree Credentials Verified", $"Mode={dto.Mode}; Version={current.Version}");
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Ok(new { message = "Cashfree credentials verified. Enable merchant using PUT.", credentialId = current.Id, isVerified = true, hospitalId, mode = dto.Mode });
    }

    private async Task<IActionResult?> ProbeCashfreeAsync(
        int hospitalId, string requestedMode, CashfreeMerchantCredential candidate,
        bool automatic, bool eligibilityProbe, bool sandboxOrder, string? orderReference, CancellationToken ct)
    {
        try
        {
            PaymentModePolicy.EnsureModeAllowed(requestedMode, candidate.Mode);
            var root = PaymentModePolicy.GetGatewayBaseUrl(candidate.Mode);
            if (sandboxOrder && !string.Equals(root, "https://sandbox.cashfree.com/pg/", StringComparison.Ordinal))
                return Conflict(new { message = "Sandbox gateway configuration is invalid." });

            using var request = new HttpRequestMessage(
                automatic ? HttpMethod.Post : HttpMethod.Get,
                new Uri(new Uri(root), eligibilityProbe ? "eligibility/payment_methods" :
                    sandboxOrder ? "orders" : $"orders/{Uri.EscapeDataString(orderReference!)}"));
            request.Headers.Add("x-client-id", _credentialStore.DecryptAppId(candidate.EncryptedAppId));
            request.Headers.Add("x-client-secret", _credentialStore.DecryptSecretKey(candidate.EncryptedSecretKey));
            request.Headers.Add("x-api-version", "2023-08-01");
            if (eligibilityProbe)
            {
                // Read-only eligibility query; no customer order or payment is created.
                request.Content = JsonContent.Create(new { queries = new { amount = 1000.00m } });
            }
            else if (sandboxOrder)
            {
                request.Headers.Add("x-idempotency-key", Guid.NewGuid().ToString());
                request.Content = JsonContent.Create(new
                {
                    order_id = orderReference,
                    order_amount = 1.00m,
                    order_currency = "INR",
                    customer_details = new
                    {
                        customer_id = $"hospital_{hospitalId}_credential_check",
                        customer_phone = "9999999999"
                    },
                    order_note = "Hospital Sandbox credential verification only - do not pay",
                    order_expiry_time = DateTimeOffset.UtcNow.AddMinutes(20).ToString("yyyy-MM-ddTHH:mm:sszzz", System.Globalization.CultureInfo.InvariantCulture)
                });
            }

            using var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(20);
            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                return StatusCode(422, new { message = "Cashfree verification unsuccessful. Check credentials, mode and gateway access.", gatewayStatus = (int)response.StatusCode });

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            if (eligibilityProbe)
            {
                var methods = document.RootElement;
                if (methods.ValueKind != JsonValueKind.Array || !methods.EnumerateArray().Any(item =>
                    item.ValueKind == JsonValueKind.Object &&
                    item.TryGetProperty("entity_type", out var type) && type.ValueKind == JsonValueKind.String &&
                    type.GetString() == "payment_methods" &&
                    item.TryGetProperty("entity_value", out var method) && method.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(method.GetString()) &&
                    item.TryGetProperty("eligibility", out var eligible) && eligible.ValueKind == JsonValueKind.True))
                    return StatusCode(422, new { message = "Cashfree did not confirm an eligible payment method. Check merchant access or use an existing order for verification." });
                return null;
            }

            var order = document.RootElement;
            if (order.ValueKind != JsonValueKind.Object ||
                !order.TryGetProperty("order_id", out var orderId) ||
                orderId.ValueKind != JsonValueKind.String ||
                !string.Equals(orderId.GetString(), orderReference, StringComparison.Ordinal))
                return StatusCode(422, new { message = "Cashfree order identity could not be verified." });
            if (sandboxOrder &&
                (!order.TryGetProperty("order_amount", out var amount) ||
                 amount.ValueKind != JsonValueKind.Number ||
                 !amount.TryGetDecimal(out var value) || value != 1.00m ||
                 !order.TryGetProperty("order_currency", out var currency) ||
                 currency.ValueKind != JsonValueKind.String || currency.GetString() != "INR" ||
                 !order.TryGetProperty("order_status", out var status) ||
                 status.ValueKind != JsonValueKind.String || status.GetString() != "ACTIVE"))
                return StatusCode(422, new { message = "Unexpected Cashfree verification order response." });
            return null;
        }
        catch (CryptographicException) { return Conflict(new { message = "Stored credentials could not be decrypted." }); }
        catch (InvalidOperationException) { return Conflict(new { message = "Stored credentials could not be read." }); }
        catch (JsonException) { return StatusCode(502, new { message = "Invalid Cashfree verification response." }); }
        catch (FormatException) { return BadRequest(new { message = "Invalid credential format." }); }
        catch (HttpRequestException) { return StatusCode(502, new { message = "Cashfree connection failed." }); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return StatusCode(504, new { message = "Cashfree connection timed out." }); }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(CancellationToken ct)
    {
        var ownedHospitalId = await GetOwnedHospitalIdAsync(ct);
        if (!ownedHospitalId.HasValue) return Forbid();
        var hospitalId = ownedHospitalId.Value;
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var setting = await Setting(hospitalId, ct);
        if (setting == null || setting.Provider != "Cashfree") return NotFound();
        var rows = await Credentials(hospitalId).Where(x => x.RetiredAt == null).ToListAsync(ct);
        var now = DateTime.UtcNow;
        foreach (var row in rows) { row.IsActive = false; row.RetiredAt = now; row.UpdatedAt = now; }
        ResetVerification(setting); ResetKyc(setting); setting.UpdatedAt = now;
        Audit(hospitalId, "Hospital Cashfree Merchant Retired", $"CredentialsRetired={rows.Count}");
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Ok(new { message = "Merchant disabled and credentials retired.", retiredCredentials = rows.Count, historicalRecordsPreserved = true });
    }
}
