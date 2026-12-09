
using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreateSubscriptionRequest(long CompanyId, long PlanId, DateTime? StartDate);

    public record ChangeSubscriptionPlanRequest(long PlanId);

    public record SubscriptionResponse(
        long Id,
        DateTime StartDate,
        DateTime? EndDate,
        SubscriptionStatus Status,
        CompanyResponse Company,
        PlanResponse Plan
    );
}