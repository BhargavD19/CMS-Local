using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddCashfreeCmsSubscriptionDisputeTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActionAttemptCount",
                table: "CmsSubscriptionDisputes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "CmsSubscriptionDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ChargebackAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ChargebackDebitVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChargebackDebitVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ChargebackReversalVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChargebackReversalVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContestedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DisputeFeeAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DisputeTaxAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EvidenceSubmissionStatus",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EvidenceSubmissionVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "EvidenceSubmissionVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EvidenceSubmittedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EvidenceType",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinancialImpactAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FinancialImpactApplied",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinancialImpactAppliedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinancialReversalAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FinancialReversalApplied",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinancialReversalAppliedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayAcceptanceVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayAcceptanceVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayApiVersion",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayClosedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayContestVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayContestVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayCreatedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayDebitEventId",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayDisputeType",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayDisputeVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayDisputeVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceHash",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceReference",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayOrderId",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayReasonCode",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayReversalEventId",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayReversalSettlementId",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewaySettlementId",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayUpdatedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayVerificationNotes",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayVerificationStatus",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionCompletedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionError",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionIdempotencyKey",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionRequestFingerprint",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionRequestedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastActionRequestedByUserId",
                table: "CmsSubscriptionDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionStatus",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastErrorAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorCode",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorMessage",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayCheckAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastGatewayIdempotencyKey",
                table: "CmsSubscriptionDisputes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayStatusChangedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReconciliationAttemptAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastRequestedAction",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MerchantIdentityVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextReconciliationAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalPaymentAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OriginalPaymentVerified",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "OriginalPaymentVerifiedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderMerchantAccountId",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReconciliationAttemptCount",
                table: "CmsSubscriptionDisputes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresManualReview",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RetryDisabled",
                table: "CmsSubscriptionDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ReversedAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ReversedFeeAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ReversedTaxAmount",
                table: "CmsSubscriptionDisputes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNotes",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedByUserId",
                table: "CmsSubscriptionDisputes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "CmsSubscriptionDisputes",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<DateTime>(
                name: "SettlementReconciledAtUtc",
                table: "CmsSubscriptionDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SettlementReconciliationNotes",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SettlementReconciliationStatus",
                table: "CmsSubscriptionDisputes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Pending");

            migrationBuilder.CreateIndex(
                name: "IX_CmsSubscriptionDispute_Review",
                table: "CmsSubscriptionDisputes",
                columns: new[] { "Provider", "Mode", "Status", "NextReconciliationAtUtc" });

            migrationBuilder.CreateIndex(
                name: "UX_CmsSubscriptionDispute_CashfreeIdentity",
                table: "CmsSubscriptionDisputes",
                columns: new[] { "CashfreeCredentialId", "Mode", "GatewayDisputeId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_CmsSubscriptionDispute_LastGatewayKey",
                table: "CmsSubscriptionDisputes",
                column: "LastGatewayIdempotencyKey",
                unique: true,
                filter: "[LastGatewayIdempotencyKey] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsSubscriptionDispute_Amounts",
                table: "CmsSubscriptionDisputes",
                sql: "([OriginalPaymentAmount] IS NULL OR [OriginalPaymentAmount] >= [Amount]) AND ([ChargebackAmount] IS NULL OR ([ChargebackAmount] >= 0 AND [ChargebackAmount] <= [Amount])) AND ([ReversedAmount] IS NULL OR ([ChargebackAmount] IS NOT NULL AND [ReversedAmount] >= 0 AND [ReversedAmount] <= [ChargebackAmount])) AND ([DisputeFeeAmount] IS NULL OR [DisputeFeeAmount] >= 0) AND ([DisputeTaxAmount] IS NULL OR [DisputeTaxAmount] >= 0) AND ([ReversedFeeAmount] IS NULL OR ([DisputeFeeAmount] IS NOT NULL AND [ReversedFeeAmount] >= 0 AND [ReversedFeeAmount] <= [DisputeFeeAmount])) AND ([ReversedTaxAmount] IS NULL OR ([DisputeTaxAmount] IS NOT NULL AND [ReversedTaxAmount] >= 0 AND [ReversedTaxAmount] <= [DisputeTaxAmount]))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsSubscriptionDispute_CashfreeIdentity",
                table: "CmsSubscriptionDisputes",
                sql: "[Provider] IS NULL OR [Provider] <> 'Cashfree' OR ([CashfreeCredentialId] IS NOT NULL AND [CashfreeCredentialId] > 0 AND [SubscriptionPurchaseId] > 0 AND [Mode] IN ('Test', 'Live') AND [Currency] = 'INR' AND [Amount] > 0 AND [GatewayOrderId] IS NOT NULL AND LEN([GatewayOrderId]) > 0 AND LEN([GatewayPaymentId]) > 0 AND LEN([GatewayDisputeId]) > 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsSubscriptionDispute_DebitEvidence",
                table: "CmsSubscriptionDisputes",
                sql: "([ChargebackDebitVerified] = 0 OR ([GatewayDisputeVerified] = 1 AND [ChargebackDebitVerifiedAtUtc] IS NOT NULL AND [ChargebackAmount] IS NOT NULL AND [ChargebackAmount] > 0 AND [GatewaySettlementId] IS NOT NULL AND LEN([GatewaySettlementId]) > 0 AND [GatewayDebitEventId] IS NOT NULL AND LEN([GatewayDebitEventId]) > 0)) AND ([ChargebackReversalVerified] = 0 OR ([ChargebackDebitVerified] = 1 AND [ChargebackReversalVerifiedAtUtc] IS NOT NULL AND [ReversedAmount] IS NOT NULL AND [ReversedAmount] > 0 AND [GatewayReversalSettlementId] IS NOT NULL AND LEN([GatewayReversalSettlementId]) > 0 AND [GatewayReversalEventId] IS NOT NULL AND LEN([GatewayReversalEventId]) > 0 AND [GatewayReversalEventId] <> [GatewayDebitEventId]))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsSubscriptionDispute_FinancialPosting",
                table: "CmsSubscriptionDisputes",
                sql: "([FinancialImpactApplied] = 0 OR ([ChargebackDebitVerified] = 1 AND [FinancialImpactAppliedAtUtc] IS NOT NULL AND [FinancialImpactAmount] IS NOT NULL AND [FinancialImpactAmount] > 0)) AND ([FinancialReversalApplied] = 0 OR ([FinancialImpactApplied] = 1 AND [ChargebackReversalVerified] = 1 AND [FinancialReversalAppliedAtUtc] IS NOT NULL AND [FinancialReversalAmount] IS NOT NULL AND [FinancialReversalAmount] > 0 AND [FinancialReversalAmount] <= [FinancialImpactAmount]))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsSubscriptionDispute_Verification",
                table: "CmsSubscriptionDisputes",
                sql: "([OriginalPaymentVerified] = 0 OR ([OriginalPaymentVerifiedAtUtc] IS NOT NULL AND [OriginalPaymentAmount] IS NOT NULL AND [OriginalPaymentAmount] > 0)) AND ([MerchantIdentityVerified] = 0 OR [MerchantIdentityVerifiedAtUtc] IS NOT NULL) AND ([GatewayDisputeVerified] = 0 OR ([GatewayDisputeVerifiedAtUtc] IS NOT NULL AND [OriginalPaymentVerified] = 1 AND [MerchantIdentityVerified] = 1 AND [Provider] IS NOT NULL AND [Provider] = 'Cashfree'))");

            migrationBuilder.AddForeignKey(
                name: "FK_CmsSubscriptionDisputes_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "CmsSubscriptionDisputes",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CmsSubscriptionDisputes_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropIndex(
                name: "IX_CmsSubscriptionDispute_Review",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropIndex(
                name: "UX_CmsSubscriptionDispute_CashfreeIdentity",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropIndex(
                name: "UX_CmsSubscriptionDispute_LastGatewayKey",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsSubscriptionDispute_Amounts",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsSubscriptionDispute_CashfreeIdentity",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsSubscriptionDispute_DebitEvidence",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsSubscriptionDispute_FinancialPosting",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsSubscriptionDispute_Verification",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "AcceptedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ActionAttemptCount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ChargebackAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ChargebackDebitVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ChargebackDebitVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ChargebackReversalVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ChargebackReversalVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ContestedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "DisputeFeeAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "DisputeTaxAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmissionStatus",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmissionVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmissionVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmittedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceType",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialImpactAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialImpactApplied",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialImpactAppliedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialReversalAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialReversalApplied",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "FinancialReversalAppliedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayAcceptanceVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayAcceptanceVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayApiVersion",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayClosedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayContestVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayContestVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayCreatedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayDebitEventId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayDisputeType",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayDisputeVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayDisputeVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceHash",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceReference",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayOrderId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayReasonCode",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayReversalEventId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayReversalSettlementId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewaySettlementId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayUpdatedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayVerificationNotes",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayVerificationStatus",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionCompletedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionError",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionIdempotencyKey",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionRequestFingerprint",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionRequestedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionRequestedByUserId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionStatus",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastErrorAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastErrorCode",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastErrorMessage",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayCheckAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayIdempotencyKey",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayStatusChangedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastReconciliationAttemptAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "LastRequestedAction",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "NextReconciliationAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "OriginalPaymentAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "OriginalPaymentVerified",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "OriginalPaymentVerifiedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ProviderMerchantAccountId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReconciliationAttemptCount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "RequiresManualReview",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "RetryDisabled",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReversedAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReversedFeeAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReversedTaxAmount",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReviewNotes",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "SettlementReconciledAtUtc",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "SettlementReconciliationNotes",
                table: "CmsSubscriptionDisputes");

            migrationBuilder.DropColumn(
                name: "SettlementReconciliationStatus",
                table: "CmsSubscriptionDisputes");
        }
    }
}
