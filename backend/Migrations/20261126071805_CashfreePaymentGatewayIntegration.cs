using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class CashfreePaymentGatewayIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "SubscriptionPurchases",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfOrderId",
                table: "SubscriptionPurchases",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentIdempotencyKey",
                table: "SubscriptionPurchases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentSessionId",
                table: "SubscriptionPurchases",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "HospitalPaymentWebhookEvents",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApiVersion",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BillingId",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfLinkId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfOrderId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfRefundId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeduplicationKey",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DuplicateDeliveryCount",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EventCategory",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FinancialImpactApplied",
                table: "HospitalPaymentWebhookEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinancialImpactAppliedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayChargebackId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayDisputeId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayEventAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayLinkId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayPaymentId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayQrId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayRefundId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewaySettlementId",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayVerified",
                table: "HospitalPaymentWebhookEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayVerifiedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentDisputeId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentLinkId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentOrderId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentQrId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentRefundId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentTransactionId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalSettlementRecordId",
                table: "HospitalPaymentWebhookEvents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastDuplicateReceivedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastErrorAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorCode",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastProcessingAttemptAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReceivedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReconciliationAttemptAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastRetryAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextRetryAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayloadHash",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayloadSanitized",
                table: "HospitalPaymentWebhookEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ProcessingAttemptCount",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessingLeaseExpiresAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessingStartedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcessingToken",
                table: "HospitalPaymentWebhookEvents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReconciledAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReconciliationNotes",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresManualReview",
                table: "HospitalPaymentWebhookEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RetryDisabled",
                table: "HospitalPaymentWebhookEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNotes",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedByUserId",
                table: "HospitalPaymentWebhookEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SignatureVerified",
                table: "HospitalPaymentWebhookEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignatureVerifiedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "HospitalPaymentWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WebhookTimestamp",
                table: "HospitalPaymentWebhookEvents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentRefunds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfRefundId",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureCode",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GatewayIdempotencyKey",
                table: "HospitalPaymentRefunds",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayOrderId",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayPaymentId",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayRequestedAtUtc",
                table: "HospitalPaymentRefunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalPaymentRefunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastRefundReconciliationAttemptAtUtc",
                table: "HospitalPaymentRefunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mode",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RefundReconciliationAttemptCount",
                table: "HospitalPaymentRefunds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RefundReconciliationNotes",
                table: "HospitalPaymentRefunds",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RefundRequiresManualReview",
                table: "HospitalPaymentRefunds",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RequestedByUserId",
                table: "HospitalPaymentRefunds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "HospitalPaymentRefunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfOrderId",
                table: "HospitalPaymentOrders",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentSessionId",
                table: "HospitalPaymentOrders",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "HospitalPaymentLinks",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "HospitalPaymentLinks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentLinks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfLinkId",
                table: "HospitalPaymentLinks",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "HospitalPaymentLinks",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureCode",
                table: "HospitalPaymentLinks",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "HospitalPaymentLinks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayCancelledAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayCreatedAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayExpiresAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GatewayIdempotencyKey",
                table: "HospitalPaymentLinks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayLinkId",
                table: "HospitalPaymentLinks",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayOrderId",
                table: "HospitalPaymentLinks",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayPaymentId",
                table: "HospitalPaymentLinks",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayPaymentLinkUrl",
                table: "HospitalPaymentLinks",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayRequestedAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "HospitalPaymentLinks",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentOrderId",
                table: "HospitalPaymentLinks",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentTransactionId",
                table: "HospitalPaymentLinks",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "HospitalPaymentLinks",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReconciliationAttemptAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mode",
                table: "HospitalPaymentLinks",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PaidAmount",
                table: "HospitalPaymentLinks",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PatientId",
                table: "HospitalPaymentLinks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "HospitalPaymentLinks",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "HospitalPaymentLinks",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReconciledAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReconciliationAttemptCount",
                table: "HospitalPaymentLinks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReconciliationNotes",
                table: "HospitalPaymentLinks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresManualReview",
                table: "HospitalPaymentLinks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RevocationReason",
                table: "HospitalPaymentLinks",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RevokedByUserId",
                table: "HospitalPaymentLinks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "HospitalPaymentLinks",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "HospitalPaymentLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcceptanceReason",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AcceptedByUserId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BillingId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ChargebackAmount",
                table: "HospitalPaymentDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContestReason",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContestedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContestedByUserId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DisputeFeeAmount",
                table: "HospitalPaymentDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisputeStage",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DisputeTaxAmount",
                table: "HospitalPaymentDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisputeType",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EvidenceNotes",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EvidenceSubmittedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EvidenceSubmittedByUserId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureCode",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinancialImpactAmount",
                table: "HospitalPaymentDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FinancialImpactApplied",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinancialImpactAppliedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FinancialReversalApplied",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinancialReversalAppliedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayChargebackId",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayClosedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayCreatedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayOrderId",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayReversalSettlementId",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewaySettlementId",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayUpdatedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentOrderId",
                table: "HospitalPaymentDisputes",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionCompletedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionIdempotencyKey",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionRequestedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastActionRequestedByUserId",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionStatus",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastGatewayActionIdempotencyKey",
                table: "HospitalPaymentDisputes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayEventAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReconciliationAttemptAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastRequestedAction",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastWebhookEventId",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastWebhookEventType",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastWebhookReceivedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mode",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextReconciliationAttemptAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonCode",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonDescription",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReconciledAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReconciliationAttemptCount",
                table: "HospitalPaymentDisputes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReconciliationNotes",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresManualReview",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutionNotes",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ReversedAmount",
                table: "HospitalPaymentDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SettlementReconciledAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SettlementReconciliationNotes",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SettlementReconciliationStatus",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivatedAt",
                table: "HospitalMerchantSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "HospitalMerchantSettings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CredentialVerificationMessage",
                table: "HospitalMerchantSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeactivatedAt",
                table: "HospitalMerchantSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCredentialVerified",
                table: "HospitalMerchantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCredentialVerifiedAt",
                table: "HospitalMerchantSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfSettlementId",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeduplicationKey",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedSettlementAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayApiVersion",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayCreatedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayEvidenceComplete",
                table: "HospitalGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceHash",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceNotes",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GatewayEvidencePageCount",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayFailedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayProcessedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayReportId",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayReversedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewaySettlementReference",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayUpdatedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayVerified",
                table: "HospitalGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayVerifiedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastErrorAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorCode",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorMessage",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSuccessfulSyncAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSyncAttemptAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedAdjustmentAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedAdjustmentCount",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedChargebackAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedChargebackCount",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedReversalAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedReversalCount",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "MerchantIdentityVerified",
                table: "HospitalGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextReconciliationAttemptAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextSyncAttemptAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayoutVerified",
                table: "HospitalGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PayoutVerifiedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderMerchantAccountId",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RetryDisabled",
                table: "HospitalGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNotes",
                table: "HospitalGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAtUtc",
                table: "HospitalGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedByUserId",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SyncAttemptCount",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAdjustmentAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalChargebackAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCreditAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalDebitAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalRefundAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalReversalAmount",
                table: "HospitalGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnsupportedTransactionCount",
                table: "HospitalGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivatedAt",
                table: "CmsOwnerMerchantSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "CmsOwnerMerchantSettings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CredentialVerificationMessage",
                table: "CmsOwnerMerchantSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeactivatedAt",
                table: "CmsOwnerMerchantSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCredentialVerified",
                table: "CmsOwnerMerchantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCredentialVerifiedAt",
                table: "CmsOwnerMerchantSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfSettlementId",
                table: "CmsGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "CmsGatewaySettlements",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeduplicationKey",
                table: "CmsGatewaySettlements",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExpectedNetAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedSettlementAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayApiVersion",
                table: "CmsGatewaySettlements",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayCreatedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayEvidenceComplete",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayEvidenceFetchedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceHash",
                table: "CmsGatewaySettlements",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceNotes",
                table: "CmsGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GatewayEvidencePageCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayFailedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayProcessedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayReportId",
                table: "CmsGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayReversedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewaySettlementReference",
                table: "CmsGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "CmsGatewaySettlements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GatewayTransactionCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayUpdatedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayVerified",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayVerifiedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastErrorAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorCode",
                table: "CmsGatewaySettlements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorMessage",
                table: "CmsGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayCheckAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReconciliationAttemptAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSuccessfulSyncAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSyncAttemptAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedAdjustmentAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedAdjustmentCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedChargebackAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedChargebackCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedPaymentAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedPaymentCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedRefundAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedRefundCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchedReversalAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MatchedReversalCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "MerchantIdentityVerified",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextReconciliationAttemptAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextSyncAttemptAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayoutVerified",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PayoutVerifiedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "CmsGatewaySettlements",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderMerchantAccountId",
                table: "CmsGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReconciledAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReconciliationAttemptCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReconciliationNotes",
                table: "CmsGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReconciliationStatus",
                table: "CmsGatewaySettlements",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "RequiresManualReview",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RetryDisabled",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNotes",
                table: "CmsGatewaySettlements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedByUserId",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SettlementDifference",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SyncAttemptCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAdjustmentAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalChargebackAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCreditAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalDebitAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalRefundAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalReversalAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnmatchedGatewayTransactionCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnmatchedLocalTransactionCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnmatchedTransactionCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnsupportedTransactionCount",
                table: "CmsGatewaySettlements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CashfreeMerchantCredentials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MerchantType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: true),
                    Mode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EncryptedAppId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EncryptedSecretKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    LastVerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerificationMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActivatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RetiredAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashfreeMerchantCredentials", x => x.Id);
                    table.CheckConstraint("CK_CashfreeCredentials_Active", "[IsActive] = 0 OR ([IsVerified] = 1 AND [RetiredAt] IS NULL)");
                    table.CheckConstraint("CK_CashfreeCredentials_Mode", "[Mode] IN ('Test', 'Live')");
                    table.CheckConstraint("CK_CashfreeCredentials_Owner", "([MerchantType] = 'CMS' AND [HospitalId] IS NULL) OR ([MerchantType] = 'Hospital' AND [HospitalId] IS NOT NULL AND [HospitalId] > 0)");
                    table.CheckConstraint("CK_CashfreeCredentials_Version", "[Version] > 0");
                    table.ForeignKey(
                        name: "FK_CashfreeMerchantCredentials_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_SubscriptionPurchase_CashfreeAttempt",
                table: "SubscriptionPurchases",
                columns: new[] { "CashfreeCredentialId", "PaymentIdempotencyKey" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [PaymentIdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_SubscriptionPurchase_CashfreeOrder",
                table: "SubscriptionPurchases",
                columns: new[] { "CashfreeCredentialId", "CfOrderId" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [CfOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPaymentWebhookEvents_CashfreeCredentialId",
                table: "HospitalPaymentWebhookEvents",
                column: "CashfreeCredentialId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalWebhook_RecoveryQueue",
                table: "HospitalPaymentWebhookEvents",
                columns: new[] { "HospitalId", "EventCategory", "ProcessingStatus", "ReceivedAt" });

            migrationBuilder.CreateIndex(
                name: "UX_HospitalWebhook_CashfreeDedup",
                table: "HospitalPaymentWebhookEvents",
                columns: new[] { "HospitalId", "Mode", "CashfreeCredentialId", "DeduplicationKey" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL AND [DeduplicationKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalRefund_CashfreeGatewayKey",
                table: "HospitalPaymentRefunds",
                columns: new[] { "CashfreeCredentialId", "GatewayIdempotencyKey" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [GatewayIdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalRefund_CashfreeRefund",
                table: "HospitalPaymentRefunds",
                columns: new[] { "CashfreeCredentialId", "CfRefundId" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [CfRefundId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalRefund_CashfreeRequest",
                table: "HospitalPaymentRefunds",
                columns: new[] { "HospitalId", "HospitalPaymentTransactionId", "IdempotencyKey" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalPaymentOrder_CashfreeOrder",
                table: "HospitalPaymentOrders",
                columns: new[] { "CashfreeCredentialId", "CfOrderId" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [CfOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPaymentLinks_HospitalPaymentTransactionId",
                table: "HospitalPaymentLinks",
                column: "HospitalPaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalLink_CashfreeGatewayKey",
                table: "HospitalPaymentLinks",
                columns: new[] { "CashfreeCredentialId", "GatewayIdempotencyKey" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [GatewayIdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalLink_CashfreeLink",
                table: "HospitalPaymentLinks",
                columns: new[] { "CashfreeCredentialId", "GatewayLinkId" },
                unique: true,
                filter: "[CashfreeCredentialId] IS NOT NULL AND [GatewayLinkId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalLink_CashfreeOrder",
                table: "HospitalPaymentLinks",
                column: "HospitalPaymentOrderId",
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [HospitalPaymentOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalLink_CashfreeRequest",
                table: "HospitalPaymentLinks",
                columns: new[] { "HospitalId", "IdempotencyKey" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPaymentDisputes_CashfreeCredentialId",
                table: "HospitalPaymentDisputes",
                column: "CashfreeCredentialId");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalDispute_CashfreeIdentity",
                table: "HospitalPaymentDisputes",
                columns: new[] { "HospitalId", "Mode", "CashfreeCredentialId", "GatewayDisputeId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalGatewaySettlement_CashfreeIdentity",
                table: "HospitalGatewaySettlements",
                columns: new[] { "CashfreeCredentialId", "CfSettlementId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL AND [CfSettlementId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_CmsGatewaySettlement_CashfreeIdentity",
                table: "CmsGatewaySettlements",
                columns: new[] { "CashfreeCredentialId", "CfSettlementId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL AND [CfSettlementId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_BillingPaymentTransactions_CashfreeReference",
                table: "BillingPaymentTransactions",
                column: "ReferenceNumber",
                unique: true,
                filter: "[PaymentMethod] = 'Cashfree' AND [ReferenceNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_CashfreeCredentials_CmsActive",
                table: "CashfreeMerchantCredentials",
                columns: new[] { "MerchantType", "Mode" },
                unique: true,
                filter: "[MerchantType] = 'CMS' AND [IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "UX_CashfreeCredentials_CmsVersion",
                table: "CashfreeMerchantCredentials",
                columns: new[] { "MerchantType", "Mode", "Version" },
                unique: true,
                filter: "[MerchantType] = 'CMS'");

            migrationBuilder.CreateIndex(
                name: "UX_CashfreeCredentials_HospitalActive",
                table: "CashfreeMerchantCredentials",
                columns: new[] { "HospitalId", "Mode" },
                unique: true,
                filter: "[MerchantType] = 'Hospital' AND [IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "UX_CashfreeCredentials_HospitalVersion",
                table: "CashfreeMerchantCredentials",
                columns: new[] { "HospitalId", "Mode", "Version" },
                unique: true,
                filter: "[MerchantType] = 'Hospital'");

            migrationBuilder.AddForeignKey(
                name: "FK_CmsGatewaySettlements_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "CmsGatewaySettlements",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalGatewaySettlements_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalGatewaySettlements",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentDisputes_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentDisputes",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentLinks_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentLinks",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentLinks_HospitalPaymentOrders_HospitalPaymentOrderId",
                table: "HospitalPaymentLinks",
                column: "HospitalPaymentOrderId",
                principalTable: "HospitalPaymentOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentLinks_HospitalPaymentTransactions_HospitalPaymentTransactionId",
                table: "HospitalPaymentLinks",
                column: "HospitalPaymentTransactionId",
                principalTable: "HospitalPaymentTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentOrders_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentOrders",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentRefunds_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentRefunds",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HospitalPaymentWebhookEvents_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentWebhookEvents",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SubscriptionPurchases_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "SubscriptionPurchases",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CmsGatewaySettlements_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalGatewaySettlements_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentDisputes_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentLinks_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentLinks_HospitalPaymentOrders_HospitalPaymentOrderId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentLinks_HospitalPaymentTransactions_HospitalPaymentTransactionId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentOrders_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentRefunds_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropForeignKey(
                name: "FK_HospitalPaymentWebhookEvents_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_SubscriptionPurchases_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "SubscriptionPurchases");

            migrationBuilder.DropTable(
                name: "CashfreeMerchantCredentials");

            migrationBuilder.DropIndex(
                name: "UX_SubscriptionPurchase_CashfreeAttempt",
                table: "SubscriptionPurchases");

            migrationBuilder.DropIndex(
                name: "UX_SubscriptionPurchase_CashfreeOrder",
                table: "SubscriptionPurchases");

            migrationBuilder.DropIndex(
                name: "IX_HospitalPaymentWebhookEvents_CashfreeCredentialId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropIndex(
                name: "IX_HospitalWebhook_RecoveryQueue",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropIndex(
                name: "UX_HospitalWebhook_CashfreeDedup",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropIndex(
                name: "UX_HospitalRefund_CashfreeGatewayKey",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropIndex(
                name: "UX_HospitalRefund_CashfreeRefund",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropIndex(
                name: "UX_HospitalRefund_CashfreeRequest",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropIndex(
                name: "UX_HospitalPaymentOrder_CashfreeOrder",
                table: "HospitalPaymentOrders");

            migrationBuilder.DropIndex(
                name: "IX_HospitalPaymentLinks_HospitalPaymentTransactionId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropIndex(
                name: "UX_HospitalLink_CashfreeGatewayKey",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropIndex(
                name: "UX_HospitalLink_CashfreeLink",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropIndex(
                name: "UX_HospitalLink_CashfreeOrder",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropIndex(
                name: "UX_HospitalLink_CashfreeRequest",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropIndex(
                name: "IX_HospitalPaymentDisputes_CashfreeCredentialId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropIndex(
                name: "UX_HospitalDispute_CashfreeIdentity",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropIndex(
                name: "UX_HospitalGatewaySettlement_CashfreeIdentity",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropIndex(
                name: "UX_CmsGatewaySettlement_CashfreeIdentity",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropIndex(
                name: "UX_BillingPaymentTransactions_CashfreeReference",
                table: "BillingPaymentTransactions");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "SubscriptionPurchases");

            migrationBuilder.DropColumn(
                name: "CfOrderId",
                table: "SubscriptionPurchases");

            migrationBuilder.DropColumn(
                name: "PaymentIdempotencyKey",
                table: "SubscriptionPurchases");

            migrationBuilder.DropColumn(
                name: "PaymentSessionId",
                table: "SubscriptionPurchases");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ApiVersion",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "BillingId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "CfLinkId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "CfOrderId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "CfRefundId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "DeduplicationKey",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "DuplicateDeliveryCount",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "EventCategory",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "FinancialImpactApplied",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "FinancialImpactAppliedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayChargebackId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayDisputeId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayEventAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayLinkId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayQrId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayRefundId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewaySettlementId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayVerified",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayVerifiedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentDisputeId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentLinkId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentOrderId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentQrId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentRefundId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentTransactionId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "HospitalSettlementRecordId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastDuplicateReceivedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastErrorAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastErrorCode",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastProcessingAttemptAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastReceivedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastReconciliationAttemptAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastRetryAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "NextRetryAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "PayloadHash",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "PayloadSanitized",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ProcessingAttemptCount",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ProcessingLeaseExpiresAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ProcessingStartedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ProcessingToken",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ReconciledAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ReconciliationNotes",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "RequiresManualReview",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "RetryCount",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "RetryDisabled",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ReviewNotes",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "SignatureVerified",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "SignatureVerifiedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "WebhookTimestamp",
                table: "HospitalPaymentWebhookEvents");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "CfRefundId",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "FailureCode",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "GatewayIdempotencyKey",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "GatewayOrderId",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentId",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "GatewayRequestedAtUtc",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "LastRefundReconciliationAttemptAtUtc",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "Mode",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "RefundReconciliationAttemptCount",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "RefundReconciliationNotes",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "RefundRequiresManualReview",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "RequestedByUserId",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "HospitalPaymentRefunds");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentOrders");

            migrationBuilder.DropColumn(
                name: "CfOrderId",
                table: "HospitalPaymentOrders");

            migrationBuilder.DropColumn(
                name: "PaymentSessionId",
                table: "HospitalPaymentOrders");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "CfLinkId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "FailureCode",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayCancelledAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayCreatedAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayExpiresAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayIdempotencyKey",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayLinkId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayOrderId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentLinkUrl",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayRequestedAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentOrderId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentTransactionId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "LastReconciliationAttemptAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "Mode",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "PaidAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "ReconciledAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "ReconciliationAttemptCount",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "ReconciliationNotes",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "RequiresManualReview",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "RevocationReason",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "RevokedByUserId",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "HospitalPaymentLinks");

            migrationBuilder.DropColumn(
                name: "AcceptanceReason",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "AcceptedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "AcceptedByUserId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "BillingId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ChargebackAmount",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ContestReason",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ContestedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ContestedByUserId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "DisputeFeeAmount",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "DisputeStage",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "DisputeTaxAmount",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "DisputeType",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceNotes",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmittedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmittedByUserId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FailureCode",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialImpactAmount",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialImpactApplied",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialImpactAppliedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialReversalApplied",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialReversalAppliedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayChargebackId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayClosedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayCreatedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayOrderId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayReversalSettlementId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewaySettlementId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayUpdatedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentOrderId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionCompletedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionIdempotencyKey",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionRequestedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionRequestedByUserId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionStatus",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayActionIdempotencyKey",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayEventAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastReconciliationAttemptAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastRequestedAction",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastWebhookEventId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastWebhookEventType",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastWebhookReceivedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "Mode",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "NextReconciliationAttemptAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ReasonCode",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ReasonDescription",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ReconciledAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ReconciliationAttemptCount",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ReconciliationNotes",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "RequiresManualReview",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "Resolution",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ResolutionNotes",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ResolvedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ReversedAmount",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "SettlementReconciledAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "SettlementReconciliationNotes",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "SettlementReconciliationStatus",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "ActivatedAt",
                table: "HospitalMerchantSettings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "HospitalMerchantSettings");

            migrationBuilder.DropColumn(
                name: "CredentialVerificationMessage",
                table: "HospitalMerchantSettings");

            migrationBuilder.DropColumn(
                name: "DeactivatedAt",
                table: "HospitalMerchantSettings");

            migrationBuilder.DropColumn(
                name: "IsCredentialVerified",
                table: "HospitalMerchantSettings");

            migrationBuilder.DropColumn(
                name: "LastCredentialVerifiedAt",
                table: "HospitalMerchantSettings");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "CfSettlementId",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "DeduplicationKey",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ExpectedSettlementAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayApiVersion",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayCreatedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceComplete",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceHash",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceNotes",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidencePageCount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayFailedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayProcessedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayReportId",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayReversedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewaySettlementReference",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayUpdatedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayVerified",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayVerifiedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GrossAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastErrorAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastErrorCode",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastErrorMessage",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastGatewayCheckAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastSuccessfulSyncAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastSyncAttemptAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedAdjustmentAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedAdjustmentCount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedChargebackAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedChargebackCount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedReversalAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedReversalCount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerified",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "NetAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "NextReconciliationAttemptAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "NextSyncAttemptAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "PayoutVerified",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "PayoutVerifiedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ProviderMerchantAccountId",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "RetryDisabled",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReviewNotes",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "SyncAttemptCount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalAdjustmentAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalChargebackAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalCreditAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalDebitAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalRefundAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalReversalAmount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "UnsupportedTransactionCount",
                table: "HospitalGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ActivatedAt",
                table: "CmsOwnerMerchantSettings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "CmsOwnerMerchantSettings");

            migrationBuilder.DropColumn(
                name: "CredentialVerificationMessage",
                table: "CmsOwnerMerchantSettings");

            migrationBuilder.DropColumn(
                name: "DeactivatedAt",
                table: "CmsOwnerMerchantSettings");

            migrationBuilder.DropColumn(
                name: "IsCredentialVerified",
                table: "CmsOwnerMerchantSettings");

            migrationBuilder.DropColumn(
                name: "LastCredentialVerifiedAt",
                table: "CmsOwnerMerchantSettings");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "CfSettlementId",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "DeduplicationKey",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ExpectedNetAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ExpectedSettlementAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayApiVersion",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayCreatedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceComplete",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceFetchedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceHash",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceNotes",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayEvidencePageCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayFailedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayProcessedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayReportId",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayReversedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewaySettlementReference",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayTransactionCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayUpdatedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayVerified",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GatewayVerifiedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "GrossAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastErrorAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastErrorCode",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastErrorMessage",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastGatewayCheckAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastReconciliationAttemptAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastSuccessfulSyncAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "LastSyncAttemptAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedAdjustmentAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedAdjustmentCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedChargebackAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedChargebackCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedPaymentAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedPaymentCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedRefundAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedRefundCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedReversalAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedReversalCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerified",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "NetAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "NextReconciliationAttemptAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "NextSyncAttemptAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "PayoutVerified",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "PayoutVerifiedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ProviderMerchantAccountId",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReconciledAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReconciliationAttemptCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReconciliationNotes",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReconciliationStatus",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "RequiresManualReview",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "RetryDisabled",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReviewNotes",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "SettlementDifference",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "SyncAttemptCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalAdjustmentAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalChargebackAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalCreditAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalDebitAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalRefundAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TotalReversalAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "UnmatchedGatewayTransactionCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "UnmatchedLocalTransactionCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "UnmatchedTransactionCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "UnsupportedTransactionCount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "CmsGatewaySettlements");
        }
    }
}
