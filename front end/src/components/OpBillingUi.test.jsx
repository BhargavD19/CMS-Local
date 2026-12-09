import React from 'react';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { InvoicePaymentCheckout } from './OpBillingUi';
import * as api from '../utils/paymentApi';

describe('OpBillingUi InvoicePaymentCheckout', () => {
  beforeEach(() => {
    if (!globalThis.crypto) globalThis.crypto = {};
    if (!globalThis.crypto.randomUUID) {
      globalThis.crypto.randomUUID = () => '11111111-1111-4111-8111-111111111111';
    }
  });

  afterEach(() => {
    jest.restoreAllMocks();
  });

  test('desktopQrClientContext normalizes browser and OS for Cashfree QR API', () => {
    expect(api.desktopQrClientContext({
      userAgent: 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0.0.0 Safari/537.36',
      platform: 'Win32',
    })).toEqual({ desktopBrowser: 'chrome', desktopOs: 'windows' });

    expect(api.desktopQrClientContext({
      userAgent: 'Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 Chrome/131.0.0.0 Safari/537.36 Edg/131.0.0.0',
      platform: 'MacIntel',
    })).toEqual({ desktopBrowser: 'edge', desktopOs: 'macos' });

    expect(api.desktopQrClientContext({
      userAgent: 'Mozilla/5.0 (X11; Linux x86_64; rv:132.0) Gecko/20100101 Firefox/132.0',
      platform: 'Linux x86_64',
    })).toEqual({ desktopBrowser: 'firefox', desktopOs: 'linux' });
  });

  test('suppresses Admin-only 403 instruction error and uses invoice clinic template fallback', async () => {
    const forbidden = Object.assign(new Error('Forbidden'), { status: 403 });
    jest.spyOn(api, 'loadInvoicePaymentSettings').mockRejectedValueOnce(forbidden);
    jest.spyOn(api, 'fetchHospitalBillingOrders').mockResolvedValueOnce({
      billingId: 8,
      reservedAmount: 0,
      availableAmount: 500,
      orders: [],
    });
    jest.spyOn(api, 'fetchInvoiceForCheckout').mockResolvedValueOnce({
      id: 8,
      invoiceNumber: 'BILL-8',
      patientName: 'Durga',
      totalAmount: 500,
      paidAmount: 0,
      outstandingAmount: 500,
      clinic: {
        invoiceTemplate: JSON.stringify({
          paymentInstructions: { upiId: 'clinic@upi', footerText: 'Clinic receipt footer' },
        }),
      },
    });

    render(<InvoicePaymentCheckout invoice={{ id: 8, invoiceNumber: 'BILL-8', totalAmount: 500, paidAmount: 0 }} />);

    expect(await screen.findByText('Merchant UPI reference: clinic@upi')).toBeInTheDocument();
    expect(screen.getByText('Clinic receipt footer')).toBeInTheDocument();
    expect(screen.queryByText(/Saved payment instructions could not be loaded/i)).not.toBeInTheDocument();
  });

  test('shows pending Cashfree order reservation, allows cancelling unpaid order, and then generates UPI QR', async () => {
    const userAgentSpy = jest.spyOn(window.navigator, 'userAgent', 'get').mockReturnValue(
      'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0.0.0 Safari/537.36'
    );
    const platformSpy = jest.spyOn(window.navigator, 'platform', 'get').mockReturnValue('Win32');
    expect(userAgentSpy).toBeDefined();
    expect(platformSpy).toBeDefined();
    jest.spyOn(api, 'loadInvoicePaymentSettings').mockRejectedValueOnce(Object.assign(new Error('Forbidden'), { status: 403 }));
    jest.spyOn(api, 'fetchInvoiceForCheckout').mockResolvedValue({
      id: 8,
      invoiceNumber: 'BILL-8',
      patientName: 'Durga',
      totalAmount: 500,
      paidAmount: 0,
      outstandingAmount: 500,
    });
    const ordersSpy = jest.spyOn(api, 'fetchHospitalBillingOrders')
      .mockResolvedValueOnce({
        billingId: 8,
        reservedAmount: 500,
        availableAmount: 0,
        orders: [{
          localOrderId: '1b5b855167da495999148893947f4d48',
          gatewayOrderId: '1b5b855167da495999148893947f4d48',
          amount: 500,
          currency: 'INR',
          mode: 'Test',
          status: 'Pending',
          isExpired: false,
          isQrOrder: false,
          canResumeCheckout: true,
          paymentSessionId: 'session_abc',
          canVerify: true,
          canCancel: true,
        }],
      })
      .mockResolvedValue({
        billingId: 8,
        reservedAmount: 0,
        availableAmount: 500,
        orders: [],
      });
    const cancelSpy = jest.spyOn(api, 'cancelHospitalPaymentOrder').mockResolvedValueOnce({
      localOrderId: '1b5b855167da495999148893947f4d48',
      status: 'Cancelled',
      reservationReleased: true,
    });
    const qrSpy = jest.spyOn(api, 'createHospitalQr').mockResolvedValueOnce({
      localOrderId: '2c6c855167da495999148893947f4d49',
      mode: 'Test',
      amount: 500,
      action: 'custom',
      data: { url: null, payload: { qrcode: 'iVBORw0KGgoAAAANSUhEUg==' } },
    });

    render(<InvoicePaymentCheckout invoice={{ id: 8, invoiceNumber: 'BILL-8', totalAmount: 500, paidAmount: 0 }} />);

    expect(await screen.findByText(/Existing payment request reserving/i)).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Cancel unpaid request' }));

    await waitFor(() => {
      expect(cancelSpy).toHaveBeenCalledWith('1b5b855167da495999148893947f4d48');
    });
    expect(await screen.findByText(/Unpaid payment request cancelled/i)).toBeInTheDocument();
    expect(ordersSpy).toHaveBeenCalledTimes(2);

    fireEvent.click(screen.getByRole('button', { name: 'Generate UPI QR' }));

    await waitFor(() => {
      expect(qrSpy).toHaveBeenCalledWith(expect.objectContaining({
        billingId: 8,
        amount: 500,
        idempotencyKey: expect.any(String),
        desktopBrowser: expect.stringMatching(/^(chrome|edge|firefox|safari|others)$/),
        desktopOs: expect.stringMatching(/^(windows|macos|linux|others)$/),
      }));
    });
    expect(await screen.findByAltText(/Cashfree UPI QR/i)).toBeInTheDocument();
  });

  test('handles 409 AwaitingPayment gracefully when checking existing pending order status', async () => {
    jest.spyOn(api, 'loadInvoicePaymentSettings').mockRejectedValueOnce(Object.assign(new Error('Forbidden'), { status: 403 }));
    jest.spyOn(api, 'fetchInvoiceForCheckout').mockResolvedValue({
      id: 8,
      invoiceNumber: 'BILL-8',
      patientName: 'Durga',
      totalAmount: 500,
      paidAmount: 0,
      outstandingAmount: 500,
    });
    jest.spyOn(api, 'fetchHospitalBillingOrders').mockResolvedValue({
      billingId: 8,
      reservedAmount: 500,
      availableAmount: 0,
      orders: [{
        localOrderId: '1b5b855167da495999148893947f4d48',
        gatewayOrderId: '1b5b855167da495999148893947f4d48',
        amount: 500,
        currency: 'INR',
        mode: 'Test',
        status: 'Pending',
        isExpired: false,
        isQrOrder: false,
        canResumeCheckout: true,
        paymentSessionId: 'session_abc',
        canVerify: true,
        canCancel: true,
      }],
    });
    jest.spyOn(api, 'verifyHospitalPayment').mockRejectedValueOnce(
      Object.assign(new Error('No successful gateway payment found yet.'), {
        status: 409,
        payload: { status: 'AwaitingPayment' },
      })
    );

    render(<InvoicePaymentCheckout invoice={{ id: 8, invoiceNumber: 'BILL-8', totalAmount: 500, paidAmount: 0 }} />);

    fireEvent.click(await screen.findByRole('button', { name: 'Check payment status' }));
    expect(await screen.findByText(/No completed payment found at Cashfree yet/i)).toBeInTheDocument();
  });
});
