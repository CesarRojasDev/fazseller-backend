
using FazSeller.Domain.Enums;
using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Subscription : EntityBase
    {
        public long CompanyId { get; private set; }
        public long PlanId { get; private set; }

        public DateTime StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }

        public SubscriptionStatus Status { get; private set; }

        public Company Company { get; private set; } = null!;
        public Plan Plan { get; private set; } = null!;

        private Subscription() { }

        private Subscription(long companyId, long planId)
        {
            CompanyId = companyId;
            PlanId = planId;
            StartDate = DateTime.UtcNow;

            Status = SubscriptionStatus.Active;
        }

        public static Subscription Create(long companyId, long planId)
        {
            if (companyId <= 0)
                throw new ArgumentException("El CompanyId es inválido.");

            if (planId <= 0)
                throw new ArgumentException("El PlanId es inválido.");

            return new Subscription(companyId, planId);
        }

        public void ChangePlan(long planId)
        {
            PlanId = planId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            Status = SubscriptionStatus.Cancelled;
            EndDate = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            Status = SubscriptionStatus.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Expire()
        {
            Status = SubscriptionStatus.Expired;
            EndDate = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public bool IsActive() => Status == SubscriptionStatus.Active;
    }
}