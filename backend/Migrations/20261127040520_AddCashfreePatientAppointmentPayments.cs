using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddCashfreePatientAppointmentPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllocationCompleted",
                table: "PatientAppointmentPayments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "AllocationCompletedAtUtc",
                table: "PatientAppointmentPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BillingId",
                table: "PatientAppointmentPayments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "PatientAppointmentPayments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashfreeCredentialId",
                table: "PatientAppointmentPayments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CfOrderId",
                table: "PatientAppointmentPayments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GatewayIdempotencyKey",
                table: "PatientAppointmentPayments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayOrderId",
                table: "PatientAppointmentPayments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayPaymentId",
                table: "PatientAppointmentPayments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayPaymentVerified",
                table: "PatientAppointmentPayments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayPaymentVerifiedAtUtc",
                table: "PatientAppointmentPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayStatus",
                table: "PatientAppointmentPayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HospitalLocalOrderId",
                table: "PatientAppointmentPayments",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "HospitalPaymentTransactionId",
                table: "PatientAppointmentPayments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorCode",
                table: "PatientAppointmentPayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorMessage",
                table: "PatientAppointmentPayments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastVerificationAttemptAtUtc",
                table: "PatientAppointmentPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MerchantIdentityVerified",
                table: "PatientAppointmentPayments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "PatientAppointmentPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextVerificationAttemptAtUtc",
                table: "PatientAppointmentPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "PatientAppointmentPayments",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderMerchantAccountId",
                table: "PatientAppointmentPayments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestFingerprint",
                table: "PatientAppointmentPayments",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresManualReview",
                table: "PatientAppointmentPayments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RetryDisabled",
                table: "PatientAppointmentPayments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNotes",
                table: "PatientAppointmentPayments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "PatientAppointmentPayments",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "PatientAppointmentPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerificationAttemptCount",
                table: "PatientAppointmentPayments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "VerifiedPaymentAmount",
                table: "PatientAppointmentPayments",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayment_Recovery",
                table: "PatientAppointmentPayments",
                columns: new[] { "Provider", "Mode", "Status", "NextVerificationAttemptAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayments_BillingId",
                table: "PatientAppointmentPayments",
                column: "BillingId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayments_BranchId",
                table: "PatientAppointmentPayments",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayments_GatewayIdempotencyKey",
                table: "PatientAppointmentPayments",
                column: "GatewayIdempotencyKey",
                unique: true,
                filter: "[GatewayIdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayments_HospitalLocalOrderId",
                table: "PatientAppointmentPayments",
                column: "HospitalLocalOrderId",
                unique: true,
                filter: "[HospitalLocalOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayments_HospitalPaymentTransactionId",
                table: "PatientAppointmentPayments",
                column: "HospitalPaymentTransactionId",
                unique: true,
                filter: "[HospitalPaymentTransactionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentPayments_HospitalPaymentTransactionId_HospitalId",
                table: "PatientAppointmentPayments",
                columns: new[] { "HospitalPaymentTransactionId", "HospitalId" });

            migrationBuilder.CreateIndex(
                name: "UX_PatientAppointmentPayment_Attempt",
                table: "PatientAppointmentPayments",
                columns: new[] { "HospitalId", "PatientId", "AppointmentId", "Mode", "IdempotencyKey" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_PatientAppointmentPayment_CfOrder",
                table: "PatientAppointmentPayments",
                columns: new[] { "CashfreeCredentialId", "Mode", "CfOrderId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL AND [CfOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_PatientAppointmentPayment_GatewayOrder",
                table: "PatientAppointmentPayments",
                columns: new[] { "CashfreeCredentialId", "Mode", "GatewayOrderId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL AND [GatewayOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_PatientAppointmentPayment_GatewayPayment",
                table: "PatientAppointmentPayments",
                columns: new[] { "CashfreeCredentialId", "Mode", "GatewayPaymentId" },
                unique: true,
                filter: "[Provider] = 'Cashfree' AND [CashfreeCredentialId] IS NOT NULL AND [GatewayPaymentId] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientAppointmentPayment_Allocation",
                table: "PatientAppointmentPayments",
                sql: "[AllocationCompleted] = 0 OR ([Mode] = 'Live' AND [GatewayPaymentVerified] = 1 AND [AllocationCompletedAtUtc] IS NOT NULL AND [HospitalPaymentTransactionId] IS NOT NULL AND [HospitalPaymentTransactionId] > 0 AND [HospitalLocalOrderId] IS NOT NULL AND LEN([HospitalLocalOrderId]) > 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientAppointmentPayment_CashfreeContext",
                table: "PatientAppointmentPayments",
                sql: "[Provider] IS NULL OR [Provider] <> 'Cashfree' OR ([CashfreeCredentialId] IS NOT NULL AND [CashfreeCredentialId] > 0 AND [HospitalId] > 0 AND [PatientId] > 0 AND [AppointmentId] > 0 AND [BranchId] IS NOT NULL AND [BranchId] > 0 AND [BillingId] IS NOT NULL AND [BillingId] > 0 AND [Mode] IN ('Test', 'Live') AND [Currency] = 'INR' AND [Amount] > 0 AND [ProviderMerchantAccountId] IS NOT NULL AND LEN([ProviderMerchantAccountId]) > 0 AND [RazorpayCredentialId] IS NULL AND [RazorpayOrderId] IS NULL AND [RazorpayPaymentId] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientAppointmentPayment_Verification",
                table: "PatientAppointmentPayments",
                sql: "([MerchantIdentityVerified] = 0 OR [MerchantIdentityVerifiedAtUtc] IS NOT NULL) AND ([GatewayPaymentVerified] = 0 OR ([Provider] IS NOT NULL AND [Provider] = 'Cashfree' AND [MerchantIdentityVerified] = 1 AND [GatewayPaymentVerifiedAtUtc] IS NOT NULL AND [CapturedAt] IS NOT NULL AND [VerifiedPaymentAmount] IS NOT NULL AND [VerifiedPaymentAmount] = [Amount] AND [GatewayOrderId] IS NOT NULL AND LEN([GatewayOrderId]) > 0 AND [GatewayPaymentId] IS NOT NULL AND LEN([GatewayPaymentId]) > 0))");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientAppointmentPayments_Billings_BillingId",
                table: "PatientAppointmentPayments",
                column: "BillingId",
                principalTable: "Billings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientAppointmentPayments_Branches_BranchId",
                table: "PatientAppointmentPayments",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientAppointmentPayments_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "PatientAppointmentPayments",
                column: "CashfreeCredentialId",
                principalTable: "CashfreeMerchantCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientAppointmentPayments_HospitalPaymentTransactions_HospitalPaymentTransactionId_HospitalId",
                table: "PatientAppointmentPayments",
                columns: new[] { "HospitalPaymentTransactionId", "HospitalId" },
                principalTable: "HospitalPaymentTransactions",
                principalColumns: new[] { "Id", "HospitalId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientAppointmentPayments_Billings_BillingId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientAppointmentPayments_Branches_BranchId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientAppointmentPayments_CashfreeMerchantCredentials_CashfreeCredentialId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientAppointmentPayments_HospitalPaymentTransactions_HospitalPaymentTransactionId_HospitalId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayment_Recovery",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayments_BillingId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayments_BranchId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayments_GatewayIdempotencyKey",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayments_HospitalLocalOrderId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayments_HospitalPaymentTransactionId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAppointmentPayments_HospitalPaymentTransactionId_HospitalId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "UX_PatientAppointmentPayment_Attempt",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "UX_PatientAppointmentPayment_CfOrder",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "UX_PatientAppointmentPayment_GatewayOrder",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropIndex(
                name: "UX_PatientAppointmentPayment_GatewayPayment",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientAppointmentPayment_Allocation",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientAppointmentPayment_CashfreeContext",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientAppointmentPayment_Verification",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "AllocationCompleted",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "AllocationCompletedAtUtc",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "BillingId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "CashfreeCredentialId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "CfOrderId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "GatewayIdempotencyKey",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "GatewayOrderId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentVerified",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentVerifiedAtUtc",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "GatewayStatus",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "HospitalLocalOrderId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "HospitalPaymentTransactionId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "LastErrorCode",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "LastErrorMessage",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "LastVerificationAttemptAtUtc",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerified",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "MerchantIdentityVerifiedAtUtc",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "NextVerificationAttemptAtUtc",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "ProviderMerchantAccountId",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "RequestFingerprint",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "RequiresManualReview",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "RetryDisabled",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "ReviewNotes",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "VerificationAttemptCount",
                table: "PatientAppointmentPayments");

            migrationBuilder.DropColumn(
                name: "VerifiedPaymentAmount",
                table: "PatientAppointmentPayments");
        }
    }
}
