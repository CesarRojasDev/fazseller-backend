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
        return plans.Select(MapToResponse).ToList();
    }

    public async Task<IReadOnlyList<PlanResponse>> GetAllActiveAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllActiveAsync(ct);
        return plans.Select(MapToResponse).ToList();
    }

    public async Task<PlanResponse> GetByIdAsync(long id, CancellationToken ct = default)
        => MapToResponse(await GetPlanOrThrowAsync(id, ct));

    public async Task<PlanResponse> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalized = Plan.NormalizeCode(code);

        var plan = await _planRepository.GetByCodeAsync(normalized, ct)
            ?? throw new NotFoundException($"El plan con código {normalized} no fue encontrado.");

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> CreateAsync(CreatePlanRequest request, CancellationToken ct = default)
    {
        var code = Plan.NormalizeCode(request.Code);

        if (await _planRepository.ExistsByCodeAsync(code, ct))
            throw new ConflictException($"Ya existe un plan con el código {code}.");

        var plan = Plan.Create(code, ToSpecification(request));

        _planRepository.Add(plan);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> UpdateAsync(long id, UpdatePlanRequest request, CancellationToken ct = default)
    {
        var plan = await GetPlanOrThrowAsync(id, ct);

        plan.Update(ToSpecification(request));

        _planRepository.Update(plan);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> DeactivateAsync(long id, CancellationToken ct = default)
    {
        var plan = await GetPlanOrThrowAsync(id, ct);

        plan.Deactivate();

        _planRepository.Update(plan);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    public async Task<PlanResponse> ActivateAsync(long id, CancellationToken ct = default)
    {
        var plan = await GetPlanOrThrowAsync(id, ct);

        plan.Activate();

        _planRepository.Update(plan);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(plan);
    }

    private async Task<Plan> GetPlanOrThrowAsync(long id, CancellationToken ct) =>
        await _planRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"El plan con ID {id} no fue encontrado.");

    private static PlanSpecification ToSpecification(CreatePlanRequest r) => new()
    {
        Name = r.Name,
        MonthlyPrice = r.MonthlyPrice,
        YearlyPrice = r.YearlyPrice,
        MaxProducts = r.MaxProducts,
        MaxProductsPerUpdate = r.MaxProductsPerUpdate,
        MaxPlatformAccounts = r.MaxPlatformAccounts,
        MaxUsers = r.MaxUsers,
        MaxExecutionsPerDay = r.MaxExecutionsPerDay,
        MaxCatalogsPerMonth = r.MaxCatalogsPerMonth,
        MaxSalesPerMonth = r.MaxSalesPerMonth,
        MaxProductsPerCatalog = r.MaxProductsPerCatalog,
        HasAutomaticSync = r.HasAutomaticSync,
        HasBulkGeneration = r.HasBulkGeneration,
        HasInvoicing = r.HasInvoicing,
        HasPrioritySupport = r.HasPrioritySupport,
        ExcelImport = r.ExcelImport,
        Templates = r.Templates,
        Customization = r.Customization
    };

    private static PlanSpecification ToSpecification(UpdatePlanRequest r) => new()
    {
        Name = r.Name,
        MonthlyPrice = r.MonthlyPrice,
        YearlyPrice = r.YearlyPrice,
        MaxProducts = r.MaxProducts,
        MaxProductsPerUpdate = r.MaxProductsPerUpdate,
        MaxPlatformAccounts = r.MaxPlatformAccounts,
        MaxUsers = r.MaxUsers,
        MaxExecutionsPerDay = r.MaxExecutionsPerDay,
        MaxCatalogsPerMonth = r.MaxCatalogsPerMonth,
        MaxSalesPerMonth = r.MaxSalesPerMonth,
        MaxProductsPerCatalog = r.MaxProductsPerCatalog,
        HasAutomaticSync = r.HasAutomaticSync,
        HasBulkGeneration = r.HasBulkGeneration,
        HasInvoicing = r.HasInvoicing,
        HasPrioritySupport = r.HasPrioritySupport,
        ExcelImport = r.ExcelImport,
        Templates = r.Templates,
        Customization = r.Customization
    };

    internal static PlanResponse MapToResponse(Plan p) => new(
        p.Id, p.Code, p.Name, p.MonthlyPrice, p.YearlyPrice,
        p.MaxProducts, p.MaxProductsPerUpdate, p.MaxPlatformAccounts, p.MaxUsers,
        p.MaxExecutionsPerDay, p.MaxCatalogsPerMonth, p.MaxSalesPerMonth,
        p.HasAutomaticSync, p.HasBulkGeneration, p.HasInvoicing, p.HasPrioritySupport,
        p.ExcelImport, p.Templates, p.Customization, p.IsActive,
        p.MaxProductsPerCatalog);
}