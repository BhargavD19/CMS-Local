using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddSubscriptionLifecycleIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPurchases_AdminHistory",
                table: "SubscriptionPurchases",
                columns: new[] { "AdminUserId", "HospitalId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPurchases_ClinicLifecycle",
                table: "SubscriptionPurchases",
                columns: new[] { "HospitalId", "ActivatedAt", "PaymentStatus", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CmsPaymentWebhookEvents_ActivationRecovery",
                table: "CmsPaymentWebhookEvents",
                columns: new[] { "SubscriptionPurchaseId", "Mode", "ProcessingStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_CmsPaymentWebhookEvents_RetryQueue",
                table: "CmsPaymentWebhookEvents",
                columns: new[] { "Mode", "EventType", "ProcessingStatus", "ReceivedAt", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicSubscriptions_Lifecycle",
                table: "ClinicSubscriptions",
                columns: new[] { "HospitalId", "SupersededAt", "Status", "StartDate", "EndDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SubscriptionPurchases_AdminHistory",
                table: "SubscriptionPurchases");

            migrationBuilder.DropIndex(
                name: "IX_SubscriptionPurchases_ClinicLifecycle",
                table: "SubscriptionPurchases");

            migrationBuilder.DropIndex(
                name: "IX_CmsPaymentWebhookEvents_ActivationRecovery",
                table: "CmsPaymentWebhookEvents");

            migrationBuilder.DropIndex(
                name: "IX_CmsPaymentWebhookEvents_RetryQueue",
                table: "CmsPaymentWebhookEvents");

            migrationBuilder.DropIndex(
                name: "IX_ClinicSubscriptions_Lifecycle",
                table: "ClinicSubscriptions");
        }
    }
}
