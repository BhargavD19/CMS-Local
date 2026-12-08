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
});
