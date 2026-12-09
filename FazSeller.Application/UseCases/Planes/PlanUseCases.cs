using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Planes;

public class PlanUseCases : IPlanUseCases
{
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlanUseCases(IPlanRepository planRepository, IUnitOfWork unitOfWork)
    {
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<PlanResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);

        return plans
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<IReadOnlyList<PlanResponse>> GetAllActiveAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllActiveAsync(ct);

        return plans
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<PlanResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Plan con el ID {id} no fue encontrado.");
        
        return MapToResponse(plan);
    }

    public async Task<PlanResponse> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByCodeAsync(code, ct) ?? throw new NotFoundException($"Plan con el código {code} no fue encontrado.");

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> CreateAsync(CreatePlanRequest request, CancellationToken ct = default)
    {
        var exists = await _planRepository.ExistsByCodeAsync(request.Code, ct);

        if (exists)
            throw new ConflictException(
                $"A plan with code {request.Code} already exists.");

        var plan = Plan.Create(
            request.Name,
            request.Code,
            request.Price,
            request.MaxPlatformAccounts,
            request.MaxProductsPerUpdate,
            request.MaxUsers,
            request.MaxProducts,
            request.MaxExecutionsPerDay,
            request.HasAutomaticSync,
            request.HasExcelImport);

        _planRepository.Add(plan);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> UpdateAsync(long id, UpdatePlanRequest request, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);

        if (plan is null)
            throw new NotFoundException($"Plan with ID {id} not found.");

        plan.Update(
            request.Name,
            request.Price,
            request.MaxPlatformAccounts,
            request.MaxProductsPerUpdate,
            request.MaxUsers,
            request.MaxProducts,
            request.MaxExecutionsPerDay,
            request.HasAutomaticSync,
            request.HasExcelImport);

        _planRepository.Update(plan);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> DeactivateAsync(long id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);

        if (plan is null)
            throw new NotFoundException($"Plan with ID {id} not found.");

        plan.Deactivate();

        _planRepository.Update(plan);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> ActivateAsync(long id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);

        if (plan is null)
            throw new NotFoundException($"Plan with ID {id} not found.");

        plan.Activate();

        _planRepository.Update(plan);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    internal static PlanResponse MapToResponse(Plan plan)
    {
        return new PlanResponse(
            plan.Id,
            plan.Name,
            plan.Code,
            plan.Price,
            plan.MaxPlatformAccounts,
            plan.MaxProductsPerUpdate,
            plan.MaxUsers,
            plan.MaxProducts,
            plan.MaxExecutionsPerDay,
            plan.HasAutomaticSync,
            plan.HasExcelImport,
            plan.IsActive);
    }
}