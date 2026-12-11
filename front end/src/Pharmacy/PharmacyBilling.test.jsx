import React from 'react';
import { fireEvent, render, screen, waitFor, within } from '@testing-library/react';
import { ToastProvider } from '../components/ToastProvider';
import PharmacyBilling from './PharmacyBilling';

const jsonResponse = (body, status = 200) => ({
  ok: status >= 200 && status < 300,
  status,
  headers: { get: () => 'application/json' },
  json: async () => body,
  text: async () => (typeof body === 'string' ? body : JSON.stringify(body)),
});

describe('PharmacyBilling dynamic Cashfree checkout integration', () => {
  const originalFetch = global.fetch;
  const originalAbortTimeout = AbortSignal.timeout;

  beforeEach(() => {
    localStorage.clear();
    localStorage.setItem('pharmacistToken', 'test-pharmacist-token');
    localStorage.setItem('token', 'test-pharmacist-token');
    localStorage.setItem('hospitalId', '1');
    localStorage.setItem('branchId', '1');
    localStorage.setItem('pharmacistRole', 'Pharmacist');
    if (!AbortSignal.timeout) {
      AbortSignal.timeout = () => new AbortController().signal;
    }
    if (!globalThis.crypto) globalThis.crypto = {};
    if (!globalThis.crypto.randomUUID) {
      globalThis.crypto.randomUUID = () => '22222222-2222-4222-8222-222222222222';
    }
    jest.spyOn(window.navigator, 'userAgent', 'get').mockReturnValue(
      'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0.0.0 Safari/537.36'
    );
    jest.spyOn(window.navigator, 'platform', 'get').mockReturnValue('Win32');
  });

  afterEach(() => {
    global.fetch = originalFetch;
    AbortSignal.timeout = originalAbortTimeout;
    jest.restoreAllMocks();
  });

  test('renders dynamic Cashfree option and completes pending pharmacy ledger payment via Cashfree UPI QR', async () => {
    let billState = {
      id: 205,
      billingId: 205,
      invoiceNumber: 'BILL-205',
      appointmentId: 22,
      patientId: 14,
      patientName: 'Sita',
      billingType: 'Pharmacy',
      totalAmount: 600,
      paidAmount: 0,
      outstandingAmount: 600,
      status: 'Pending',
      paymentMode: 'Cashfree',
      createdAt: '2026-12-10T10:00:00Z',
    };

    global.fetch = jest.fn(async (input, init = {}) => {
      const url = typeof input === 'string' ? input : input.url;
      const method = (init.method || 'GET').toUpperCase();

      if (url.includes('/api/hospital-payments/gateway-status')) {
        return jsonResponse({ enabled: true, mode: 'Test', paymentLinksEnabled: true });
      }
      if (url.includes('/api/Billing/pharmacy') && method === 'GET') {
        return jsonResponse([billState]);
      }
      if (url.includes('/api/Billing/appointments') && !url.includes('/prescription') && !url.includes('/dispensed-medicines')) {
        return jsonResponse([]);
      }
      if (url.includes('/api/pharmacy/medicines')) {
        return jsonResponse([]);
      }
      if (url.includes('/api/Billing/205')) {
        return jsonResponse(billState);
      }
      if (url.includes('/api/Billing/appointments/22/dispensed-medicines')) {
        return jsonResponse({
          appointmentId: 22,
          dispensedMedicines: [
            {
              prescriptionItemId: 301,
              medicineName: 'Azithromycin 500mg',
              dispensedQuantity: 6,
              unitPrice: 100,
              lineTotal: 600,
            },
          ],
        });
      }
      if (url.includes('/api/hospital-payments/bills/205/orders')) {
        return jsonResponse({
          billingId: 205,
          outstandingAmount: billState.outstandingAmount,
          reservedAmount: 0,
          availableAmount: billState.outstandingAmount,
          orders: [],
          paymentLinks: [],
        });
      }
      if (url.includes('/api/hospital-payments/qrs') && !url.includes('/reconcile') && method === 'POST') {
        return jsonResponse({
          localOrderId: 'qr-rx-205',
          mode: 'Test',
          amount: 600,
          status: 'QrIssued',
          action: 'custom',
          data: { url: null, payload: { qrcode: 'iVBORw0KGgoAAAANSUhEUg==' } },
        });
      }
      if (url.includes('/api/hospital-payments/qrs/orders/qr-rx-205/reconcile') && method === 'POST') {
        billState = {
          ...billState,
          paidAmount: 600,
          outstandingAmount: 0,
          status: 'Paid',
          paymentMode: 'Cashfree',
        };
        return jsonResponse({
          localOrderId: 'qr-rx-205',
          status: 'Paid',
          paymentConfirmed: true,
        });
      }
      if (url.includes('/api/InvoiceSettings') || url.includes('/api/Billing/payment-instructions')) {
        return jsonResponse({}, 403);
      }
      return jsonResponse([]);
    });

    render(
      <ToastProvider>
        <PharmacyBilling />
      </ToastProvider>
    );

    expect(await screen.findByText(/Cashfree \(Test · UPI QR \/ Card \/ Link\)/i)).toBeInTheDocument();
    expect(screen.getByText(/Cashfree Test active/i)).toBeInTheDocument();
    const payCashfreeBtn = await screen.findByRole('button', { name: /Pay with Cashfree/i });
    fireEvent.click(payCashfreeBtn);

    const dialog = await screen.findByRole('dialog', { name: /Invoice payment/i });
    expect(within(dialog).getByText('BILL-205')).toBeInTheDocument();

    const generateQrBtn = within(dialog).getByRole('button', { name: 'Generate UPI QR' });
    await waitFor(() => expect(generateQrBtn).toBeEnabled());
    fireEvent.click(generateQrBtn);
    expect(await within(dialog).findByAltText(/Cashfree UPI QR/i)).toBeInTheDocument();

    fireEvent.click(within(dialog).getByRole('button', { name: /Refresh payment status/i }));

    await waitFor(() => {
      expect(screen.queryByRole('dialog', { name: /Invoice payment/i })).not.toBeInTheDocument();
    });
    expect(await screen.findByText(/payment completed via Cashfree/i)).toBeInTheDocument();
  });

  test('opens Cashfree checkout automatically after verifying dispensing & generating a Pharmacy bill', async () => {
    let createdBill = null;

    global.fetch = jest.fn(async (input, init = {}) => {
      const url = typeof input === 'string' ? input : input.url;
      const method = (init.method || 'GET').toUpperCase();

      if (url.includes('/api/hospital-payments/gateway-status')) {
        return jsonResponse({ enabled: true, mode: 'Test', paymentLinksEnabled: true });
      }
      if (url.includes('/api/Billing/pharmacy') && method === 'GET') {
        return jsonResponse(createdBill ? [createdBill] : []);
      }
      if (url.includes('/api/Billing/appointments') && !url.includes('/prescription') && !url.includes('/dispensed-medicines')) {
        return jsonResponse([
          { appointmentId: 30, patientId: 18, patientName: 'Karthik', doctorName: 'Dr. Nair', branchId: 1 },
        ]);
      }
      if (url.includes('/api/pharmacy/medicines')) {
        return jsonResponse([
          { id: 77, name: 'Paracetamol 650mg', sellingPrice: 25, gstPercentage: 0, quantity: 50 },
        ]);
      }
      if (url.includes('/api/Billing/appointments/30/prescription')) {
        return jsonResponse({
          prescriptionId: 90,
          patientId: 18,
          medicines: [
            { prescriptionItemId: 501, medicineId: 77, medicineName: 'Paracetamol 650mg', prescribedQuantity: 4, sellingPrice: 25, gstPercentage: 0 },
          ],
        });
      }
      if (url.includes('/api/Billing/appointments/30/dispensed-medicines')) {
        return jsonResponse({
          appointmentId: 30,
          dispensedMedicines: [
            { prescriptionItemId: 501, medicineId: 77, medicineName: 'Paracetamol 650mg', dispensedQuantity: 4, unitPrice: 25, totalAmount: 100 },
          ],
        });
      }
      if (url.includes('/api/pharmacy/prescriptions/90/dispense')) {
        return jsonResponse({ ok: true });
      }
      if (url.includes('/api/Billing/pharmacy') && method === 'POST') {
        createdBill = {
          id: 309,
          billingId: 309,
          invoiceNumber: 'BILL-309',
          appointmentId: 30,
          patientId: 18,
          patientName: 'Karthik',
          billingType: 'Pharmacy',
          totalAmount: 100,
          paidAmount: 0,
          outstandingAmount: 100,
          status: 'Pending',
          medicines: [
            { prescriptionItemId: 501, medicineId: 77, medicineName: 'Paracetamol 650mg', dispensedQuantity: 4, unitPrice: 25, totalAmount: 100 },
          ],
        };
        return jsonResponse(createdBill);
      }
      if (url.includes('/api/Billing/309')) {
        return jsonResponse(createdBill);
      }
      if (url.includes('/api/hospital-payments/bills/309/orders')) {
        return jsonResponse({
          billingId: 309,
          outstandingAmount: 100,
          reservedAmount: 0,
          availableAmount: 100,
          orders: [],
          paymentLinks: [],
        });
      }
      if (url.includes('/api/InvoiceSettings') || url.includes('/api/Billing/payment-instructions')) {
        return jsonResponse({}, 403);
      }
      return jsonResponse([]);
    });

    render(
      <ToastProvider>
        <PharmacyBilling />
      </ToastProvider>
    );

    const apptSelect = await screen.findByLabelText(/Patient \/ Appointment/i);
    await waitFor(() => expect(screen.getByRole('option', { name: /Karthik/i })).toBeInTheDocument());
    fireEvent.change(apptSelect, { target: { value: '30' } });

    await waitFor(() => expect(screen.getByText('Paracetamol 650mg')).toBeInTheDocument());
    const generateBtn = screen.getByRole('button', { name: /Verify Dispensing & Generate Bill/i });
    await waitFor(() => expect(generateBtn).toBeEnabled());
    fireEvent.click(generateBtn);

    const dialog = await screen.findByRole('dialog', { name: /Invoice payment/i });
    expect(within(dialog).getByText('BILL-309')).toBeInTheDocument();
    await waitFor(() => {
      expect(within(dialog).getByText(/Pay Full \(₹100\.00\)/i)).toBeInTheDocument();
    });
  });
});
