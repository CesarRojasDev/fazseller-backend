using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Payment : EntityBase
    {
        public long CompanyId { get; private set; }
        public long SubscriptionId { get; private set; }

        public decimal Amount { get; private set; }
        public Currency Currency { get; private set; } = Currency.PEN;
        public BillingCycle BillingCycle { get; private set; }

        public DateTime PeriodStart { get; private set; }
        public DateTime PeriodEnd { get; private set; }

        public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
        public string? ExternalPaymentId { get; private set; }
        public string? FailureReason { get; private set; }
        public DateTime? PaidAt { get; private set; }

        public Company Company { get; private set; } = null!;
        public Subscription Subscription { get; private set; } = null!;

        private Payment() { }

        public static Payment Create(
            long companyId,
            long subscriptionId,
            decimal amount,
            Currency currency,
            BillingCycle billingCycle,
            DateTime periodStart,
            DateTime periodEnd)
        {
            if (companyId <= 0)
                throw new ArgumentException("El CompanyId es inválido.");

            if (subscriptionId <= 0)
                throw new ArgumentException("El SubscriptionId es inválido.");

            if (amount <= 0)
                throw new ArgumentException("El monto debe ser mayor que cero.");

            if (periodEnd <= periodStart)
                throw new ArgumentException("El periodo es inválido.");

            return new Payment
            {
                CompanyId = companyId,
                SubscriptionId = subscriptionId,
                Amount = amount,
                Currency = currency,
                BillingCycle = billingCycle,
                PeriodStart = periodStart,
                PeriodEnd = periodEnd
            };
        }

        public void MarkAsProcessing(string? externalPaymentId = null)
        {
            EnsureStatus(PaymentStatus.Pending);

            Status = PaymentStatus.Processing;
            ExternalPaymentId = externalPaymentId ?? ExternalPaymentId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPaid(string externalPaymentId)
        {
            if (string.IsNullOrWhiteSpace(externalPaymentId))
                throw new ArgumentException("El id del pago externo es obligatorio.");

            EnsureStatus(PaymentStatus.Pending, PaymentStatus.Processing);

            Status = PaymentStatus.Paid;
            ExternalPaymentId = externalPaymentId.Trim();
            PaidAt = DateTime.UtcNow;
            FailureReason = null;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsFailed(string? reason = null)
        {
            EnsureStatus(PaymentStatus.Pending, PaymentStatus.Processing);

            Status = PaymentStatus.Failed;
            FailureReason = reason?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            EnsureStatus(PaymentStatus.Pending, PaymentStatus.Processing);

            Status = PaymentStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Refund()
        {
            EnsureStatus(PaymentStatus.Paid);

            Status = PaymentStatus.Refunded;
            UpdatedAt = DateTime.UtcNow;
        }

        private void EnsureStatus(params PaymentStatus[] allowed)
        {
            if (!allowed.Contains(Status))
                throw new InvalidOperationException($"No se puede cambiar un pago en estado {Status}.");
        }
    }
}