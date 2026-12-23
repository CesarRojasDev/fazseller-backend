using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.Companies;
using FazSeller.Application.UseCases.Planes;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Subscriptions
{
    public class SubscriptionUseCases : ISubscriptionUseCases
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SubscriptionUseCases(
            ISubscriptionRepository subscriptionRepository,
            IPlanRepository planRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _subscriptionRepository = subscriptionRepository;
            _planRepository = planRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<SubscriptionResponse>> GetByCompanyAsync(long companyId, CancellationToken ct = default)
        {
            var subscriptions = await _subscriptionRepository.GetByCompanyIdAsync(companyId, ct);
            return subscriptions.OrderByDescending(s => s.StartDate).Select(MapToResponse).ToList();
        }

        public async Task<SubscriptionUsageResponse> GetUsageAsync(long companyId, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct)
                ?? throw new NotFoundException("No tienes una suscripción activa.");

            var used = await _productRepository.CountByCompanyIdAsync(companyId, ct);

            return new SubscriptionUsageResponse(
                subscription.Plan.Code,
                subscription.Plan.Name,
                used,
                subscription.Plan.MaxProducts,
                subscription.CurrentPeriodEnd);
        }

        public async Task<IReadOnlyList<SubscriptionResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var subscriptions = await _subscriptionRepository.GetAllAsync(ct);
            return subscriptions.Select(MapToResponse).ToList();
        }

        public async Task<SubscriptionResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
            => MapToResponse(await GetSubscriptionOrThrowAsync(id, companyId, ct));

        public async Task<SubscriptionResponse?> GetActiveByCompanyAsync(long companyId, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct);
            return subscription is null ? null : MapToResponse(subscription);
        }

        public async Task<SubscriptionResponse> CreateAsync(long companyId, CreateSubscriptionRequest request, CancellationToken ct = default)
        {
            var existingActive = await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct);
            if (existingActive is not null)
                throw new ConflictException($"La empresa con ID {companyId} ya tiene una suscripción activa.");

            var plan = await GetPlanOrThrowAsync(request.PlanId, ct);

            var subscription = Subscription.Create(companyId, plan, request.BillingCycle);

            _subscriptionRepository.Add(subscription);
            await _unitOfWork.SaveChangesAsync(ct);

            var created = await _subscriptionRepository.GetByIdAsync(subscription.Id, companyId, ct);
            return MapToResponse(created!);
        }

        public async Task<SubscriptionResponse> ChangePlanAsync(long id, long companyId, ChangeSubscriptionPlanRequest request, CancellationToken ct = default)
        {
            var subscription = await GetSubscriptionOrThrowAsync(id, companyId, ct);
            var plan = await GetPlanOrThrowAsync(request.PlanId, ct);

            subscription.ChangePlan(plan, request.BillingCycle);

            _subscriptionRepository.Update(subscription);
            await _unitOfWork.SaveChangesAsync(ct);

            var updated = await _subscriptionRepository.GetByIdAsync(id, companyId, ct);
            return MapToResponse(updated!);
        }

        public async Task CancelAsync(long id, long companyId, CancellationToken ct = default)
        {
            var subscription = await GetSubscriptionOrThrowAsync(id, companyId, ct);

            var free = await _planRepository.GetByCodeAsync("FREE", ct)
                ?? throw new NotFoundException("No existe el plan Free.");

            if (subscription.Plan.Id == free.Id)
                throw new ConflictException("Ya estás en el plan Free.");

            subscription.Cancel();
            _subscriptionRepository.Update(subscription);
            _subscriptionRepository.Add(Subscription.Create(companyId, free, subscription.BillingCycle));

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var subscription = await GetSubscriptionOrThrowAsync(id, companyId, ct);

            subscription.Activate();

            _subscriptionRepository.Update(subscription);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task<Subscription> GetSubscriptionOrThrowAsync(long id, long companyId, CancellationToken ct) =>
            await _subscriptionRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La suscripción con ID {id} no fue encontrada.");

        private async Task<Plan> GetPlanOrThrowAsync(long planId, CancellationToken ct) =>
            await _planRepository.GetByIdAsync(planId, ct)
                ?? throw new NotFoundException($"El plan con ID {planId} no fue encontrado.");

        private static SubscriptionResponse MapToResponse(Subscription s) => new(
            s.Id,
            s.StartDate,
            s.EndDate,
            s.BillingCycle,
            s.CurrentPeriodEnd,
            s.Status,
            CompanyUseCases.MapToResponse(s.Company),
            PlanUseCases.MapToResponse(s.Plan));
    }
}