using System;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AuthDemo.Services;

// Caller must authorize hospital, invoice and branch access.
// Keep creation disabled until ALL invoice payment writers share reservations
// and link-order allocation/cancellation have been implemented and tested.
public sealed class HospitalPaymentLinkService
{
    private readonly AppDbContext _db;
    private readonly HospitalCashfreeGatewayService _gateway;
    private readonly IConfiguration _config;
    private readonly HospitalPaymentAllocationService _allocation;
    private readonly ILogger<HospitalPaymentLinkService> _logger;

    public HospitalPaymentLinkService(AppDbContext db,
        HospitalCashfreeGatewayService gateway, IConfiguration config,
        ILogger<HospitalPaymentLinkService> logger, HospitalPaymentAllocationService allocation)
    {
        _db = db;
        _gateway = gateway;
        _config = config;
        _logger = logger;
        _allocation = allocation;
    }

    private bool IsFinancialEnvironmentAllowed(string? mode)
    {
        if (!PaymentModePolicy.IsValidMode(mode))
            return false;

        var sandboxServer = _config["Payments:SandboxIsolation:Server"]?.Trim();
        var sandboxDatabase = _config["Payments:SandboxIsolation:Database"]?.Trim();
        var hasServer = !string.IsNullOrWhiteSpace(sandboxServer);
        var hasDatabase = !string.IsNullOrWhiteSpace(sandboxDatabase);

        // A partial declaration is a configuration error for either mode.
        if (hasServer != hasDatabase)
            return false;

        if (!hasServer)
            return mode == PaymentModePolicy.LiveMode;

        // A sandbox deployment must not allocate Live payments even if its
        // configured connection was accidentally changed.
        if (mode != PaymentModePolicy.TestMode)
            return false;

        var connection = _db.Database.GetDbConnection();
        return string.Equals(connection.DataSource, sandboxServer,
                   StringComparison.OrdinalIgnoreCase) &&
               string.Equals(connection.Database, sandboxDatabase,
                   StringComparison.OrdinalIgnoreCase);
    }

    private bool Enabled => _config.GetValue<bool>("Payments:HospitalPaymentLinks:Enabled");
    private static IActionResult Error(int code, string message, long? id = null) =>
        new ObjectResult(new { message, paymentLinkId = id }) { StatusCode = code };
    private static string? Text(JsonElement obj, string key) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var v)
            ? v.ValueKind == JsonValueKind.String ? v.GetString() :
              v.ValueKind == JsonValueKind.Number ? v.GetRawText() : null : null;
    private static bool MoneyEquals(JsonElement obj, string key, decimal expected) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var v) &&
        v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var amount) && amount == expected;
    private static bool ValidKey(string key) => !string.IsNullOrWhiteSpace(key) && key.Length <= 100 &&
        key.All(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') ||
            (c >= '0' && c <= '9') || c == '-' || c == '_');
    private static bool Cancelled(Billing bill) => bill.Status is "Cancelled" or "Canceled" or "Voided";
    private static IActionResult Response(HospitalPaymentLink link, bool reused) => new OkObjectResult(new
    {
        paymentLinkId = link.Id,
        link.BillingId,
        link.Amount,
        link.Currency,
        paymentLinkUrl = link.IsActive ? link.GatewayPaymentLinkUrl : null,
        link.Status,
        link.Mode,
        isSandbox = PaymentModePolicy.IsTestMode(link.Mode),
        link.ExpiresAtUtc,
        link.GatewayExpiresAtUtc,
        paymentConfirmed = false,
        reused
    });

    public async Task<IActionResult> CreateAsync(int hospitalId, Billing bill, decimal? amount,
        string idempotencyKey, int expiryHours, string? purpose, int? userId,
        CancellationToken cancellationToken)
    {
        var ct = cancellationToken;
        if (hospitalId <= 0 || bill == null || bill.HospitalId != hospitalId) return new ForbidResult();
        if (!Enabled) return Error(503, "Hosted payment links are disabled until shared reservations and reconciliation are verified.");
        if (!ValidKey(idempotencyKey) || expiryHours is < 1 or > 168 ||
            (amount.HasValue && (amount.Value <= 0 || decimal.Round(amount.Value, 2) != amount.Value)))
            return Error(400, "Invalid amount, expiry or idempotency key.");
        purpose = string.IsNullOrWhiteSpace(purpose) ? "Hospital invoice payment" : purpose.Trim();
        if (purpose.Length > 300) return Error(400, "Payment purpose is too long.");
        var patient = await _db.Patients.AsNoTracking().SingleOrDefaultAsync(x =>
            x.Id == bill.PatientId && x.HospitalId == hospitalId, ct);
        var phone = patient?.Phone?.Trim() ?? "";
        if (phone.StartsWith("+91")) phone = phone[3..].Trim();
        if (phone.Length != 10 || phone.Any(c => c < '0' || c > '9'))
            return Error(400, "A valid patient phone number is required.");

        HospitalPaymentLink link;
        await using (var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct))
        {
            var current = await _db.Billings.FromSqlInterpolated(
                $"SELECT * FROM [Billings] WITH (UPDLOCK,HOLDLOCK) WHERE [Id]={bill.Id} AND [HospitalId]={hospitalId}")
                .AsNoTracking().SingleOrDefaultAsync(ct);
            if (current == null || current.BranchId != bill.BranchId || current.PatientId != bill.PatientId ||
                current.TotalAmount != bill.TotalAmount || Cancelled(current) || current.TotalAmount <= 0)
                return Error(409, "Invoice changed or is not payable.");
            var prior = await _db.HospitalPaymentLinks.AsNoTracking().Where(x =>
                x.HospitalId == hospitalId && x.IdempotencyKey == idempotencyKey).Take(2).ToListAsync(ct);
            if (prior.Count > 1) return Error(409, "Duplicate payment link identities require review.");
            if (prior.Count == 1)
            {
                var old = prior[0];
                if (old.Provider != "Cashfree" || old.BillingId != bill.Id || old.BranchId != bill.BranchId ||
                    old.PatientId != bill.PatientId || (amount.HasValue && old.Amount != amount) ||
                    old.Purpose != purpose || old.ExpiresAtUtc != old.CreatedAtUtc.AddHours(expiryHours))
                    return Error(409, "Idempotency key belongs to another request.");
                if (!ValidLink(old) || !IsFinancialEnvironmentAllowed(old.Mode))
                    return Error(409, "Existing link belongs to an incompatible financial environment.", old.Id);
                return Response(old, true);
            }
            var merchant = await _db.HospitalMerchantSettings.AsNoTracking().SingleOrDefaultAsync(x => x.HospitalId == hospitalId, ct);
            if (merchant == null || merchant.Provider != "Cashfree" || !merchant.IsEnabled || !merchant.IsCredentialVerified ||
                !PaymentModePolicy.IsValidMode(merchant.Mode) || (merchant.Mode == "Live" &&
                (merchant.KycStatus != "Approved" || string.IsNullOrWhiteSpace(merchant.ProviderMerchantAccountId))))
                return Error(409, "Hospital Cashfree merchant is not eligible.");
            if (!IsFinancialEnvironmentAllowed(merchant.Mode))
                return Error(409, "Merchant mode does not match the configured financial database environment.");
            if (await _db.HospitalPaymentOrders.AsNoTracking().AnyAsync(x =>
                    x.HospitalId == hospitalId && x.BillingId == bill.Id && x.Mode != merchant.Mode, ct) ||
                await _db.HospitalPaymentTransactions.AsNoTracking().AnyAsync(x =>
                    x.HospitalId == hospitalId && x.BillingId == bill.Id && x.Mode != merchant.Mode, ct) ||
                await _db.HospitalPaymentLinks.AsNoTracking().AnyAsync(x =>
                    x.HospitalId == hospitalId && x.BillingId == bill.Id && x.Mode != merchant.Mode, ct))
                return Error(409, "Invoice contains payment records from another gateway environment.");
            var credential = await _db.CashfreeMerchantCredentials.AsNoTracking().SingleOrDefaultAsync(x =>
                x.HospitalId == hospitalId && x.MerchantType == "Hospital" && x.Mode == merchant.Mode &&
                x.IsActive && x.IsVerified && x.RetiredAt == null, ct);
            if (credential == null || !credential.HasStoredCredentials() ||
                !PaymentModePolicy.IsModeAllowed(merchant.Mode, credential.Mode) || !credential.CanUseForNewPayments("Hospital", hospitalId, merchant.Mode))
                return Error(409, "Verified hospital credentials required.");
            var paid = await _db.BillingPaymentTransactions.Where(x => x.HospitalId == hospitalId &&
                x.BillingId == bill.Id && x.Status == "Paid").SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            var refunded = await _db.HospitalPaymentRefunds.Where(x => x.HospitalId == hospitalId &&
                x.BillingId == bill.Id && (x.Status == "processed" || x.Status == "SUCCESS"))
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            // Disputed invoices require separate financial review.
            if (await _db.HospitalPaymentDisputes.AnyAsync(x => x.HospitalId == hospitalId &&
                x.Transaction.BillingId == bill.Id && x.Status != "Won", ct))
                return Error(409, "Invoice has a dispute requiring review.");
            // Do not release uncertain reservations based on local expiry alone.
            var orders = await _db.HospitalPaymentOrders.Where(x => x.HospitalId == hospitalId &&
                x.BillingId == bill.Id && x.Status != "Captured" && x.Status != "Cancelled")
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            var qrs = await _db.HospitalPaymentQrs.Where(x => x.HospitalId == hospitalId &&
                x.BillingId == bill.Id && (x.Status == "Active" || x.Status == "Creating" || x.Status == "ReviewRequired"))
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            var linkRows = _db.HospitalPaymentLinks.AsNoTracking()
                .Where(x => x.HospitalId == hospitalId && x.BillingId == bill.Id &&
                    x.Provider == "Cashfree" && x.Status != "Paid" &&
                    !(x.Status == "Cancelled" && x.GatewayCancelledAtUtc != null));

            if (await linkRows.AnyAsync(x => x.Amount == null || x.Amount <= 0m ||
                    x.Currency != "INR", ct))
                return Error(409, "Payment link reservation requires reconciliation.");

            var links = await linkRows.SumAsync(x => x.Amount, ct) ?? 0m;

            // A paid link is excluded only after its allocation has been recorded.
            // Until link allocation is implemented, inconsistent terminal rows block payment.
            if (await _db.HospitalPaymentLinks.AsNoTracking().AnyAsync(x =>
                x.HospitalId == hospitalId && x.BillingId == bill.Id &&
                x.Provider == "Cashfree" && x.Status == "Paid" &&
                (x.Amount == null || x.Amount <= 0m || x.PaidAmount != x.Amount ||
                 x.PaidAtUtc == null || x.HospitalPaymentOrderId == null ||
                 x.HospitalPaymentTransactionId == null || x.GatewayPaymentId == null ||
                 !_db.HospitalPaymentTransactions.Any(t =>
                    t.Id == x.HospitalPaymentTransactionId && t.HospitalId == hospitalId &&
                    t.BillingId == bill.Id && t.HospitalPaymentOrderId == x.HospitalPaymentOrderId &&
                    t.GatewayPaymentId == x.GatewayPaymentId && t.Status == "Captured" &&
                    t.Mode == x.Mode && t.Amount == x.Amount && _db.BillingPaymentTransactions.Any(l =>
                        l.Id == t.BillingPaymentTransactionId && l.HospitalId == hospitalId &&
                        l.BillingId == bill.Id && l.PaymentMethod == "Cashfree" &&
                        l.ReferenceNumber == t.GatewayPaymentId && l.Status == "Paid" &&
                        l.Amount == t.Amount))), ct))
                return Error(409, "Paid payment link requires ledger reconciliation.");

            if (paid < 0 || refunded < 0 || refunded > paid || orders < 0 || qrs < 0 || links < 0)
                return Error(409, "Invoice balances require review.");
            var available = current.TotalAmount - paid + refunded - orders - qrs - links;
            var charge = amount ?? available;
            if (charge <= 0 || charge > available || decimal.Round(charge, 2) != charge)
                return Error(409, "Amount exceeds unreserved invoice balance.");
            var key = Guid.NewGuid();
            var now = DateTime.UtcNow;
            // Hosted links do not use the legacy public-token endpoint. Store a
            // random non-recoverable hash to satisfy its existing required field.
            link = new HospitalPaymentLink
            {
                HospitalId = hospitalId,
                BillingId = bill.Id,
                BranchId = bill.BranchId,
                PatientId = bill.PatientId,
                Provider = "Cashfree",
                Mode = merchant.Mode,
                CashfreeCredentialId = credential.Id,
                TokenHash = Convert.ToHexString(SHA256.HashData(RandomNumberGenerator.GetBytes(32))).ToLowerInvariant(),
                GatewayLinkId = "hl_" + key.ToString("N"),
                GatewayIdempotencyKey = key,
                IdempotencyKey = idempotencyKey,
                Amount = charge,
                Currency = "INR",
                Purpose = purpose,
                Status = HospitalPaymentLink.StatusCreating,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.AddHours(expiryHours),
                CreatedByUserId = userId,
                GatewayRequestedAtUtc = now,
                UpdatedAtUtc = now
            };
            _db.HospitalPaymentLinks.Add(link);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        _db.Entry(link).State = EntityState.Detached;
        try
        {
            var remote = await _gateway.CreatePaymentLinkAsync(hospitalId, link.Mode!, link.GatewayLinkId!,
                link.Amount!.Value, phone, purpose, new DateTimeOffset(link.ExpiresAtUtc, TimeSpan.Zero),
                link.CashfreeCredentialId!.Value, link.GatewayIdempotencyKey!.Value, ct);
            var url = Text(remote, "link_url");
            var cfId = Text(remote, "cf_link_id");
            var status = Text(remote, "link_status");
            if (Text(remote, "link_id") != link.GatewayLinkId || Text(remote, "link_currency") != "INR" ||
                !MoneyEquals(remote, "link_amount", link.Amount.Value) || status != "ACTIVE" ||
                string.IsNullOrWhiteSpace(cfId) || cfId.Length > 150 || url == null || url.Length > 2048 ||
                !Uri.TryCreate(url, UriKind.Absolute, out var parsed) || parsed.Scheme != "https" ||
                !DateTimeOffset.TryParse(Text(remote, "link_expiry_time"), out var expiry) || expiry <= DateTimeOffset.UtcNow)
                throw new InvalidOperationException("Invalid hosted link response.");
            var now = DateTime.UtcNow;
            var expiryUtc = expiry.UtcDateTime;
            var changed = await _db.HospitalPaymentLinks.Where(x => x.Id == link.Id && x.HospitalId == hospitalId &&
                x.Status == HospitalPaymentLink.StatusCreating && x.GatewayLinkId == link.GatewayLinkId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CfLinkId, cfId)
                    .SetProperty(x => x.GatewayPaymentLinkUrl, url).SetProperty(x => x.GatewayStatus, status)
                    .SetProperty(x => x.GatewayExpiresAtUtc, expiryUtc).SetProperty(x => x.GatewayCreatedAtUtc, now)
                    .SetProperty(x => x.UpdatedAtUtc, now).SetProperty(x => x.Status, HospitalPaymentLink.StatusActive), ct);
            if (changed != 1) return Error(409, "Link state changed; reconcile before retrying.", link.Id);
            var saved = await _db.HospitalPaymentLinks.AsNoTracking().SingleAsync(x => x.Id == link.Id && x.HospitalId == hospitalId, ct);
            return Response(saved, false);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hosted link creation uncertain. HospitalId={HospitalId}, LinkId={LinkId}", hospitalId, link.Id);
            // Creating remains reserved. Never retry with a different remote ID.
            return Error(502, "Link creation uncertain; reconcile existing link before retrying.", link.Id);
        }
    }

    private static bool ValidLink(HospitalPaymentLink link) =>
        link.Provider == "Cashfree" && link.CashfreeCredentialId is > 0 &&
        PaymentModePolicy.IsValidMode(link.Mode) && !string.IsNullOrWhiteSpace(link.GatewayLinkId) &&
        link.Amount is > 0m && link.Currency == "INR";

    private static bool MatchesRemote(HospitalPaymentLink link, JsonElement remote) =>
        Text(remote, "link_id") == link.GatewayLinkId &&
        Text(remote, "link_currency") == "INR" && MoneyEquals(remote, "link_amount", link.Amount!.Value) &&
        (link.CfLinkId == null || Text(remote, "cf_link_id") == link.CfLinkId) &&
        remote.TryGetProperty("link_partial_payments", out var partial) && partial.ValueKind == JsonValueKind.False;

    private static bool SameIdentity(HospitalPaymentLink a, HospitalPaymentLink b) =>
        a.Id == b.Id && a.HospitalId == b.HospitalId && a.BillingId == b.BillingId &&
        a.BranchId == b.BranchId && a.PatientId == b.PatientId && a.Provider == b.Provider &&
        a.Mode == b.Mode && a.CashfreeCredentialId == b.CashfreeCredentialId &&
        a.GatewayLinkId == b.GatewayLinkId && a.CfLinkId == b.CfLinkId &&
        a.Amount == b.Amount && a.Currency == b.Currency;

    public async Task<IActionResult> ReconcileAsync(int hospitalId, long linkId, CancellationToken cancellationToken)
    {
        var ct = cancellationToken;
        if (hospitalId <= 0) return new ForbidResult();
        if (linkId <= 0) return Error(400, "Invalid link ID.");
        var link = await _db.HospitalPaymentLinks.AsNoTracking().SingleOrDefaultAsync(x =>
            x.Id == linkId && x.HospitalId == hospitalId, ct);
        if (link == null) return Error(404, "Payment link not found.");
        if (!ValidLink(link)) return Error(409, "Missing verified Cashfree link identity.", linkId);
        if (!IsFinancialEnvironmentAllowed(link.Mode))
            return Error(409, "Link mode does not match the financial database environment.", linkId);
        try
        {
            var remote = await _gateway.FetchPaymentLinkAsync(hospitalId, link.Mode!, link.GatewayLinkId!,
                link.CashfreeCredentialId!.Value, ct);
            if (!MatchesRemote(link, remote)) return Error(409, "Gateway link identity mismatch.", linkId);
            var verified = await _gateway.VerifyPaymentLinkPaymentAsync(hospitalId, link.Mode!,
                link.GatewayLinkId!, link.Amount!.Value, link.CashfreeCredentialId.Value, ct);
            if (verified == null)
                return Error(409, "No unique verified successful payment. Reservation retained.", linkId);
            if (verified.Amount != link.Amount || verified.Currency != "INR")
                return Error(409, "Linked payment amount or currency mismatch.", linkId);

            // Persist the provider order mapping before invoking the existing allocator.
            // Both reservations remain counted until finalization; no early release.
            long orderId;
            await using (var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct))
            {
                var bill = await _db.Billings.FromSqlInterpolated(
                    $"SELECT * FROM [Billings] WITH (UPDLOCK,HOLDLOCK) WHERE [Id]={link.BillingId} AND [HospitalId]={hospitalId}")
                    .AsNoTracking().SingleOrDefaultAsync(ct);
                var current = await _db.HospitalPaymentLinks.FromSqlInterpolated(
                    $"SELECT * FROM [HospitalPaymentLinks] WITH (UPDLOCK,HOLDLOCK) WHERE [Id]={linkId} AND [HospitalId]={hospitalId}")
                    .SingleAsync(ct);
                await _db.Entry(current).ReloadAsync(ct);
                if (!SameIdentity(link, current) || bill == null || bill.PatientId != link.PatientId ||
                    bill.BranchId != link.BranchId || Cancelled(bill) || current.Status == "Cancelled" ||
                    (current.GatewayOrderId != null && current.GatewayOrderId != verified.GatewayOrderId) ||
                    (current.GatewayPaymentId != null && current.GatewayPaymentId != verified.GatewayPaymentId))
                    return Error(409, "Link or invoice changed; manual review required.", linkId);
                var candidates = await _db.HospitalPaymentOrders.AsNoTracking().Where(x =>
                    x.GatewayOrderId == verified.GatewayOrderId || x.GatewayPaymentId == verified.GatewayPaymentId)
                    .Take(2).ToListAsync(ct);
                if (candidates.Count > 1 || await _db.HospitalPaymentLinks.AnyAsync(x => x.Id != linkId &&
                    (x.GatewayOrderId == verified.GatewayOrderId || x.GatewayPaymentId == verified.GatewayPaymentId), ct))
                    return Error(409, "Conflicting linked payment identity.", linkId);
                if (candidates.Count == 0)
                {
                    if (current.HospitalPaymentOrderId.HasValue || current.Status == "Paid")
                        return Error(409, "Existing order mapping missing.", linkId);
                    var order = new HospitalPaymentOrder
                    {
                        HospitalId = hospitalId,
                        BillingId = bill.Id,
                        BranchId = bill.BranchId,
                        PatientId = bill.PatientId,
                        Amount = verified.Amount,
                        Currency = "INR",
                        Mode = link.Mode!,
                        CashfreeCredentialId = link.CashfreeCredentialId,
                        GatewayOrderId = verified.GatewayOrderId,
                        CfOrderId = verified.CfOrderId,
                        GatewayPaymentId = verified.GatewayPaymentId,
                        Status = "Pending"
                    };
                    _db.HospitalPaymentOrders.Add(order);
                    await _db.SaveChangesAsync(ct);
                    orderId = order.Id;
                }
                else
                {
                    var order = candidates[0];
                    if (current.HospitalPaymentOrderId != order.Id || order.HospitalId != hospitalId ||
                        order.BillingId != bill.Id || order.BranchId != bill.BranchId || order.PatientId != bill.PatientId ||
                        order.CashfreeCredentialId != link.CashfreeCredentialId || order.Mode != link.Mode ||
                        order.Currency != "INR" || order.Amount != verified.Amount ||
                        order.GatewayOrderId != verified.GatewayOrderId || order.CfOrderId != verified.CfOrderId ||
                        order.GatewayPaymentId != verified.GatewayPaymentId || order.Status is not ("Pending" or "Captured"))
                        return Error(409, "Existing order does not belong to this link.", linkId);
                    orderId = order.Id;
                }
                current.HospitalPaymentOrderId = orderId;
                current.GatewayOrderId = verified.GatewayOrderId;
                current.GatewayPaymentId = verified.GatewayPaymentId;
                current.UpdatedAtUtc = DateTime.UtcNow;
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            _db.ChangeTracker.Clear();
            // Independent gateway verification and atomic invoice allocation.
            await _allocation.AllocateOrderAsync(hospitalId, orderId, verified.GatewayPaymentId, ct);
            _db.ChangeTracker.Clear();
            await using var finalTx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var final = await _db.HospitalPaymentLinks.FromSqlInterpolated(
                $"SELECT * FROM [HospitalPaymentLinks] WITH (UPDLOCK,HOLDLOCK) WHERE [Id]={linkId} AND [HospitalId]={hospitalId}")
                .SingleAsync(ct);
            if (!SameIdentity(link, final) || final.HospitalPaymentOrderId != orderId ||
                final.GatewayPaymentId != verified.GatewayPaymentId || final.GatewayOrderId != verified.GatewayOrderId ||
                final.Status == "Cancelled") return Error(409, "Link mapping changed; review required.", linkId);
            var captures = await _db.HospitalPaymentTransactions.AsNoTracking().Where(x =>
                x.GatewayPaymentId == verified.GatewayPaymentId).Take(2).ToListAsync(ct);
            var ledgers = await _db.BillingPaymentTransactions.AsNoTracking().Where(x =>
                x.PaymentMethod == "Cashfree" && x.ReferenceNumber == verified.GatewayPaymentId).Take(2).ToListAsync(ct);
            var capturedOrder = await _db.HospitalPaymentOrders.AsNoTracking().SingleAsync(x => x.Id == orderId && x.HospitalId == hospitalId, ct);
            if (captures.Count != 1 || ledgers.Count != 1 || capturedOrder.Status != "Captured" ||
                capturedOrder.GatewayPaymentId != verified.GatewayPaymentId || capturedOrder.GatewayOrderId != verified.GatewayOrderId ||
                capturedOrder.Amount != verified.Amount || capturedOrder.BillingId != link.BillingId ||
                capturedOrder.BranchId != link.BranchId || capturedOrder.PatientId != link.PatientId ||
                capturedOrder.Mode != link.Mode || capturedOrder.Currency != "INR" ||
                capturedOrder.CashfreeCredentialId != link.CashfreeCredentialId)
                return Error(409, "Allocation not confirmed. Reservation retained.", linkId);
            var c = captures[0]; var l = ledgers[0];
            if (c.HospitalId != hospitalId || c.BillingId != link.BillingId || c.HospitalPaymentOrderId != orderId ||
                c.HospitalPaymentQrId != null || c.PaymentSource != "Order" || c.Status != "Captured" ||
                c.GatewayOrderId != verified.GatewayOrderId || c.Mode != link.Mode || c.Amount != verified.Amount ||
                c.BillingPaymentTransactionId != l.Id || l.HospitalId != hospitalId || l.BillingId != link.BillingId ||
                l.BranchId != link.BranchId || l.Amount != verified.Amount || l.Status != "Paid")
                return Error(409, "Financial ledger mismatch. Reservation retained.", linkId);
            final.HospitalPaymentTransactionId = c.Id;
            final.PaidAmount = verified.Amount;
            final.PaidAtUtc ??= DateTime.UtcNow;
            final.Status = HospitalPaymentLink.StatusPaid;
            final.GatewayStatus = "PAID";
            final.RequiresManualReview = false;
            final.ReconciliationNotes = null;
            final.ReconciledAtUtc = final.UpdatedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await finalTx.CommitAsync(ct);
            return new OkObjectResult(new
            {
                paymentLinkId = linkId,
                status = "Paid",
                mode = link.Mode,
                isSandbox = PaymentModePolicy.IsTestMode(link.Mode),
                paymentConfirmed = true,
                financialAllocationCompleted = true,
                realPaymentConfirmed = PaymentModePolicy.IsLiveMode(link.Mode),
                orderId,
                gatewayPaymentId = verified.GatewayPaymentId
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            _db.ChangeTracker.Clear();
            _logger.LogError(ex, "Hosted link reconciliation uncertain. HospitalId={HospitalId}, LinkId={LinkId}", hospitalId, linkId);
            return Error(502, "Link reconciliation uncertain. Check existing records before retrying.", linkId);
        }
    }

    public async Task<IActionResult> RevokeAsync(int hospitalId, long linkId, int? userId,
        string? reason, CancellationToken cancellationToken)
    {
        var ct = cancellationToken;
        if (hospitalId <= 0) return new ForbidResult();
        if (linkId <= 0 || reason?.Length > 300) return Error(400, "Invalid link ID or reason.");
        var link = await _db.HospitalPaymentLinks.AsNoTracking().SingleOrDefaultAsync(x =>
            x.Id == linkId && x.HospitalId == hospitalId, ct);
        if (link == null) return Error(404, "Payment link not found.");
        if (!ValidLink(link) || link.GatewayIdempotencyKey is null || link.GatewayIdempotencyKey == Guid.Empty ||
            link.Status == "Paid" || link.HospitalPaymentOrderId.HasValue)
            return Error(409, "Link requires reconciliation or refund before cancellation.", linkId);
        if (!IsFinancialEnvironmentAllowed(link.Mode))
            return Error(409, "Link mode does not match the financial database environment.", linkId);
        try
        {
            var remote = await _gateway.FetchPaymentLinkAsync(hospitalId, link.Mode!, link.GatewayLinkId!, link.CashfreeCredentialId!.Value, ct);
            if (!MatchesRemote(link, remote)) return Error(409, "Gateway identity mismatch.", linkId);
            // Separate deterministic mutation key; cancellation retries use the same key.
            var hash = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("cancel-link:" + link.GatewayIdempotencyKey.Value.ToString("N")));
            var cancelled = await _gateway.CancelPaymentLinkAsync(hospitalId, link.Mode!, link.GatewayLinkId!,
                link.CashfreeCredentialId.Value, new Guid(hash.AsSpan(0, 16)), ct);
            if (!MatchesRemote(link, cancelled) || Text(cancelled, "link_status") != "CANCELLED" ||
                !MoneyEquals(cancelled, "link_amount_paid", 0m))
                return Error(409, "Cancellation not confirmed.", linkId);
            var orders = await _gateway.FetchPaymentLinkOrdersAsync(hospitalId, link.Mode!, link.GatewayLinkId!, link.CashfreeCredentialId.Value, ct);
            // Conservative release: only when there are no linked orders. Existing attempts
            // require terminal-state verification in a later recovery workflow.
            if (orders.ValueKind != JsonValueKind.Array || orders.GetArrayLength() != 0)
                return Error(409, "Gateway cancelled link but linked orders require review. Reservation retained.", linkId);
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var current = await _db.HospitalPaymentLinks.FromSqlInterpolated(
                $"SELECT * FROM [HospitalPaymentLinks] WITH (UPDLOCK,HOLDLOCK) WHERE [Id]={linkId} AND [HospitalId]={hospitalId}")
                .SingleAsync(ct);
            await _db.Entry(current).ReloadAsync(ct);
            if (!SameIdentity(link, current) || current.Status == "Paid" || current.HospitalPaymentOrderId.HasValue ||
                current.GatewayOrderId != null || current.GatewayPaymentId != null)
                return Error(409, "Link changed during cancellation. Reservation retained.", linkId);
            var now = DateTime.UtcNow;
            current.Status = HospitalPaymentLink.StatusCancelled;
            current.GatewayStatus = "CANCELLED";
            current.GatewayCancelledAtUtc ??= now;
            current.RevokedAtUtc ??= now;
            current.RevokedByUserId = userId;
            current.RevocationReason = reason;
            current.UpdatedAtUtc = now;
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new OkObjectResult(new { paymentLinkId = linkId, status = "Cancelled", reservationReleased = true });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            _db.ChangeTracker.Clear();
            _logger.LogWarning(ex, "Hosted link cancellation uncertain. HospitalId={HospitalId}, LinkId={LinkId}", hospitalId, linkId);
            return Error(502, "Cancellation uncertain. Reconcile before retrying.", linkId);
        }
    }
}
