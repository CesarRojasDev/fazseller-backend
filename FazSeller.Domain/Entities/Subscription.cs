using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Subscription : EntityBase
    {
        public long CompanyId { get; private set; }
        public long PlanId { get; private set; }

        public DateTime StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }

        public BillingCycle BillingCycle { get; private set; } = BillingCycle.Monthly;

        // Paid-until date of the current period. Null for free plans (they never renew).
        public DateTime? CurrentPeriodEnd { get; private set; }

        public SubscriptionStatus Status { get; private set; }

        public Company Company { get; private set; } = null!;
        public Plan Plan { get; private set; } = null!;
        public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

        private Subscription() { }

        private Subscription(long companyId, long planId, BillingCycle cycle)
        {
            CompanyId = companyId;
            PlanId = planId;
            BillingCycle = cycle;
            StartDate = DateTime.UtcNow;

            Status = SubscriptionStatus.Active;
        }

        public static Subscription Create(long companyId, Plan plan, BillingCycle cycle = BillingCycle.Monthly)
        {
            if (companyId <= 0)
                throw new ArgumentException("El CompanyId es inválido.");

            if (plan is null)
                throw new ArgumentException("El plan es obligatorio.");

            if (!plan.IsActive)
                throw new InvalidOperationException("El plan no está disponible.");

            var now = DateTime.UtcNow;

            return new Subscription
            {
                CompanyId = companyId,
                Plan = plan,
                PlanId = plan.Id,
                BillingCycle = cycle,
                StartDate = now,
                CurrentPeriodEnd = plan.GetPrice(cycle) > 0 ? AddPeriod(now, cycle) : null,
                Status = SubscriptionStatus.Active
            };
        }

        /// <summary>
        /// Registration: both entities are new (or the plan is already tracked),
        /// so the keys are resolved by EF through the navigations on SaveChanges.
        /// </summary>
        public static Subscription Create(Company company, Plan plan, BillingCycle cycle = BillingCycle.Monthly)
        {
            if (company is null)
                throw new ArgumentException("La empresa es obligatoria.");

            if (plan is null)
                throw new ArgumentException("El plan es obligatorio.");

            var now = DateTime.UtcNow;

            return new Subscription
            {
                Company = company,
                Plan = plan,
                BillingCycle = cycle,
                StartDate = now,
                CurrentPeriodEnd = plan.GetPrice(cycle) > 0 ? AddPeriod(now, cycle) : null,
                Status = SubscriptionStatus.Active
            };
        }

        /// <summary>
        /// Call it only after the payment is confirmed (or when moving to a free plan).
        /// Does not prorate the current period.
        /// </summary>
        public void ChangePlan(Plan plan, BillingCycle cycle)
        {
            if (plan is null)
                throw new ArgumentException("El plan es obligatorio.");

            if (!plan.IsActive)
                throw new InvalidOperationException("El plan no está disponible.");

            var now = DateTime.UtcNow;

            Plan = plan;
            PlanId = plan.Id;
            BillingCycle = cycle;
            CurrentPeriodEnd = plan.GetPrice(cycle) > 0 ? AddPeriod(now, cycle) : null;
            Status = SubscriptionStatus.Active;
            EndDate = null;
            UpdatedAt = now;
        }

        /// <summary>
        /// Extends the paid period after a successful payment.
        /// </summary>
        public void RenewPeriod()
        {
            if (CurrentPeriodEnd is null)
                throw new InvalidOperationException("Un plan gratuito no se renueva.");

            var now = DateTime.UtcNow;
            var from = CurrentPeriodEnd.Value > now ? CurrentPeriodEnd.Value : now;

            CurrentPeriodEnd = AddPeriod(from, BillingCycle);
            Status = SubscriptionStatus.Active;
            EndDate = null;
            UpdatedAt = now;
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
            EndDate = null;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPastDue()
        {
            Status = SubscriptionStatus.PastDue;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Expire()
        {
            Status = SubscriptionStatus.Expired;
            EndDate = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public bool IsActive() => Status == SubscriptionStatus.Active;

        private static DateTime AddPeriod(DateTime from, BillingCycle cycle) =>
            cycle == BillingCycle.Yearly ? from.AddYears(1) : from.AddMonths(1);
    }
}