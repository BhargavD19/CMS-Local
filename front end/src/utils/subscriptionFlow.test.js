import { mergeCurrentSubscriptionPayment, normalizeClinicSubscription } from "./subscriptionFlow";

describe("normalizeClinicSubscription", () => {
  test("preserves root clinic and purchase details alongside nested current plan details", () => {
    const apiResponse = {
      active: true,
      hasSubscriptionHistory: true,
      allowedActions: { purchase: false, renew: true, upgrade: false },
      clinicName: "NRI Clinic",
      clinicId: 7,
      hospitalId: 7,
      adminName: "Preethi",
      email: "preethi@example.com",
      mobileNumber: "9876543210",
      address: "Hyderabad",
      paymentMethod: "Cashfree",
      recordSource: "Upgrade",
      currentSubscription: {
        subscriptionId: 4,
        planId: 23,
        planName: "Premium - With Lab - With Pharmacy - 6 Months",
        status: "Active",
        startDate: "2026-12-01T10:47:32Z",
        endDate: "2027-06-01T10:47:32Z",
        amount: 16001.25,
        durationMonths: 6,
        includesLab: true,
        includesPharmacy: true,
        maxBranches: 1,
        dailyAppointmentLimit: 1000,
      },
    };

    const result = normalizeClinicSubscription(apiResponse);

    expect(result).toMatchObject({
      clinicName: "NRI Clinic",
      clinicId: 7,
      hospitalId: 7,
      adminName: "Preethi",
      adminEmail: "preethi@example.com",
      email: "preethi@example.com",
      phone: "9876543210",
      address: "Hyderabad",
      paymentMethod: "Cashfree",
      source: "Upgrade",
      recordSource: "Upgrade",
      planId: 23,
      planName: "Premium - With Lab - With Pharmacy - 6 Months",
      status: "Active",
      amount: 16001.25,
      durationMonths: 6,
      currentSubscription: apiResponse.currentSubscription,
      allowedActions: apiResponse.allowedActions,
      hasSubscriptionHistory: true,
      raw: apiResponse,
    });
  });

  test("keeps missing display values empty for the existing dash fallback", () => {
    const result = normalizeClinicSubscription({ currentSubscription: { planId: 23, status: "Active" } });

    expect(result).toMatchObject({
      clinicName: "",
      adminName: "",
      adminEmail: "",
      phone: "",
      address: "",
      paymentMethod: "",
      source: "",
    });
  });

  test("reads payment details from nested payment and purchase objects", () => {
    const result = normalizeClinicSubscription({
      currentSubscription: {
        planId: 23,
        status: "Active",
        purchase: {
          paymentStatus: "Paid",
          paymentReference: "cf-order-123",
          paidAmount: 16001.25,
          payment: { paidAt: "2026-12-01T10:47:32Z" },
        },
      },
    });

    expect(result).toMatchObject({
      paidAmount: 16001.25,
      paymentStatus: "Paid",
      paymentReference: "cf-order-123",
      lastPaymentDate: "2026-12-01T10:47:32Z",
    });
  });

  test("uses payment data only from a history purchase linked to the current subscription", () => {
    const subscription = normalizeClinicSubscription({
      currentSubscription: { subscriptionId: 4, planId: 23, status: "Active" },
    });
    const history = [
      { subscriptionId: 3, paidAmount: 1200, paymentStatus: "Paid" },
      { subscriptionId: 4, paidAmount: 16001.25, paymentStatus: "Paid", transactionId: "cf-tx-4", paidAt: "2026-12-01T10:47:32Z" },
    ];

    const result = mergeCurrentSubscriptionPayment(subscription, history);

    expect(result).toMatchObject({
      paidAmount: 16001.25,
      paymentStatus: "Paid",
      paymentReference: "cf-tx-4",
      lastPaymentDate: "2026-12-01T10:47:32Z",
    });
  });
});
