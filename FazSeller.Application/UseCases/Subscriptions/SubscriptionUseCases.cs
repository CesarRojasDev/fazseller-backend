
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
        private readonly IUnitOfWork _unitOfWork;

        public SubscriptionUseCases(
            ISubscriptionRepository subscriptionRepository,
            IPlanRepository planRepository,
            IUnitOfWork unitOfWork)
        {
            _subscriptionRepository = subscriptionRepository;
            _planRepository = planRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<SubscriptionResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var subscriptions = await _subscriptionRepository.GetAllAsync(ct);
            return subscriptions.Select(MapToResponse).ToList();
        }

        public async Task<SubscriptionResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La suscripción con ID {id} no fue encontrada.");

            return MapToResponse(subscription);
        }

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

            var plan = await _planRepository.GetByIdAsync(request.PlanId, ct)
                ?? throw new NotFoundException($"El plan con ID {request.PlanId} no fue encontrado.");

            var subscription = Subscription.Create(companyId, request.PlanId);

            _subscriptionRepository.Add(subscription);
            await _unitOfWork.SaveChangesAsync(ct);

            var created = await _subscriptionRepository.GetByIdAsync(subscription.Id, companyId, ct);
            return MapToResponse(created!);
        }

        public async Task<SubscriptionResponse> ChangePlanAsync(long id, long companyId, ChangeSubscriptionPlanRequest request, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La suscripción con ID {id} no fue encontrada.");

            var plan = await _planRepository.GetByIdAsync(request.PlanId, ct)
                ?? throw new NotFoundException($"El plan con ID {request.PlanId} no fue encontrado.");

            subscription.ChangePlan(request.PlanId);

            _subscriptionRepository.Update(subscription);
            await _unitOfWork.SaveChangesAsync(ct);

            var updated = await _subscriptionRepository.GetByIdAsync(id, companyId, ct);
            return MapToResponse(updated!);
        }

        public async Task CancelAsync(long id, long companyId, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La suscripción con ID {id} no fue encontrada.");

            subscription.Cancel();

            _subscriptionRepository.Update(subscription);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        private static SubscriptionResponse MapToResponse(Subscription s)
        {
            return new SubscriptionResponse(
                s.Id,
                s.StartDate,
                s.EndDate,
                s.Status,
                CompanyUseCases.MapToResponse(s.Company),
                PlanUseCases.MapToResponse(s.Plan)
            );
        }

        public async Task ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(id, companyId, ct)
                    ?? throw new NotFoundException($"La suscripción con ID {id} no fue encontrada.");

            subscription.Activate();

            _subscriptionRepository.Update(subscription);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}