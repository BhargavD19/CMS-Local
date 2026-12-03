using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddCashfreeCmsSettlementVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BankCreditAmount",
                table: "CmsGatewaySettlements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankCreditReference",
                table: "CmsGatewaySettlements",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BankCreditVerified",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "BankCreditVerifiedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchedTransactionEvidenceHash",
                table: "CmsGatewaySettlements",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "CmsGatewaySettlements",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<bool>(
                name: "TransactionMatchingVerified",
                table: "CmsGatewaySettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransactionMatchingVerifiedAtUtc",
                table: "CmsGatewaySettlements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CmsGatewaySettlement_VerificationQueue",
                table: "CmsGatewaySettlements",
                columns: new[] { "Provider", "Mode", "TransactionMatchingVerified", "NextReconciliationAttemptAtUtc" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsGatewaySettlement_BankCredit",
                table: "CmsGatewaySettlements",
                sql: "([BankCreditAmount] IS NULL OR [BankCreditAmount] > 0) AND ([BankCreditVerified] = 0 OR ([Provider] IS NOT NULL AND [Provider] = 'Cashfree' AND [Mode] = 'Live' AND [Currency] IS NOT NULL AND [Currency] = 'INR' AND [CashfreeCredentialId] IS NOT NULL AND [CashfreeCredentialId] > 0 AND [GatewayVerified] = 1 AND [GatewayVerifiedAtUtc] IS NOT NULL AND [MerchantIdentityVerified] = 1 AND [MerchantIdentityVerifiedAtUtc] IS NOT NULL AND [PayoutVerified] = 1 AND [PayoutVerifiedAtUtc] IS NOT NULL AND [Status] = 'processed' AND [Amount] > 0 AND [Utr] IS NOT NULL AND LEN([Utr]) > 0 AND [BankCreditVerifiedAtUtc] IS NOT NULL AND [BankCreditAmount] IS NOT NULL AND [BankCreditAmount] = [Amount] AND [BankCreditReference] IS NOT NULL AND LEN([BankCreditReference]) > 0))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CmsGatewaySettlement_TransactionMatching",
                table: "CmsGatewaySettlements",
                sql: "[TransactionMatchingVerified] = 0 OR ([Provider] IS NOT NULL AND [Provider] = 'Cashfree' AND [Mode] IN ('Test', 'Live') AND [Currency] IS NOT NULL AND [Currency] = 'INR' AND [CashfreeCredentialId] IS NOT NULL AND [CashfreeCredentialId] > 0 AND [Status] = 'processed' AND [Amount] > 0 AND [Utr] IS NOT NULL AND LEN([Utr]) > 0 AND [GatewayVerified] = 1 AND [GatewayVerifiedAtUtc] IS NOT NULL AND [MerchantIdentityVerified] = 1 AND [MerchantIdentityVerifiedAtUtc] IS NOT NULL AND [PayoutVerified] = 1 AND [PayoutVerifiedAtUtc] IS NOT NULL AND [GatewayEvidenceComplete] = 1 AND [GatewayEvidenceFetchedAtUtc] IS NOT NULL AND [GatewayEvidencePageCount] > 0 AND [GatewayTransactionCount] > 0 AND [GatewayEvidenceHash] IS NOT NULL AND LEN([GatewayEvidenceHash]) = 64 AND [MatchedTransactionEvidenceHash] IS NOT NULL AND LEN([MatchedTransactionEvidenceHash]) = 64 AND [MatchedTransactionEvidenceHash] COLLATE Latin1_General_100_BIN2 = [GatewayEvidenceHash] COLLATE Latin1_General_100_BIN2 AND [TransactionMatchingVerifiedAtUtc] IS NOT NULL AND [ReconciledAtUtc] IS NOT NULL AND [ReconciliationStatus] = 'Matched' AND [ExpectedNetAmount] = [Amount] AND [SettlementDifference] = 0 AND [UnmatchedTransactionCount] = 0 AND [UnmatchedGatewayTransactionCount] = 0 AND [UnmatchedLocalTransactionCount] = 0 AND [UnsupportedTransactionCount] = 0 AND [RequiresManualReview] = 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CmsGatewaySettlement_VerificationQueue",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsGatewaySettlement_BankCredit",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CmsGatewaySettlement_TransactionMatching",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "BankCreditAmount",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "BankCreditReference",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "BankCreditVerified",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "BankCreditVerifiedAtUtc",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "MatchedTransactionEvidenceHash",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TransactionMatchingVerified",
                table: "CmsGatewaySettlements");

            migrationBuilder.DropColumn(
                name: "TransactionMatchingVerifiedAtUtc",
                table: "CmsGatewaySettlements");
        }
    }
}
