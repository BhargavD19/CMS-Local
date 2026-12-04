using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddCashfreeHospitalChargebackAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_HospitalPaymentTransactions_Id_HospitalId",
                table: "HospitalPaymentTransactions",
                columns: new[] { "Id", "HospitalId" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_HospitalGatewaySettlements_Id_HospitalId",
                table: "HospitalGatewaySettlements",
                columns: new[] { "Id", "HospitalId" });

            migrationBuilder.CreateTable(
                name: "HospitalChargebackAdjustments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalGatewaySettlementId = table.Column<long>(type: "bigint", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    BillingId = table.Column<int>(type: "int", nullable: true),
                    CashfreeCredentialId = table.Column<int>(type: "int", nullable: false),
                    HospitalPaymentDisputeId = table.Column<long>(type: "bigint", nullable: true),
                    HospitalPaymentTransactionId = table.Column<long>(type: "bigint", nullable: true),
                    Provider = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    GatewaySettlementId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    GatewayEventId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    GatewayEventType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GatewayDisputeId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GatewayPaymentId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GatewayOrderId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    OriginalAdjustmentId = table.Column<long>(type: "bigint", nullable: true),
                    AdjustmentType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DebitAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreditAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PostedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    EvidenceHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    GatewayApiVersion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    GatewayEventAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EvidenceFetchedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GatewayEvidenceVerified = table.Column<bool>(type: "bit", nullable: false),
                    OriginalPaymentVerified = table.Column<bool>(type: "bit", nullable: false),
                    VerifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinancialImpactApplied = table.Column<bool>(type: "bit", nullable: false),
                    PostedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PostingIdempotencyKey = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RequiresManualReview = table.Column<bool>(type: "bit", nullable: false),
                    FailureCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReviewNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalChargebackAdjustments", x => x.Id);
                    table.UniqueConstraint("AK_HospitalChargebackAdjustments_Id_HospitalId", x => new { x.Id, x.HospitalId });
                    table.CheckConstraint("CK_HospitalChargeback_Amounts", "[GrossAmount] >= 0 AND [DebitAmount] >= 0 AND [CreditAmount] >= 0 AND [FeeAmount] >= 0 AND [TaxAmount] >= 0 AND ([DebitAmount] = 0 OR [CreditAmount] = 0)");
                    table.CheckConstraint("CK_HospitalChargeback_Identity", "[HospitalId] > 0 AND [CashfreeCredentialId] > 0 AND ([BranchId] IS NULL OR [BranchId] > 0) AND LEN([GatewaySettlementId]) > 0 AND LEN([GatewayEventId]) > 0 AND LEN([GatewayEventType]) > 0 AND LEN([EvidenceHash]) = 64");
                    table.CheckConstraint("CK_HospitalChargeback_Posting", "([Status] = 'Posted' AND [FinancialImpactApplied] = 1 AND [PostedAtUtc] IS NOT NULL AND [PostedAmount] IS NOT NULL AND [PostedAmount] <> 0 AND [PostingIdempotencyKey] IS NOT NULL AND [RequiresManualReview] = 0) OR ([Status] <> 'Posted' AND [FinancialImpactApplied] = 0 AND [PostedAtUtc] IS NULL AND [PostedAmount] IS NULL)");
                    table.CheckConstraint("CK_HospitalChargeback_PostingKey", "[PostingIdempotencyKey] IS NULL OR [PostingIdempotencyKey] <> '00000000-0000-0000-0000-000000000000'");
                    table.CheckConstraint("CK_HospitalChargeback_Provider", "[Provider] = 'Cashfree' AND [Mode] IN ('Test', 'Live') AND [Currency] = 'INR'");
                    table.CheckConstraint("CK_HospitalChargeback_Reversal", "([OriginalAdjustmentId] IS NULL OR [OriginalAdjustmentId] <> [Id]) AND ([Status] <> 'Posted' OR [AdjustmentType] NOT IN ('Reversal', 'FeeReversal', 'TaxReversal') OR [OriginalAdjustmentId] IS NOT NULL)");
                    table.CheckConstraint("CK_HospitalChargeback_Status", "[Status] IN ('Candidate', 'ReviewRequired', 'Verified', 'Posted')");
                    table.CheckConstraint("CK_HospitalChargeback_Type", "[AdjustmentType] IS NULL OR [AdjustmentType] IN ('Debit', 'Reversal', 'Fee', 'Tax', 'FeeReversal', 'TaxReversal')");
                    table.CheckConstraint("CK_HospitalChargeback_Verification", "[Status] NOT IN ('Verified', 'Posted') OR ([GatewayEvidenceVerified] = 1 AND [OriginalPaymentVerified] = 1 AND [VerifiedAtUtc] IS NOT NULL AND [AdjustmentType] IS NOT NULL AND [HospitalPaymentDisputeId] IS NOT NULL AND [HospitalPaymentTransactionId] IS NOT NULL AND [BillingId] IS NOT NULL AND [GatewayDisputeId] IS NOT NULL AND [GatewayPaymentId] IS NOT NULL AND [GatewayOrderId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_HospitalChargebackAdjustments_CashfreeMerchantCredentials_CashfreeCredentialId",
                        column: x => x.CashfreeCredentialId,
                        principalTable: "CashfreeMerchantCredentials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalChargebackAdjustments_HospitalChargebackAdjustments_OriginalAdjustmentId_HospitalId",
                        columns: x => new { x.OriginalAdjustmentId, x.HospitalId },
                        principalTable: "HospitalChargebackAdjustments",
                        principalColumns: new[] { "Id", "HospitalId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalChargebackAdjustments_HospitalGatewaySettlements_HospitalGatewaySettlementId_HospitalId",
                        columns: x => new { x.HospitalGatewaySettlementId, x.HospitalId },
                        principalTable: "HospitalGatewaySettlements",
                        principalColumns: new[] { "Id", "HospitalId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalChargebackAdjustments_HospitalPaymentDisputes_HospitalPaymentDisputeId_HospitalId",
                        columns: x => new { x.HospitalPaymentDisputeId, x.HospitalId },
                        principalTable: "HospitalPaymentDisputes",
                        principalColumns: new[] { "Id", "HospitalId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalChargebackAdjustments_HospitalPaymentTransactions_HospitalPaymentTransactionId_HospitalId",
                        columns: x => new { x.HospitalPaymentTransactionId, x.HospitalId },
                        principalTable: "HospitalPaymentTransactions",
                        principalColumns: new[] { "Id", "HospitalId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalChargeback_Dispute",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "HospitalId", "HospitalPaymentDisputeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalChargeback_Reporting",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "HospitalId", "BranchId", "Mode", "Status", "PostedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalChargebackAdjustments_HospitalGatewaySettlementId_HospitalId",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "HospitalGatewaySettlementId", "HospitalId" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalChargebackAdjustments_HospitalPaymentDisputeId_HospitalId",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "HospitalPaymentDisputeId", "HospitalId" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalChargebackAdjustments_HospitalPaymentTransactionId_HospitalId",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "HospitalPaymentTransactionId", "HospitalId" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalChargebackAdjustments_OriginalAdjustmentId_HospitalId",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "OriginalAdjustmentId", "HospitalId" });

            migrationBuilder.CreateIndex(
                name: "UX_HospitalChargeback_Event",
                table: "HospitalChargebackAdjustments",
                columns: new[] { "CashfreeCredentialId", "Mode", "GatewayEventType", "GatewayEventId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_HospitalChargeback_PostingKey",
                table: "HospitalChargebackAdjustments",
                column: "PostingIdempotencyKey",
                unique: true,
                filter: "[PostingIdempotencyKey] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HospitalChargebackAdjustments");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HospitalPaymentTransactions_Id_HospitalId",
                table: "HospitalPaymentTransactions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HospitalGatewaySettlements_Id_HospitalId",
                table: "HospitalGatewaySettlements");
        }
    }
}
