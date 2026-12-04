using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Migrations
{
    /// <inheritdoc />
    public partial class SupportDynamicCashfreePaymentModes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientAppointmentPayment_Allocation",
                table: "PatientAppointmentPayments");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientAppointmentPayment_Allocation",
                table: "PatientAppointmentPayments",
                sql: "[AllocationCompleted] = 0 OR ([Mode] IN ('Test', 'Live') AND [GatewayPaymentVerified] = 1 AND [AllocationCompletedAtUtc] IS NOT NULL AND [HospitalPaymentTransactionId] IS NOT NULL AND [HospitalPaymentTransactionId] > 0 AND [HospitalLocalOrderId] IS NOT NULL AND LEN([HospitalLocalOrderId]) > 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientAppointmentPayment_Allocation",
                table: "PatientAppointmentPayments");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientAppointmentPayment_Allocation",
                table: "PatientAppointmentPayments",
                sql: "[AllocationCompleted] = 0 OR ([Mode] = 'Live' AND [GatewayPaymentVerified] = 1 AND [AllocationCompletedAtUtc] IS NOT NULL AND [HospitalPaymentTransactionId] IS NOT NULL AND [HospitalPaymentTransactionId] > 0 AND [HospitalLocalOrderId] IS NOT NULL AND LEN([HospitalLocalOrderId]) > 0)");
        }
    }
}
