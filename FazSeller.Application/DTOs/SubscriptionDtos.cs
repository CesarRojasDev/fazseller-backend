using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record SubscriptionUsageResponse(
    string PlanCode,
    string PlanName,
    int ProductsUsed,
    int ProductLimit,
    DateTime? CurrentPeriodEnd);

    public record CreateSubscriptionRequest(
        long PlanId,
        BillingCycle BillingCycle = BillingCycle.Monthly);

    public record ChangeSubscriptionPlanRequest(
        long PlanId,
        BillingCycle BillingCycle = BillingCycle.Monthly);

    public record SubscriptionResponse(
        long Id,
        DateTime StartDate,
        DateTime? EndDate,
        BillingCycle BillingCycle,
        DateTime? CurrentPeriodEnd,
        SubscriptionStatus Status,
        CompanyResponse Company,
        PlanResponse Plan
    );
}