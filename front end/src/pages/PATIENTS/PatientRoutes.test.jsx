import React from "react";
import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { PATIENT_PORTAL_OP_BILLS_KEY } from "../../utils/billingRevenue";
import { findPatientBookingConflict, PatientBillsPage } from "./PatientRoutes";

describe("findPatientBookingConflict", () => {
  it("blocks a new booking when the patient already has an active appointment", () => {
    const visits = [
      {
        id: "apt-1",
        status: "Scheduled",
        date: "2026-08-01",
        startTime: "10:00",
      },
    ];

    expect(findPatientBookingConflict(visits, "2026-08-02", "11:00")).toEqual(visits[0]);
  });
});

describe("PatientBillsPage", () => {
  beforeEach(() => {
    localStorage.clear();
    global.fetch = jest.fn(() =>
      Promise.resolve({
        ok: true,
        json: () => Promise.resolve([]),
      })
    );
  });

  it("renders a download invoice action for the latest bill", async () => {
    render(
      <MemoryRouter>
        <PatientBillsPage
          bills={[
            {
              id: "bill-1",
              patientId: "p-1",
              invoiceNumber: "INV-1001",
              patientName: "Ada Lovelace",
              totalAmount: 1200,
              status: "Pending",
            },
          ]}
          patient={{ id: "p-1", patientName: "Ada Lovelace" }}
          visits={[]}
        />
      </MemoryRouter>
    );

    expect(await screen.findByRole("button", { name: /^download$/i })).toBeInTheDocument();
  });

  it("shows diagnostic bills saved from the reception billing flow", async () => {
    localStorage.setItem(
      PATIENT_PORTAL_OP_BILLS_KEY,
      JSON.stringify([
        {
          id: "diag-1",
          invoiceNo: "DT-1101",
          invoiceType: "diagnostic",
          billingType: "Lab",
          serviceType: "Diagnostic Billing",
          patientId: "p-1",
          patientName: "Ada Lovelace",
          totalAmount: 1500,
          status: "Paid",
          createdAt: "2026-08-01T10:00:00.000Z",
        },
      ])
    );

    render(
      <MemoryRouter>
        <PatientBillsPage
          bills={[]}
          patient={{ id: "p-1", patientName: "Ada Lovelace" }}
          visits={[]}
        />
      </MemoryRouter>
    );

    expect(await screen.findByText("DT-1101")).toBeInTheDocument();
  });

  it("shows OP bills only for the authenticated patient", async () => {
    localStorage.setItem("patientId", "p-1");

    render(
      <MemoryRouter>
        <PatientBillsPage
          bills={[
            { id: "op-mine", patientId: "p-1", invoiceNumber: "OP-MINE", totalAmount: 500 },
            { id: "op-other", patientId: "p-2", invoiceNumber: "OP-OTHER", totalAmount: 700 },
          ]}
          patient={{ id: "p-1", patientName: "Ada Lovelace" }}
          visits={[]}
        />
      </MemoryRouter>
    );

    expect(await screen.findByText("OP-MINE")).toBeInTheDocument();
    expect(screen.queryByText("OP-OTHER")).not.toBeInTheDocument();
  });

  it('sends only documented payment fields and keeps an unconfirmed invoice pending', async () => {
    global.fetch.mockImplementation(async (url, options = {}) => {
      if (options.method === 'POST') return { ok: true, json: async () => ({ success: true }) };
      if (String(url).endsWith('/patient-portal/bills/123')) return {
        ok: true, json: async () => ({ id: 123, patientId: 'p-1', paymentStatus: 'Pending', totalAmount: 500 }),
      };
      return { ok: true, json: async () => [] };
    });
    render(<MemoryRouter><PatientBillsPage
      bills={[{ id: 123, patientId: 'p-1', invoiceNumber: 'OP-123', totalAmount: 500, status: 'Pending' }]}
      patient={{ id: 'p-1', patientName: 'Ada Lovelace' }} visits={[]}
    /></MemoryRouter>);
    fireEvent.click(await screen.findByRole('button', { name: /^pay$/i }));
    await waitFor(() => expect(global.fetch.mock.calls.some(([url, options]) =>
      String(url).endsWith('/patient-portal/bills/123') && options?.cache === 'no-store'
    )).toBe(true));
    const [, options] = global.fetch.mock.calls.find(([, options]) => options?.method === 'POST');
    expect(JSON.parse(options.body)).toEqual({ amount: 500, paymentMode: 'UPI' });
    await waitFor(() => expect(screen.getByRole('button', { name: /^pay$/i })).toBeEnabled());
    expect(screen.getByText(/pending.*₹500/i)).toBeInTheDocument();
  });
});
