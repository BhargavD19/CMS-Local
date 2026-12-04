using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddCashfreeHospitalDisputeActionHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EvidenceSubmissionStatus",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EvidenceSubmissionVerified",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "EvidenceSubmissionVerifiedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayAcceptanceVerified",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayAcceptanceVerifiedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayContestVerified",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayContestVerifiedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GatewayDisputeVerified",
                table: "HospitalPaymentDisputes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GatewayDisputeVerifiedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayEvidenceReference",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayVerificationNotes",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GatewayVerificationStatus",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastActionRequestFingerprint",
                table: "HospitalPaymentDisputes",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionVerifiedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGatewayStatusChangedAtUtc",
                table: "HospitalPaymentDisputes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "HospitalPaymentDisputes",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_HospitalPaymentDisputes_Id_HospitalId",
                table: "HospitalPaymentDisputes",
                columns: new[] { "Id", "HospitalId" });

            migrationBuilder.CreateTable(
                name: "HospitalPaymentDisputeActions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalPaymentDisputeId = table.Column<long>(type: "bigint", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    CashfreeCredentialId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    GatewayDisputeId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: false),
                    RequestedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GatewayIdempotencyKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestFingerprint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    LastAttemptAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GatewayActionPerformed = table.Column<bool>(type: "bit", nullable: false),
                    GatewayActionVerified = table.Column<bool>(type: "bit", nullable: false),
                    GatewayActionReference = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GatewayStatusBefore = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GatewayStatusAfter = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EvidenceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GatewayEvidenceReference = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EvidenceContentSha256 = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    RequiresManualReview = table.Column<bool>(type: "bit", nullable: false),
                    NextReconciliationAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailureCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReconciliationNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalPaymentDisputeActions", x => x.Id);
                    table.CheckConstraint("CK_HospitalDisputeActions_Blocked", "[Status] <> 'Blocked' OR ([GatewayActionPerformed] = 0 AND [GatewayActionVerified] = 0)");
                    table.CheckConstraint("CK_HospitalDisputeActions_Confirmation", "([GatewayActionVerified] = 0 OR ([GatewayActionPerformed] = 1 AND [VerifiedAtUtc] IS NOT NULL)) AND ([Status] <> 'Confirmed' OR ([GatewayActionPerformed] = 1 AND [GatewayActionVerified] = 1 AND [VerifiedAtUtc] IS NOT NULL AND [CompletedAtUtc] IS NOT NULL))");
                    table.CheckConstraint("CK_HospitalDisputeActions_Identity", "[HospitalId] > 0 AND [CashfreeCredentialId] > 0 AND [RequestedByUserId] > 0 AND ([BranchId] IS NULL OR [BranchId] > 0)");
                    table.CheckConstraint("CK_HospitalDisputeActions_ProviderMode", "[Provider] = 'Cashfree' AND [Mode] IN ('Test', 'Live')");
                    table.CheckConstraint("CK_HospitalDisputeActions_Request", "LEN([IdempotencyKey]) > 0 AND LEN([GatewayDisputeId]) > 0 AND LEN([RequestFingerprint]) = 64 AND [AttemptCount] >= 0 AND [GatewayIdempotencyKey] <> '00000000-0000-0000-0000-000000000000'");
                    table.CheckConstraint("CK_HospitalDisputeActions_Status", "[Status] IN ('Requested', 'Processing', 'Submitted', 'Confirmed', 'Failed', 'Blocked', 'Unknown', 'ReviewRequired')");
                    table.CheckConstraint("CK_HospitalDisputeActions_Type", "[ActionType] IN ('Accept', 'Contest', 'SubmitEvidence')");
                    table.ForeignKey(
                        name: "FK_HospitalPaymentDisputeActions_CashfreeMerchantCredentials_CashfreeCredentialId",
                        column: x => x.CashfreeCredentialId,
                        principalTable: "CashfreeMerchantCredentials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HospitalPaymentDisputeActions_HospitalPaymentDisputes_HospitalPaymentDisputeId_HospitalId",
                        columns: x => new { x.HospitalPaymentDisputeId, x.HospitalId },
                        principalTable: "HospitalPaymentDisputes",
                        principalColumns: new[] { "Id", "HospitalId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDisputeActions_History",
                table: "HospitalPaymentDisputeActions",
                columns: new[] { "HospitalId", "HospitalPaymentDisputeId", "RequestedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDisputeActions_Recovery",
                table: "HospitalPaymentDisputeActions",
                columns: new[] { "HospitalId", "Status", "NextReconciliationAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPaymentDisputeActions_CashfreeCredentialId",
                table: "HospitalPaymentDisputeActions",
                column: "CashfreeCredentialId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalPaymentDisputeActions_HospitalPaymentDisputeId_HospitalId",
                table: "HospitalPaymentDisputeActions",
                columns: new[] { "HospitalPaymentDisputeId", "HospitalId" });

            migrationBuilder.CreateIndex(
                name: "UX_HospitalDisputeActions_GatewayKey",
                table: "HospitalPaymentDisputeActions",
                column: "GatewayIdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_HospitalDisputeActions_Pending",
                table: "HospitalPaymentDisputeActions",
                column: "HospitalPaymentDisputeId",
                unique: true,
                filter: "[Status] IN ('Requested', 'Processing', 'Submitted', 'Unknown', 'ReviewRequired')");

            migrationBuilder.CreateIndex(
                name: "UX_HospitalDisputeActions_RequestKey",
                table: "HospitalPaymentDisputeActions",
                columns: new[] { "HospitalPaymentDisputeId", "IdempotencyKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HospitalPaymentDisputeActions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HospitalPaymentDisputes_Id_HospitalId",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmissionStatus",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmissionVerified",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "EvidenceSubmissionVerifiedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayAcceptanceVerified",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayAcceptanceVerifiedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayContestVerified",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayContestVerifiedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayDisputeVerified",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayDisputeVerifiedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayEvidenceReference",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayVerificationNotes",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "GatewayVerificationStatus",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionRequestFingerprint",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastActionVerifiedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "LastGatewayStatusChangedAtUtc",
                table: "HospitalPaymentDisputes");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "HospitalPaymentDisputes");
        }
    }
}
