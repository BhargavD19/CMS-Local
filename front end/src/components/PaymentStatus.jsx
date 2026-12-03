import React from "react";
import { formatUtcDateTimeIST } from "../utils/dateTimeFormat";

export const formatPaidDateTime = (value) => {
  return formatUtcDateTimeIST(value, "");
};

export const PaymentStatusBadge = ({ status = "Paid", className = "" }) => {
  const normalizedStatus = String(status || "Paid").trim();
  const key = normalizedStatus.toLowerCase();

  let statusClass = "rc-status-badge-paid";
  let displayLabel = "PAID";

  if (key === "pending") {
    statusClass = "rc-status-badge-pending";
    displayLabel = "PENDING";
  } else if (key === "partial") {
    statusClass = "rc-status-badge-partial";
    displayLabel = "PARTIAL";
  } else if (key === "cancelled" || key === "canceled") {
    statusClass = "rc-status-badge-cancelled";
    displayLabel = "CANCELLED";
  }

  return (
    <span className={`rc-status-badge ${statusClass} ${className}`.trim()}>
      {displayLabel}
    </span>
  );
};

export const PaidStamp = () => null;

export const PaymentDetails = ({
  paymentStatus = "Paid",
  paidDate,
  paymentMethod,
  transactionId,
}) => {
  if (paymentStatus !== "Paid") return null;

  const formattedDate = paidDate
    ? formatPaidDateTime(paidDate)
    : formatPaidDateTime(new Date());

  return (
    <div className="rc-payment-details">
      <div>
        <strong>Status:</strong> <PaymentStatusBadge status={paymentStatus} />
      </div>
      <div>
        <strong>Paid Date:</strong> {formattedDate}
      </div>
      {paymentMethod && (
        <div>
          <strong>Method:</strong> {paymentMethod}
        </div>
      )}
      {transactionId && (
        <div>
          <strong>Txn ID:</strong> {transactionId}
        </div>
      )}
    </div>
  );
};

export default PaymentStatusBadge;
