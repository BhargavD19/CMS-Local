export const HALF_GST_RATE = 0.09;
export const DEFAULT_GST_RATE = HALF_GST_RATE * 2;

export const toCents = (value = 0) => Math.round(Math.max(0, Number(value) || 0) * 100);
export const fromCents = (cents = 0) => Math.round(Number(cents) || 0) / 100;

export const roundCurrency = (value = 0) => fromCents(toCents(value));

export const normalizeDiscountPercent = (value) =>
  Math.min(100, Math.max(0, Number(value) || 0));

export const getDiscountAmount = (amount, discountPercent) =>
  fromCents(Math.round((toCents(amount) * normalizeDiscountPercent(discountPercent)) / 100));

export const getTaxableFromGstTotal = (amount = 0, gstRate = DEFAULT_GST_RATE) => {
  const cents = toCents(amount);
  const rate = Math.max(0, Number(gstRate) || 0);
  if (rate <= 0) return fromCents(cents);
  return fromCents(Math.round(cents / (1 + rate)));
};

export const computeServiceTaxBreakdown = ({
  grossAmount = 0,
  discountPercent = 0,
  taxInclusive = false,
  gstRate = DEFAULT_GST_RATE,
} = {}) => {
  const rate = Math.max(0, Number(gstRate) || 0);
  const discountPercentage = normalizeDiscountPercent(discountPercent);

  if (taxInclusive && rate > 0) {
    const grossCents = toCents(grossAmount);
    const discountCents = Math.round((grossCents * discountPercentage) / 100);
    const totalCents = Math.max(0, grossCents - discountCents);
    const taxableCents = Math.round(totalCents / (1 + rate));
    const gstCents = totalCents - taxableCents;
    const cgstCents = Math.round(gstCents / 2);
    const sgstCents = gstCents - cgstCents;

    const preDiscountSubTotalCents =
      discountPercentage === 0 ? taxableCents : Math.round(grossCents / (1 + rate));
    const preDiscountGstCents = grossCents - preDiscountSubTotalCents;
    const preDiscountCgstCents = Math.round(preDiscountGstCents / 2);
    const preDiscountSgstCents = preDiscountGstCents - preDiscountCgstCents;

    const gstPercentage = Math.round(rate * 10000) / 100;
    const halfPercent = Math.round((gstPercentage / 2) * 100) / 100;

    return {
      subtotal: fromCents(preDiscountSubTotalCents),
      taxableAmount: fromCents(taxableCents),
      cgst: fromCents(cgstCents),
      sgst: fromCents(sgstCents),
      gst: fromCents(gstCents),
      grossCgst: fromCents(preDiscountCgstCents),
      grossSgst: fromCents(preDiscountSgstCents),
      grossGst: fromCents(preDiscountGstCents),
      grossTotal: fromCents(grossCents),
      discountPercentage,
      discountAmount: fromCents(discountCents),
      total: fromCents(totalCents),
      gstPercentage,
      cgstPercentage: halfPercent,
      sgstPercentage: halfPercent,
      taxInclusive: true,
    };
  }

  const subtotal = Math.max(0, Number(grossAmount) || 0);
  const halfRate = rate / 2;
  const cgst = rate > 0 ? subtotal * halfRate : 0;
  const sgst = rate > 0 ? subtotal * halfRate : 0;
  const grossTotal = subtotal + cgst + sgst;
  const discountAmount = getDiscountAmount(grossTotal, discountPercentage);
  const total = Math.max(0, grossTotal - discountAmount);
  const gstPercentage = Math.round(rate * 10000) / 100;
  const halfPercent = Math.round((gstPercentage / 2) * 100) / 100;

  return {
    subtotal,
    taxableAmount: Math.max(0, subtotal - getDiscountAmount(subtotal, discountPercentage)),
    cgst,
    sgst,
    gst: cgst + sgst,
    grossCgst: cgst,
    grossSgst: sgst,
    grossGst: cgst + sgst,
    grossTotal,
    discountPercentage,
    discountAmount,
    total,
    gstPercentage,
    cgstPercentage: halfPercent,
    sgstPercentage: halfPercent,
    taxInclusive: false,
  };
};

export const getBillingTotals = (rows = [], discountPercent = 0, options = {}) => {
  const grossAmount = rows.reduce(
    (sum, row) => sum + (Number(row.unitPrice) || 0) * (Number(row.quantity) || 0),
    0
  );
  return computeServiceTaxBreakdown({
    grossAmount,
    discountPercent,
    taxInclusive: Boolean(options?.taxInclusive),
    gstRate: options?.gstRate !== undefined ? options.gstRate : DEFAULT_GST_RATE,
  });
};

export const getServiceLineBreakdowns = (
  rows = [],
  { taxInclusive = false, gstRate = DEFAULT_GST_RATE } = {}
) => {
  if (!Array.isArray(rows) || !rows.length) return [];

  const rate = Math.max(0, Number(gstRate) || 0);
  const halfRate = rate / 2;

  if (!taxInclusive || rate <= 0) {
    return rows.map((row) => {
      const amount = (Number(row.unitPrice) || 0) * (Number(row.quantity) || 0);
      const cgst = rate > 0 ? amount * halfRate : 0;
      const sgst = rate > 0 ? amount * halfRate : 0;
      return {
        taxableAmount: amount,
        cgst,
        sgst,
        netAmount: amount + cgst + sgst,
      };
    });
  }

  // Match backend ProjectLabBillingLines so line sums equal the pre-discount inclusive summary.
  const lineCents = rows.map((row) =>
    toCents((Number(row.unitPrice) || 0) * (Number(row.quantity) || 0))
  );
  const grossCents = lineCents.reduce((sum, cents) => sum + cents, 0);
  const targetTaxableCents = Math.round(grossCents / (1 + rate));
  const targetGstCents = grossCents - targetTaxableCents;
  const targetCgstCents = Math.round(targetGstCents / 2);
  const targetSgstCents = targetGstCents - targetCgstCents;

  let adjustmentIndex = 0;
  for (let i = 1; i < lineCents.length; i += 1) {
    if (lineCents[i] >= lineCents[adjustmentIndex]) adjustmentIndex = i;
  }

  let runningTaxable = 0;
  let runningCgst = 0;
  let runningSgst = 0;
  const breakdowns = new Array(rows.length);

  for (let i = 0; i < rows.length; i += 1) {
    if (i === adjustmentIndex) continue;
    const cents = lineCents[i];
    const taxable = Math.round(cents / (1 + rate));
    const gst = cents - taxable;
    const cgst = Math.round(gst / 2);
    const sgst = gst - cgst;
    runningTaxable += taxable;
    runningCgst += cgst;
    runningSgst += sgst;
    breakdowns[i] = {
      taxableAmount: fromCents(taxable),
      cgst: fromCents(cgst),
      sgst: fromCents(sgst),
      netAmount: fromCents(cents),
    };
  }

  breakdowns[adjustmentIndex] = {
    taxableAmount: fromCents(targetTaxableCents - runningTaxable),
    cgst: fromCents(targetCgstCents - runningCgst),
    sgst: fromCents(targetSgstCents - runningSgst),
    netAmount: fromCents(lineCents[adjustmentIndex]),
  };

  return breakdowns;
};

const pickFiniteNumber = (source = {}, keys = []) => {
  for (const key of keys) {
    const value = source?.[key];
    if (value === undefined || value === null || value === "") continue;
    const numeric = Number(typeof value === "string" ? value.replace(/[^0-9.-]/g, "") : value);
    if (Number.isFinite(numeric)) return numeric;
  }
  return undefined;
};

export const hydrateSavedServiceTotals = (bill = {}, fallbackTotals = {}) => {
  const backendTotal = pickFiniteNumber(bill, [
    "totalAmount",
    "TotalAmount",
    "netAmount",
    "NetAmount",
    "payableAmount",
    "PayableAmount",
    "grandTotal",
    "GrandTotal",
  ]);
  if (backendTotal === undefined) return fallbackTotals;

  const billingType = String(bill?.billingType || bill?.BillingType || bill?.type || "").toLowerCase();
  const isLab = billingType === "lab" || billingType === "diagnostic";

  const explicitGstPct = pickFiniteNumber(bill, ["gstPercentage", "GstPercentage"]);
  const explicitCgstAmt = pickFiniteNumber(bill, ["cgstAmount", "CGSTAmount"]);
  const explicitSgstAmt = pickFiniteNumber(bill, ["sgstAmount", "SGSTAmount"]);
  const explicitGstAmt = pickFiniteNumber(bill, ["gstAmount", "GSTAmount"]);

  const gstPercentage =
    explicitGstPct !== undefined
      ? explicitGstPct
      : explicitGstAmt === 0 && explicitCgstAmt === 0
      ? 0
      : fallbackTotals?.gstPercentage ?? 18;

  const cgst = explicitCgstAmt ?? (gstPercentage === 0 ? 0 : fallbackTotals?.cgst ?? 0);
  const sgst = explicitSgstAmt ?? (gstPercentage === 0 ? 0 : fallbackTotals?.sgst ?? 0);
  const gst = explicitGstAmt ?? cgst + sgst;
  const discountAmount =
    pickFiniteNumber(bill, ["discountAmount", "DiscountAmount"]) ?? fallbackTotals?.discountAmount ?? 0;
  const discountPercentage =
    pickFiniteNumber(bill, ["discountPercentage", "DiscountPercentage"]) ??
    fallbackTotals?.discountPercentage ??
    0;
  const apiSubTotal = pickFiniteNumber(bill, [
    "subTotal",
    "SubTotal",
    "subtotal",
    "Subtotal",
    "medicineCharge",
    "MedicineCharge",
  ]);
  const apiTaxable = pickFiniteNumber(bill, ["taxableAmount", "TaxableAmount"]);
  const labCharge = pickFiniteNumber(bill, ["labCharge", "LabCharge"]);

  const taxInclusive =
    bill?.taxInclusive !== undefined || bill?.TaxInclusive !== undefined
      ? Boolean(bill.taxInclusive ?? bill.TaxInclusive)
      : gstPercentage > 0 &&
        ((isLab && labCharge !== undefined && Math.abs(backendTotal + discountAmount - labCharge) <= 0.05) ||
          Boolean(fallbackTotals?.taxInclusive));

  if (gstPercentage === 0) {
    const subtotal = apiSubTotal ?? apiTaxable ?? backendTotal + discountAmount;
    const grossTotal = pickFiniteNumber(bill, ["grossTotal", "GrossTotal"]) ?? subtotal;
    return {
      ...fallbackTotals,
      subtotal,
      taxableAmount: apiTaxable ?? backendTotal,
      cgst: 0,
      sgst: 0,
      gst: 0,
      grossCgst: 0,
      grossSgst: 0,
      grossGst: 0,
      grossTotal,
      discountPercentage,
      discountAmount,
      total: backendTotal,
      gstPercentage: 0,
      cgstPercentage: 0,
      sgstPercentage: 0,
      taxInclusive: false,
    };
  }

  const subtotal = apiSubTotal ?? fallbackTotals?.subtotal ?? backendTotal;
  const taxableAmount = apiTaxable ?? fallbackTotals?.taxableAmount ?? subtotal;
  const grossTotal = taxInclusive
    ? labCharge ?? backendTotal + discountAmount
    : pickFiniteNumber(bill, ["grossTotal", "GrossTotal"]) ?? subtotal + gst;

  const preDiscountSummary =
    taxInclusive && discountAmount > 0
      ? computeServiceTaxBreakdown({
          grossAmount: grossTotal,
          discountPercent: 0,
          taxInclusive: true,
          gstRate: gstPercentage / 100,
        })
      : null;

  return {
    ...fallbackTotals,
    subtotal,
    taxableAmount,
    cgst,
    sgst,
    gst,
    grossCgst: preDiscountSummary ? preDiscountSummary.grossCgst : cgst,
    grossSgst: preDiscountSummary ? preDiscountSummary.grossSgst : sgst,
    grossGst: preDiscountSummary ? preDiscountSummary.grossGst : gst,
    grossTotal,
    discountPercentage,
    discountAmount,
    total: backendTotal,
    gstPercentage,
    cgstPercentage:
      pickFiniteNumber(bill, ["cgstPercentage", "CgstPercentage"]) ?? gstPercentage / 2,
    sgstPercentage:
      pickFiniteNumber(bill, ["sgstPercentage", "SgstPercentage"]) ?? gstPercentage / 2,
    taxInclusive,
  };
};

