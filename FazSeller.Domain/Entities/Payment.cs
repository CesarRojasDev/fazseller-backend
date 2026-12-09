
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Payment : EntityBase
    {
        public long CompanyId { get; private set; }
        public long SubscriptionId { get; private set; }

        public decimal Amount { get; private set; }

        public PaymentStatus Status { get; private set; }

        public string? ExternalPaymentId { get; private set; }

        public DateTime PaidAt { get; private set; }

        public Subscription Subscription { get; private set; } = null!;
    }
}