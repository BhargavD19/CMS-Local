using System;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Linq;
using System.Threading.Tasks;
using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace AuthDemo.Services;

/// <summary>
/// Creates hospital-specific Cashfree payment orders.
///
/// The caller must authorize access to the billing record
/// before invoking this service.
///
/// This service does not capture payments, reconcile payments,
/// or allocate money to invoices.
/// </summary>
public sealed class HospitalPaymentOrderService
{
    private readonly AppDbContext _db;
    private readonly HospitalCashfreeGatewayService _gateway;
    private readonly ILogger<HospitalPaymentOrderService> _logger;
    private readonly IConfiguration? _configuration;

    public HospitalPaymentOrderService(
        AppDbContext db,
        HospitalCashfreeGatewayService gateway,
        ILogger<HospitalPaymentOrderService> logger,
        IConfiguration? configuration = null)
    {
        _db = db;
        _gateway = gateway;
        _logger = logger;
        _configuration = configuration;
    }

    public Task<IActionResult> CreateAsync(
        int hospitalId, Billing bill, decimal? amount, string? idempotencyKey)
        => CreateCoreAsync(hospitalId, bill, amount, idempotencyKey,
            false, null, null, CancellationToken.None);

    // A QR uses the same order and invoice reservation, not a second QR ledger.
    // The caller must authorize the invoice and use a stable idempotency key.
    public Task<IActionResult> CreateDynamicQrAsync(
        int hospitalId, Billing bill, decimal amount, string idempotencyKey,
        string desktopBrowser, string desktopOs, CancellationToken ct = default)
        => CreateCoreAsync(hospitalId, bill, amount, idempotencyKey,
            true, desktopBrowser, desktopOs, ct);

    // Caller must authenticate the patient and enforce appointment ownership.
    // Reuse the same invoice reservation and gateway order as staff checkout.
    public async Task<IActionResult> CreateForAppointmentAsync(
        int hospitalId, int patientId, int appointmentId,
        string idempotencyKey, CancellationToken ct = default)
    {
        if (hospitalId <= 0 || patientId <= 0 || appointmentId <= 0 ||
            string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length > 100)
            return new BadRequestObjectResult(new { message = "Valid appointment context and stable idempotency key required." });

        var bills = await _db.Billings.AsNoTracking()
            .Where(x => x.HospitalId == hospitalId && x.PatientId == patientId &&
                x.AppointmentId == appointmentId && x.BillingType == "OP")
            .Take(2).ToListAsync(ct);
        if (bills.Count != 1)
            return new ConflictObjectResult(new { message = "Unique appointment invoice required." });

        return await CreateCoreAsync(hospitalId, bills[0], null,
            idempotencyKey, false, null, null, ct, appointmentId);
    }

    private async Task<IActionResult> CreateCoreAsync(
        int hospitalId, Billing bill, decimal? amount, string? idempotencyKey,
        bool qr, string? desktopBrowser, string? desktopOs, CancellationToken ct,
        int? appointmentId = null)
    {
        ct.ThrowIfCancellationRequested();
        if (hospitalId <= 0 ||
            bill == null ||
            bill.HospitalId != hospitalId)
        {
            return new ForbidResult();
        }

        if (bill.TotalAmount <= 0)
        {
            return new BadRequestObjectResult(new
            {
                message = "Invoice total must be greater than zero."
            });
        }

        if (decimal.Round(bill.TotalAmount, 2) !=
            bill.TotalAmount)
        {
            return new BadRequestObjectResult(new
            {
                message = "Invoice total has invalid decimal precision."
            });
        }

        idempotencyKey = idempotencyKey?.Trim();

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            idempotencyKey = null;

        // Reserve a private key namespace so checkout cannot reuse a QR order.
        if (idempotencyKey?.StartsWith("qr:", StringComparison.OrdinalIgnoreCase) == true)
            return new BadRequestObjectResult(new { message = "Reserved idempotency key prefix." });

        if (idempotencyKey?.StartsWith("appt:", StringComparison.OrdinalIgnoreCase) == true)
            return new BadRequestObjectResult(new { message = "Reserved idempotency key prefix." });

        if (appointmentId.HasValue)
        {
            if (idempotencyKey == null)
                return new BadRequestObjectResult(new { message = "Stable idempotency key required." });
            var fingerprint = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes($"{hospitalId}:{bill.PatientId}:{appointmentId}:{idempotencyKey}")));
            idempotencyKey = "appt:" + fingerprint;
        }

        if (qr)
        {
            if (idempotencyKey == null || idempotencyKey.Length > 97 ||
                desktopBrowser is not ("chrome" or "edge" or "firefox" or "safari" or "others") ||
                desktopOs is not ("windows" or "macos" or "linux" or "others"))
                return new BadRequestObjectResult(new { message = "QR requires a stable key (maximum 97 characters) and supported desktop browser and OS." });
            idempotencyKey = "qr:" + idempotencyKey;
        }

        if (idempotencyKey?.Length > 100)
        {
            return new BadRequestObjectResult(new
            {
                message = "IdempotencyKey cannot exceed 100 characters."
            });
        }

        if (amount.HasValue &&
            (amount.Value <= 0 ||
             decimal.Round(amount.Value, 2) != amount.Value))
        {
            return new BadRequestObjectResult(new
            {
                message = "Payment amount must be positive " +
                          "with at most two decimal places."
            });
        }

        // Check existing order for the same idempotency key.
        if (idempotencyKey != null && !appointmentId.HasValue)
        {
            var previous = await _db.HospitalPaymentOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.HospitalId == hospitalId &&
                    x.IdempotencyKey == idempotencyKey, ct);

            if (previous != null)
            {
                return ReuseExistingOrder(
                    hospitalId,
                    bill,
                    amount,
                    previous, qr);
            }
        }

        var merchant = await _db.HospitalMerchantSettings
            .AsNoTracking()
            .SingleOrDefaultAsync(x =>
                x.HospitalId == hospitalId, ct);

        if (merchant == null ||
            !merchant.IsEnabled || !merchant.IsCredentialVerified || merchant.Provider != "Cashfree" ||
            (merchant.Mode == "Live" && (merchant.KycStatus != "Approved" ||
            string.IsNullOrWhiteSpace(merchant.ProviderMerchantAccountId))))
        {
            return new ConflictObjectResult(new
            {
                message =
                    "Hospital Cashfree merchant is not approved or enabled."
            });
        }

        if (!PaymentModePolicy.IsValidMode(merchant.Mode))
        {
            return new ConflictObjectResult(new
            {
                message = "Invalid hospital Cashfree mode."
            });
        }

        if (!IsFinancialEnvironmentAllowed(merchant.Mode))
            return new ConflictObjectResult(new { message = "Merchant mode does not match the configured financial database environment." });

        var patient = await _db.Patients.AsNoTracking().SingleOrDefaultAsync(x =>
            x.Id == bill.PatientId && x.HospitalId == hospitalId, ct);
        if (patient == null || string.IsNullOrWhiteSpace(patient.Phone))
            return new BadRequestObjectResult(new { message = "Patient phone is required for Cashfree." });
        var phone = patient.Phone.Trim();
        if (phone.StartsWith("+91")) phone = phone[3..].Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(phone, "^[0-9]{10}$"))
            return new BadRequestObjectResult(new { message = "Valid 10-digit patient phone is required." });

        HospitalPaymentOrder order;
        decimal charge;
        decimal available;

        // Reserve the invoice amount before contacting Cashfree.
        await using (var reservation =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct))
        {
            var currentBill = await _db.Billings
                .FromSqlInterpolated($"SELECT * FROM [Billings] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {bill.Id} AND [HospitalId] = {hospitalId}")
                .AsNoTracking().SingleOrDefaultAsync(ct);
            if (currentBill == null || currentBill.PatientId != bill.PatientId ||
                currentBill.BranchId != bill.BranchId || currentBill.TotalAmount != bill.TotalAmount ||
                currentBill.Status is "Cancelled" or "Canceled" or "Voided")
                return new ConflictObjectResult(new { message = "Invoice changed. Reload before payment." });

            // Recheck the merchant under the reservation transaction for every order type.
            if (!await _db.HospitalMerchantSettings.AsNoTracking().AnyAsync(x =>
                x.HospitalId == hospitalId && x.Provider == "Cashfree" &&
                x.Mode == merchant.Mode && x.IsEnabled && x.IsCredentialVerified &&
                x.ProviderMerchantAccountId == merchant.ProviderMerchantAccountId &&
                (x.Mode == "Test" || x.KycStatus == "Approved"), ct))
                return new ConflictObjectResult(new { message = "Merchant configuration changed. Reload before payment." });

            // The invoice ledger is shared by payment methods. Do not mix gateway modes.
            if (await _db.HospitalPaymentOrders.AsNoTracking().AnyAsync(x =>
                    x.HospitalId == hospitalId && x.BillingId == bill.Id && x.Mode != merchant.Mode, ct) ||
                await _db.HospitalPaymentTransactions.AsNoTracking().AnyAsync(x =>
                    x.HospitalId == hospitalId && x.BillingId == bill.Id && x.Mode != merchant.Mode, ct) ||
                await _db.HospitalPaymentLinks.AsNoTracking().AnyAsync(x =>
                    x.HospitalId == hospitalId && x.BillingId == bill.Id && x.Mode != merchant.Mode, ct))
                return new ConflictObjectResult(new { message = "Invoice contains payment records from another gateway environment. Reconcile before payment." });

            if (appointmentId.HasValue)
            {
                if (currentBill.AppointmentId != appointmentId || currentBill.BillingType != "OP" ||
                    currentBill.BranchId is not > 0 ||
                    !await _db.Appointments.AsNoTracking().AnyAsync(x =>
                        x.Id == appointmentId && x.HospitalId == hospitalId &&
                        x.PatientId == bill.PatientId && x.BranchId == currentBill.BranchId &&
                        x.Status != "Cancelled" && x.Status != "Canceled", ct))
                    return new ConflictObjectResult(new { message = "Appointment invoice context mismatch." });

                if (string.IsNullOrWhiteSpace(merchant.ProviderMerchantAccountId) ||
                    !await _db.HospitalMerchantSettings.AsNoTracking().AnyAsync(x =>
                        x.HospitalId == hospitalId && x.Provider == "Cashfree" &&
                        x.Mode == merchant.Mode && x.IsEnabled && x.IsCredentialVerified &&
                        x.ProviderMerchantAccountId == merchant.ProviderMerchantAccountId &&
                        (x.Mode == "Test" || x.KycStatus == "Approved"), ct))
                    return new ConflictObjectResult(new { message = "Appointment merchant context requires verification." });

                // Legacy attempts have no shared reservation. Never assume they are safe to ignore.
                if (await _db.PatientAppointmentPayments.AsNoTracking().AnyAsync(x =>
                    x.AppointmentId == appointmentId &&
                    (x.Provider == null || x.Provider != "Cashfree" || x.HospitalLocalOrderId == null), ct))
                    return new ConflictObjectResult(new { message = "Historical appointment payment requires reconciliation." });
            }

            // Recheck the idempotency key inside the transaction.
            if (idempotencyKey != null)
            {
                var previous = await _db.HospitalPaymentOrders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.HospitalId == hospitalId &&
                        x.IdempotencyKey == idempotencyKey, ct);

                if (previous != null)
                {
                    if (appointmentId.HasValue &&
                        !await _db.PatientAppointmentPayments.AsNoTracking().AnyAsync(x =>
                            x.AppointmentId == appointmentId && x.PatientId == bill.PatientId &&
                            x.HospitalId == hospitalId && x.BillingId == bill.Id &&
                            x.HospitalLocalOrderId == previous.LocalOrderId &&
                            x.Provider == "Cashfree" && x.Mode == merchant.Mode &&
                            x.CashfreeCredentialId == previous.CashfreeCredentialId &&
                            x.ProviderMerchantAccountId == merchant.ProviderMerchantAccountId, ct))
                        return new ConflictObjectResult(new { message = "Existing appointment payment requires reconciliation." });

                    return ReuseExistingOrder(
                        hospitalId,
                        bill,
                        amount,
                        previous, qr);
                }
            }

            var credential = await _db.CashfreeMerchantCredentials.AsNoTracking()
                .SingleOrDefaultAsync(x => x.MerchantType == "Hospital" &&
                    x.HospitalId == hospitalId && x.Mode == merchant.Mode &&
                    x.IsActive && x.IsVerified && x.RetiredAt == null, ct);
            if (credential == null || !credential.HasStoredCredentials() ||
                !PaymentModePolicy.IsModeAllowed(merchant.Mode, credential.Mode) || !credential.CanUseForNewPayments("Hospital", hospitalId, merchant.Mode))
                return new ConflictObjectResult(new { message = "Verified Cashfree credentials are required." });

            var paid = await _db.BillingPaymentTransactions
                .AsNoTracking()
                .Where(x =>
                    x.HospitalId == hospitalId &&
                    x.BillingId == bill.Id &&
                    x.Status == "Paid")
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

            var refunded = await _db.HospitalPaymentRefunds
                .AsNoTracking()
                .Where(x =>
                    x.HospitalId == hospitalId &&
                    x.BillingId == bill.Id &&
                    (x.Status == "processed" || x.Status == "SUCCESS"))
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

            var lostDisputes = await _db.HospitalPaymentDisputes.AsNoTracking()
                .Where(x => x.HospitalId == hospitalId &&
                    x.Transaction.BillingId == bill.Id && x.Status == "Lost")
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            if (paid < 0m || refunded < 0m || lostDisputes < 0m ||
                refunded + lostDisputes > paid)
                return new ConflictObjectResult(new { message = "Invoice ledger requires reconciliation." });

            var alreadyPaid = paid - refunded - lostDisputes;

            var reserved = await _db.HospitalPaymentOrders
                .AsNoTracking()
                .Where(x =>
                    x.HospitalId == hospitalId &&
                    x.BillingId == bill.Id &&
                    x.Status != "Captured" && x.Status != "Cancelled")
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

            // Legacy standalone QR records can still represent outstanding funds.
            // New order-backed QR attempts never insert a second reservation here.
            var legacyQrReserved = await _db.HospitalPaymentQrs.AsNoTracking()
                .Where(x => x.HospitalId == hospitalId && x.BillingId == bill.Id &&
                    (x.Status == "Active" || x.Status == "Creating" || x.Status == "ReviewRequired"))
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            reserved += legacyQrReserved;

            // Hosted payment links reserve invoice funds independently of orders.
            // Use the same invoice lock as HospitalPaymentLinkService.
            // Never release a reservation merely because the local expiry passed.
            var linkRows = _db.HospitalPaymentLinks.AsNoTracking()
                .Where(x => x.HospitalId == hospitalId && x.BillingId == bill.Id &&
                    x.Provider == "Cashfree" && x.Status != "Paid" &&
                    !(x.Status == "Cancelled" && x.GatewayCancelledAtUtc != null));

            if (await linkRows.AnyAsync(x => x.Amount == null || x.Amount <= 0m ||
                    x.Currency != "INR", ct))
                return new ConflictObjectResult(new { message = "Payment link reservation requires reconciliation." });

            var paymentLinkReserved = await linkRows.SumAsync(x => x.Amount, ct) ?? 0m;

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
                    t.Amount == x.Amount && _db.BillingPaymentTransactions.Any(l =>
                        l.Id == t.BillingPaymentTransactionId && l.HospitalId == hospitalId &&
                        l.BillingId == bill.Id && l.PaymentMethod == "Cashfree" &&
                        l.ReferenceNumber == t.GatewayPaymentId && l.Status == "Paid" &&
                        l.Amount == t.Amount))), ct))
                return new ConflictObjectResult(new { message = "Paid payment link requires ledger reconciliation." });

            if (reserved < 0m || legacyQrReserved < 0m || paymentLinkReserved < 0m)
                return new ConflictObjectResult(new { message = "Invalid payment reservations require reconciliation." });

            // Until link-to-order conversion is implemented atomically, count both
            // unresolved reservations conservatively rather than risk overpayment.
            reserved += paymentLinkReserved;


            available = Math.Round(
                bill.TotalAmount - alreadyPaid - reserved,
                2,
                MidpointRounding.AwayFromZero);

            if (available <= 0)
            {
                return new ConflictObjectResult(new
                {
                    message =
                        "Invoice has no unreserved outstanding balance.",
                    outstandingAmount = Math.Max(
                        0m,
                        bill.TotalAmount - alreadyPaid),
                    reservedAmount = reserved,
                    reservedPaymentLinkAmount = paymentLinkReserved
                });
            }

            charge = amount ?? available;

            if (charge <= 0 ||
                charge > available ||
                decimal.Round(charge, 2) != charge)
            {
                return new BadRequestObjectResult(new
                {
                    message =
                        "Payment amount must be positive and " +
                        "cannot exceed the available balance.",
                    availableAmount = available
                });
            }

            order = new HospitalPaymentOrder
            {
                HospitalId = hospitalId,
                BillingId = bill.Id,
                PatientId = bill.PatientId,
                BranchId = bill.BranchId,
                Amount = charge,
                Currency = "INR",
                Mode = merchant.Mode,
                IdempotencyKey = idempotencyKey,
                Status = "Creating",
                CashfreeCredentialId = credential.Id,
                ExpiresAt = null
            };

            order.GatewayOrderId = order.LocalOrderId;
            _db.HospitalPaymentOrders.Add(order);

            if (appointmentId.HasValue)
            {
                // Both records commit together before the remote order is created.
                _db.PatientAppointmentPayments.Add(new PatientAppointmentPayment
                {
                    AppointmentId = appointmentId.Value,
                    HospitalId = hospitalId,
                    PatientId = bill.PatientId,
                    BranchId = bill.BranchId,
                    BillingId = bill.Id,
                    Amount = charge,
                    Currency = "INR",
                    Mode = order.Mode,
                    Provider = "Cashfree",
                    CashfreeCredentialId = credential.Id,
                    ProviderMerchantAccountId = merchant.ProviderMerchantAccountId,
                    LocalOrderId = order.LocalOrderId,
                    HospitalLocalOrderId = order.LocalOrderId,
                    GatewayOrderId = order.GatewayOrderId,
                    GatewayIdempotencyKey = Guid.ParseExact(order.LocalOrderId, "N"),
                    IdempotencyKey = idempotencyKey,
                    RequestFingerprint = idempotencyKey![5..],
                    Status = "Creating"
                });
            }

            await _db.SaveChangesAsync(ct);
            await reservation.CommitAsync(ct);
        }

        try
        {
            // LocalOrderId is a persisted GUID in N format; use the same
            // order ID and mutation key for reconciliation and retries.
            var created = await _gateway.CreateOrderWithCredentialAsync(
                hospitalId, order.Mode, charge, order.LocalOrderId,
                $"patient_{hospitalId}_{order.PatientId}", phone,
                Guid.ParseExact(order.LocalOrderId, "N"), order.CashfreeCredentialId, ct);

            if (created.CashfreeCredentialId != order.CashfreeCredentialId ||
                created.GatewayOrderId != order.GatewayOrderId)
                throw new InvalidOperationException("Cashfree order identity mismatch.");

            // Read authoritative expiry before initiating a QR; do not release
            // reservations solely because an expiry timestamp passes.
            var remoteOrder = await _gateway.FetchOrderAsync(hospitalId, order.Mode,
                order.GatewayOrderId!, order.CashfreeCredentialId!.Value, ct);
            if (!remoteOrder.TryGetProperty("order_expiry_time", out var expiryValue) ||
                expiryValue.ValueKind != System.Text.Json.JsonValueKind.String ||
                !DateTimeOffset.TryParse(expiryValue.GetString(), CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal, out var remoteExpiry) ||
                remoteExpiry <= DateTimeOffset.UtcNow)
                throw new InvalidOperationException("Cashfree order expiry could not be verified.");

            var nextStatus = qr ? "QrInitiating" : "Pending";
            var changed = await _db.HospitalPaymentOrders
                .Where(x => x.Id == order.Id && x.HospitalId == hospitalId && x.Status == "Creating")
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.PaymentSessionId, created.PaymentSessionId)
                    .SetProperty(x => x.CfOrderId, created.CfOrderId)
                    .SetProperty(x => x.ExpiresAt, (DateTime?)remoteExpiry.UtcDateTime)
                    .SetProperty(x => x.Status, nextStatus), ct);
            if (changed != 1)
                return new ConflictObjectResult(new { message = "Order state changed. Check payment status." });
            if (appointmentId.HasValue)
            {
                var appointmentChanged = await _db.PatientAppointmentPayments
                    .Where(x => x.HospitalLocalOrderId == order.LocalOrderId &&
                        x.HospitalId == hospitalId && x.AppointmentId == appointmentId &&
                        x.Status == "Creating" && !x.GatewayPaymentVerified && !x.AllocationCompleted)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.CfOrderId, created.CfOrderId)
                        .SetProperty(x => x.ExpiresAt, (DateTime?)remoteExpiry.UtcDateTime)
                        .SetProperty(x => x.UpdatedAtUtc, (DateTime?)DateTime.UtcNow)
                        .SetProperty(x => x.Status, "Pending"), ct);
                if (appointmentChanged != 1)
                    return new ConflictObjectResult(new { message = "Appointment payment state changed. Check payment status.", order.LocalOrderId });
            }

            order.Status = nextStatus;
            order.PaymentSessionId = created.PaymentSessionId;
            order.CfOrderId = created.CfOrderId;
            _db.Entry(order).State = EntityState.Detached;

            if (qr)
            {
                // Separate deterministic mutation key from Create Order's key.
                // It is derived from the durable local order identity.
                var keyBytes = System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes("hospital-qr:" + order.LocalOrderId));
                var qrAttemptKey = new Guid(keyBytes.AsSpan(0, 16));
                var qrExpiry = DateTimeOffset.UtcNow.AddMinutes(15);
                if (qrExpiry > remoteExpiry) qrExpiry = remoteExpiry;
                var result = await _gateway.CreateDynamicQrAsync(hospitalId, order.Mode,
                    order.GatewayOrderId!, charge, order.CashfreeCredentialId.Value,
                    qrAttemptKey, qrExpiry, desktopBrowser!, desktopOs!, ct);

                // The payment ID identifies an attempt, not a captured payment.
                // Do not mark the invoice paid here. A webhook may win this race.
                var saved = await _db.HospitalPaymentOrders
                    .Where(x => x.Id == order.Id && x.HospitalId == hospitalId &&
                        x.Status == "QrInitiating" &&
                        (x.GatewayPaymentId == null || x.GatewayPaymentId == result.GatewayPaymentId))
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.GatewayPaymentId, result.GatewayPaymentId)
                        .SetProperty(x => x.Status, "QrIssued"), ct);
                if (saved != 1)
                    return new ConflictObjectResult(new { message = "QR order state changed. Check payment status.", order.LocalOrderId });

                return new OkObjectResult(new
                {
                    order.LocalOrderId,
                    gatewayOrderId = order.GatewayOrderId,
                    gatewayPaymentId = result.GatewayPaymentId,
                    amount = charge,
                    currency = result.Currency,
                    mode = order.Mode,
                    isSandbox = order.Mode == PaymentModePolicy.TestMode,
                    status = "QrIssued",
                    action = result.Action,
                    data = result.Data,
                    requestedQrExpiryUtc = result.RequestedExpiryUtc,
                    orderExpiresAtUtc = remoteExpiry.UtcDateTime,
                    reused = false
                });
            }

            _logger.LogInformation(
                "Hospital payment order created. " +
                "HospitalId={HospitalId}, " +
                "BillingId={BillingId}, " +
                "LocalOrderId={LocalOrderId}",
                hospitalId,
                bill.Id,
                order.LocalOrderId);

            return new OkObjectResult(new
            {
                order.LocalOrderId,
                gatewayOrderId = order.GatewayOrderId,
                amount = charge,
                currency = "INR",
                paymentSessionId = order.PaymentSessionId,
                status = order.Status,
                outstandingAmount = available,
                mode = order.Mode,
                isSandbox = order.Mode == PaymentModePolicy.TestMode,
                reused = false
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            _db.Entry(order).State = EntityState.Detached;
            throw;
        }
        catch (Exception ex)
        {
            // The remote Cashfree order might have been created
            // even if the local response or database update failed.
            // Do not automatically create another order.
            _logger.LogError(
                ex,
                "Hospital Cashfree order creation outcome uncertain. " +
                "HospitalId={HospitalId}, " +
                "BillingId={BillingId}, " +
                "LocalOrderId={LocalOrderId}",
                hospitalId,
                bill.Id,
                order.LocalOrderId);

            // Keep the reservation until remote status is confirmed. A timeout
            // is not proof of failure. Recovery must resolve Creating orders.
            _db.Entry(order).State = EntityState.Detached;

            return new ObjectResult(new
            {
                message =
                    "Payment order or QR creation could not be confirmed. " +
                    "Check the payment status before retrying.",
                order.LocalOrderId
            })
            {
                StatusCode = 502
            };
        }
    }

    /// <summary>
    /// Reuses an existing pending Cashfree order only
    /// when hospital, invoice and amount match.
    /// </summary>
    private IActionResult ReuseExistingOrder(
        int hospitalId,
        Billing bill,
        decimal? amount,
        HospitalPaymentOrder previous, bool qr)
    {
        if (previous.HospitalId != hospitalId || previous.BillingId != bill.Id ||
            previous.PatientId != bill.PatientId || previous.BranchId != bill.BranchId ||
            (amount.HasValue &&
             previous.Amount != amount.Value))
        {
            return new ConflictObjectResult(new
            {
                message =
                    "This idempotency key belongs to a " +
                    "different invoice or amount."
            });
        }

        if (!IsFinancialEnvironmentAllowed(previous.Mode))
            return new ConflictObjectResult(new { message = "Existing order belongs to a different financial environment.", previous.LocalOrderId });

        // QR response payload is not persisted by the current schema. Never
        // issue a fresh QR on retry or return a checkout session for a QR order.
        if (qr)
            return new ConflictObjectResult(new
            {
                message = "QR attempt already exists. Check its status before starting another attempt.",
                previous.LocalOrderId,
                status = previous.Status
            });

        if (previous.Status != "Pending" ||
            string.IsNullOrWhiteSpace(
                previous.GatewayOrderId) ||
            (previous.ExpiresAt.HasValue &&
             previous.ExpiresAt <= DateTime.UtcNow))
        {
            return new ConflictObjectResult(new
            {
                message =
                    "This payment attempt is no longer pending. " +
                    "Check the existing payment status before starting another attempt."
            });
        }

        if (previous.CashfreeCredentialId == null ||
            string.IsNullOrWhiteSpace(previous.PaymentSessionId))
            return new ConflictObjectResult(new { message = "Cashfree session is unavailable. Reconcile the order." });

        return new OkObjectResult(new
        {
            previous.LocalOrderId,
            gatewayOrderId = previous.GatewayOrderId,
            amount = previous.Amount,
            currency = previous.Currency,
            paymentSessionId = previous.PaymentSessionId,
            status = previous.Status,
            mode = previous.Mode,
            isSandbox = previous.Mode == PaymentModePolicy.TestMode,
            reused = true
        });
    }

    private bool IsFinancialEnvironmentAllowed(string? mode)
    {
        if (!PaymentModePolicy.IsValidMode(mode))
            return false;

        var sandboxServer = _configuration?["Payments:SandboxIsolation:Server"]?.Trim();
        var sandboxDatabase = _configuration?["Payments:SandboxIsolation:Database"]?.Trim();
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
}
