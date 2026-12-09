import React from 'react';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import PaymentAdministration from './PaymentAdministration';
import { ToastProvider } from '../ToastProvider';
import { PAYMENT_API_CONTRACTS } from '../../config/api';
import * as api from '../../utils/paymentApi';

const renderHospitalSettings = () => render(
  <ToastProvider>
    <PaymentAdministration scope="hospital" canEdit settingsOnly />
  </ToastProvider>
);

describe('PaymentAdministration (hospital merchant verification)', () => {
  afterEach(() => {
    jest.restoreAllMocks();
  });

  test('hospital test-connection API contract only requires mode', () => {
    const contract = PAYMENT_API_CONTRACTS['POST hospital/payment-settings/test-connection'];
    expect(contract.required).toEqual(['mode']);
    expect(() => api.testMerchantConnection).not.toThrow();
  });

  test('auto-verifies saved hospital credentials without Credential ID or Cashfree order ID and enables payments afterward', async () => {
    const unverifiedState = {
      exists: true,
      id: 1,
      hospitalId: 1,
      provider: 'Cashfree',
      merchantName: 'Hospital Owner',
      mode: 'Test',
      isEnabled: false,
      kycStatus: 'NotStarted',
      credentialReference: 'hosp-ref-1',
      credentialConfigured: true,
      isCredentialVerified: false,
      lastCredentialVerifiedAt: null,
      credentialVerificationMessage: null,
    };
    const verifiedState = {
      ...unverifiedState,
      isCredentialVerified: true,
      lastCredentialVerifiedAt: '2026-12-08T09:00:00Z',
      credentialVerificationMessage: 'Cashfree Sandbox verification order created successfully.',
    };
    const enabledState = {
      ...verifiedState,
      isEnabled: true,
    };

    const fetchSpy = jest.spyOn(api, 'fetchHospitalMerchantSettings')
      .mockResolvedValueOnce(unverifiedState)
      .mockResolvedValueOnce(verifiedState)
      .mockResolvedValueOnce(enabledState);

    const testSpy = jest.spyOn(api, 'testMerchantConnection').mockResolvedValue({
      message: 'Cashfree credentials verified. Enable merchant using PUT.',
      credentialId: 9,
      isVerified: true,
      hospitalId: 1,
      mode: 'Test',
    });

    const saveSpy = jest.spyOn(api, 'saveHospitalMerchantSettings').mockResolvedValue({
      message: 'Merchant settings saved.',
      setting: enabledState,
    });

    renderHospitalSettings();

    expect(await screen.findByText('Hospital Owner')).toBeInTheDocument();
    expect(screen.getByText('Configured')).toBeInTheDocument();
    expect(screen.getByText('Not Verified')).toBeInTheDocument();
    expect(screen.queryByLabelText(/Credential ID/i)).not.toBeInTheDocument();
    expect(screen.queryByLabelText(/Cashfree order ID/i)).not.toBeInTheDocument();

    const statusSelect = screen.getByLabelText('Status');
    const enabledOption = screen.getByRole('option', { name: 'Enabled' });
    expect(statusSelect).toHaveValue('Disabled');
    expect(enabledOption).toBeDisabled();

    fireEvent.click(screen.getByRole('button', { name: 'Test Connection' }));

    await waitFor(() => {
      expect(testSpy).toHaveBeenCalledWith(false, { mode: 'Test' });
    });
    expect(await screen.findByText('Verified')).toBeInTheDocument();
    expect(screen.getByText('Cashfree Sandbox verification order created successfully.')).toBeInTheDocument();
    expect(enabledOption).toBeEnabled();

    fireEvent.change(statusSelect, { target: { value: 'Enabled' } });
    fireEvent.click(screen.getByLabelText('I confirm these merchant payment details'));
    fireEvent.click(screen.getByRole('button', { name: 'Save merchant settings' }));

    await waitFor(() => {
      expect(saveSpy).toHaveBeenCalledWith({
        merchantName: 'Hospital Owner',
        mode: 'Test',
        isEnabled: true,
        credentialReference: 'hosp-ref-1',
      });
    });

    await waitFor(() => {
      expect(fetchSpy).toHaveBeenCalledTimes(3);
    });
    expect(statusSelect).toHaveValue('Enabled');

    fireEvent.change(screen.getByLabelText('Cashfree Secret Key'), { target: { value: 'new-secret-key' } });
    expect(enabledOption).toBeDisabled();
  });

  test('renders Create merchant settings before hospital credentials exist', async () => {
    jest.spyOn(api, 'fetchHospitalMerchantSettings').mockResolvedValueOnce({
      exists: false,
      hospitalId: 1,
      provider: 'Cashfree',
      merchantName: 'Hospital Owner',
      mode: 'Test',
      isEnabled: false,
      credentialConfigured: false,
    });

    renderHospitalSettings();

    expect(await screen.findByRole('button', { name: 'Create merchant settings' })).toBeDisabled();
    expect(screen.getByRole('button', { name: 'Test Connection' })).toBeDisabled();
    expect(screen.getByRole('option', { name: 'Enabled' })).toBeDisabled();
  });

  test('creates Cashfree payment link using Billing ID, populates Payment link ID, reconciles, and revokes cleanly', async () => {
    if (!globalThis.crypto) globalThis.crypto = {};
    const previousRandomUuid = globalThis.crypto.randomUUID;
    let seq = 0;
    globalThis.crypto.randomUUID = () => `11111111-1111-4111-8111-11111111111${++seq}`;
    try {
      jest.spyOn(window, 'confirm').mockReturnValue(true);
    jest.spyOn(api, 'fetchHospitalMerchantSettings').mockResolvedValueOnce({
      exists: true,
      hospitalId: 1,
      provider: 'Cashfree',
      merchantName: 'Hospital Owner',
      mode: 'Test',
      isEnabled: true,
      credentialConfigured: true,
      isCredentialVerified: true,
    });
    const createLinkSpy = jest.spyOn(api, 'createHospitalPaymentLink')
      .mockResolvedValueOnce({
        paymentLinkId: 42,
        billingId: 9,
        amount: 500,
        currency: 'INR',
        paymentLinkUrl: 'https://payments-test.cashfree.com/links/test_42',
        status: 'Active',
      })
      .mockResolvedValueOnce({
        paymentLinkId: 43,
        billingId: 9,
        amount: 500,
        currency: 'INR',
        paymentLinkUrl: 'https://payments-test.cashfree.com/links/test_43',
        status: 'Active',
      });
    const reconcileSpy = jest.spyOn(api, 'reconcileHospitalPaymentLink').mockResolvedValueOnce({
      paymentLinkId: 42,
      status: 'Paid',
      paymentConfirmed: true,
      financialAllocationCompleted: true,
    });
    const revokeSpy = jest.spyOn(api, 'revokeHospitalPaymentLink').mockResolvedValueOnce({
      paymentLinkId: 42,
      status: 'Cancelled',
      reservationReleased: true,
    });

    render(
      <ToastProvider>
        <PaymentAdministration scope="hospital" canEdit initialSection="collections" />
      </ToastProvider>
    );

    const billingInput = await screen.findByLabelText('Billing ID');
    fireEvent.change(billingInput, { target: { value: '9' } });
    fireEvent.click(screen.getByLabelText(/Confirm bill and amount/i));
    fireEvent.click(screen.getByRole('button', { name: 'Create payment link' }));

    await waitFor(() => {
      expect(createLinkSpy).toHaveBeenCalledWith(expect.objectContaining({
        billingId: 9,
        idempotencyKey: '11111111-1111-4111-8111-111111111111',
      }));
    });
    expect(screen.getByRole('link', { name: 'Open payment resource' })).toHaveAttribute('href', 'https://payments-test.cashfree.com/links/test_42');
    expect(screen.getByLabelText('QR ID, local order ID or payment link ID')).toHaveValue('42');

    fireEvent.click(screen.getByRole('button', { name: 'Reconcile payment link' }));
    await waitFor(() => expect(reconcileSpy).toHaveBeenCalledWith('42'));

    fireEvent.click(screen.getByRole('button', { name: 'Revoke payment link' }));
    await waitFor(() => expect(revokeSpy).toHaveBeenCalledWith('42'));

      fireEvent.click(screen.getByRole('button', { name: 'Create payment link' }));
      await waitFor(() => {
        expect(createLinkSpy).toHaveBeenNthCalledWith(2, expect.objectContaining({
          billingId: 9,
          idempotencyKey: '11111111-1111-4111-8111-111111111112',
        }));
      });
    } finally {
      globalThis.crypto.randomUUID = previousRandomUuid;
    }
  });

  test('shows reservation details on 409 conflict and allows cancelling an unpaid pending order before creating payment link', async () => {
    if (!globalThis.crypto) globalThis.crypto = {};
    const previousRandomUuid = globalThis.crypto.randomUUID;
    let seq = 0;
    globalThis.crypto.randomUUID = () => `22222222-2222-4222-8222-22222222222${++seq}`;
    try {
      jest.spyOn(window, 'confirm').mockReturnValue(true);
      jest.spyOn(api, 'fetchHospitalMerchantSettings').mockResolvedValueOnce({
        exists: true,
        hospitalId: 1,
        provider: 'Cashfree',
        merchantName: 'Hospital Owner',
        mode: 'Test',
        isEnabled: true,
        credentialConfigured: true,
        isCredentialVerified: true,
      });
      const conflictError = new Error('Amount exceeds unreserved invoice balance.');
      conflictError.status = 409;
      conflictError.payload = {
        message: 'Amount exceeds unreserved invoice balance.',
        paymentLinkId: null,
        outstandingAmount: 500,
        reservedAmount: 500,
        reservedOrderAmount: 500,
        reservedQrAmount: 0,
        reservedPaymentLinkAmount: 0,
        availableAmount: 0,
      };
      const createLinkSpy = jest.spyOn(api, 'createHospitalPaymentLink')
        .mockRejectedValueOnce(conflictError)
        .mockResolvedValueOnce({
          paymentLinkId: 44,
          billingId: 9,
          amount: 500,
          currency: 'INR',
          paymentLinkUrl: 'https://payments-test.cashfree.com/links/test_44',
          status: 'Active',
        });
      jest.spyOn(api, 'fetchHospitalBillingOrders')
        .mockResolvedValueOnce({
          billingId: 9,
          totalAmount: 500,
          paidAmount: 0,
          outstandingAmount: 500,
          reservedOrderAmount: 500,
          reservedQrAmount: 0,
          reservedPaymentLinkAmount: 0,
          reservedAmount: 500,
          availableAmount: 0,
          orders: [
            {
              localOrderId: '616e193a8c434520bc237f0c9df2fcb4',
              gatewayOrderId: '616e193a8c434520bc237f0c9df2fcb4',
              amount: 500,
              currency: 'INR',
              mode: 'Test',
              status: 'Pending',
              isQrOrder: false,
              canVerify: true,
              canCancel: true,
            },
          ],
          paymentLinks: [],
        })
        .mockResolvedValueOnce({
          billingId: 9,
          totalAmount: 500,
          paidAmount: 0,
          outstandingAmount: 500,
          reservedOrderAmount: 0,
          reservedQrAmount: 0,
          reservedPaymentLinkAmount: 0,
          reservedAmount: 0,
          availableAmount: 500,
          orders: [],
          paymentLinks: [],
        });
      const cancelOrderSpy = jest.spyOn(api, 'cancelHospitalPaymentOrder').mockResolvedValueOnce({
        localOrderId: '616e193a8c434520bc237f0c9df2fcb4',
        status: 'Cancelled',
        reservationReleased: true,
      });

      render(
        <ToastProvider>
          <PaymentAdministration scope="hospital" canEdit initialSection="collections" />
        </ToastProvider>
      );

      fireEvent.change(await screen.findByLabelText('Billing ID'), { target: { value: '9' } });
      fireEvent.change(screen.getByLabelText('QR or link amount (₹)'), { target: { value: '500' } });
      fireEvent.click(screen.getByLabelText(/Confirm bill and amount/i));
      fireEvent.click(screen.getByRole('button', { name: 'Create payment link' }));

      expect(await screen.findByRole('alert')).toHaveTextContent(/Reserved: orders ₹500\.00.*Available ₹0\.00/i);
      expect(await screen.findByText('616e193a8c434520bc237f0c9df2fcb4')).toBeInTheDocument();

      fireEvent.click(screen.getByRole('button', { name: 'Cancel unpaid order' }));
      await waitFor(() => expect(cancelOrderSpy).toHaveBeenCalledWith('616e193a8c434520bc237f0c9df2fcb4'));
      await waitFor(() => expect(screen.getByRole('region', { name: 'Invoice reservations' })).toHaveTextContent('₹500.00'));

      fireEvent.click(screen.getByRole('button', { name: 'Create payment link' }));
      await waitFor(() => {
        expect(createLinkSpy).toHaveBeenNthCalledWith(2, expect.objectContaining({
          billingId: 9,
          amount: 500,
        }));
      });
      expect(await screen.findByRole('link', { name: 'Open payment resource' })).toHaveAttribute('href', 'https://payments-test.cashfree.com/links/test_44');
    } finally {
      globalThis.crypto.randomUUID = previousRandomUuid;
    }
  });
});
