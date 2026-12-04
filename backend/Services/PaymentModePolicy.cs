
using System;
using System.Diagnostics.CodeAnalysis;

namespace AuthDemo.Services;

public static class PaymentModePolicy
{
    public const string TestMode = "Test";
    public const string LiveMode = "Live";

    // =====================================================
    // NORMALIZE MERCHANT PAYMENT MODE
    // =====================================================

    public static string NormalizeMode(string? mode)
    {
        if (string.Equals(
                mode?.Trim(),
                TestMode,
                StringComparison.OrdinalIgnoreCase))
        {
            return TestMode;
        }

        if (string.Equals(
                mode?.Trim(),
                LiveMode,
                StringComparison.OrdinalIgnoreCase))
        {
            return LiveMode;
        }

        throw new InvalidOperationException(
            "Merchant payment mode must be Test or Live.");
    }

    // =====================================================
    // VALIDATE PAYMENT MODE
    // =====================================================

    public static bool IsValidMode([NotNullWhen(true)] string? mode)
    {
        return mode is TestMode or LiveMode;
    }

    public static bool IsTestMode([NotNullWhen(true)] string? mode)
    {
        return mode == TestMode;
    }

    public static bool IsLiveMode([NotNullWhen(true)] string? mode)
    {
        return mode == LiveMode;
    }

    // =====================================================
    // VALIDATE MERCHANT AND TRANSACTION MODE
    // =====================================================

    public static bool IsModeAllowed(
        string? transactionMode,
        string? merchantMode)
    {
        return IsValidMode(transactionMode) &&
               IsValidMode(merchantMode) &&
               string.Equals(
                   transactionMode,
                   merchantMode,
                   StringComparison.Ordinal);
    }

    public static void EnsureModeAllowed(
        string? transactionMode,
        string? merchantMode)
    {
        if (!IsModeAllowed(transactionMode, merchantMode))
        {
            throw new InvalidOperationException(
                "Transaction mode does not match the " +
                "original merchant credential mode.");
        }
    }

    // =====================================================
    // DYNAMIC CASHFREE GATEWAY URL
    // =====================================================

    public static string GetGatewayBaseUrl(string? merchantMode)
    {
        return NormalizeMode(merchantMode) switch
        {
            TestMode => "https://sandbox.cashfree.com/pg/",

            LiveMode => "https://api.cashfree.com/pg/",

            _ => throw new InvalidOperationException(
                "Invalid Cashfree merchant mode.")
        };
    }

    // =====================================================
    // PAYMENT ALLOCATION
    // =====================================================

    public static bool CanAllocate(
        string? transactionMode,
        string? merchantMode,
        bool paymentVerified,
        bool merchantIdentityVerified,
        bool financialEnvironmentVerified)
    {
        return IsModeAllowed(transactionMode, merchantMode) &&
               paymentVerified &&
               merchantIdentityVerified &&
               financialEnvironmentVerified;
    }

    // =====================================================
    // SUBSCRIPTION ACTIVATION
    // =====================================================

    public static bool CanActivateSubscription(
        string? transactionMode,
        string? merchantMode,
        bool paymentVerified,
        bool merchantIdentityVerified,
        bool financialEnvironmentVerified)
    {
        return CanAllocate(
            transactionMode,
            merchantMode,
            paymentVerified,
            merchantIdentityVerified,
            financialEnvironmentVerified);
    }

    // =====================================================
    // REFUND VALIDATION
    // =====================================================

    public static bool CanProcessRefund(
        string? originalTransactionMode,
        string? originalMerchantMode,
        bool originalPaymentVerified)
    {
        return IsModeAllowed(
                   originalTransactionMode,
                   originalMerchantMode) &&
               originalPaymentVerified;
    }

    // =====================================================
    // ACTUAL BANK SETTLEMENT
    // =====================================================

    public static bool CanConfirmBankSettlement(string? mode)
    {
        return IsLiveMode(mode);
    }

    // =====================================================
    // ACTUAL CHARGEBACK ADJUSTMENT
    // =====================================================

    public static bool CanApplyChargebackAdjustment(string? mode)
    {
        return IsLiveMode(mode);
    }

    // =====================================================
    // PAYMENT NOTIFICATION TITLE
    // =====================================================

    public static string GetNotificationTitle(
        string title,
        string? mode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var normalizedMode = NormalizeMode(mode);

        return normalizedMode == TestMode
            ? $"TEST - {title.Trim()}"
            : title.Trim();
    }

    // =====================================================
    // PAYMENT NOTIFICATION MESSAGE
    // =====================================================

    public static string GetNotificationMessage(
        string message,
        string? mode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var normalizedMode = NormalizeMode(mode);

        return normalizedMode == TestMode
            ? $"Sandbox payment. No real money transferred. {message.Trim()}"
            : message.Trim();
    }
}
