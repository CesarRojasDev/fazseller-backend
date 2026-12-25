using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Companies;

public class CompanyUseCases : ICompanyUseCases
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISkuRuleRepository _skuRuleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompanyUseCases(
        ICompanyRepository companyRepository,
        IUnitOfWork unitOfWork,
        ICategoryRepository categoryRepository,
        ISkuRuleRepository skuRuleRepository)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
        _categoryRepository = categoryRepository;
        _skuRuleRepository = skuRuleRepository;
    }

    public async Task<IReadOnlyList<CompanyResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var companies = await _companyRepository.GetAllAsync(ct);
        return companies
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<CompanyResponse> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);
        return MapToResponse(company);
    }

    public async Task<CompanyResponse> GetByRucAsync(string ruc, CancellationToken ct = default)
    {
        var company = await _companyRepository.GetByRucAsync(ruc, ct) ?? throw new NotFoundException(
            $"Empresa con RUC {ruc} no fue encontrada.");

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> CreateAsync(CreateCompanyRequest request, CancellationToken ct = default)
    {
        // No RUC here: a company can exist without fiscal data.
        var company = Company.Create(
            request.Name,
            request.Phone,
            request.Email);

        _companyRepository.Add(company);
        _categoryRepository.Add(Category.CreateDefault(company));
        _skuRuleRepository.Add(SkuRule.CreateDefault(company));

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> UpdateAsync(long id, UpdateCompanyRequest request, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);

        company.Update(
            request.Name,
            request.Phone,
            request.Email,
            request.Address,
            request.City,
            request.Country,
            request.LogoUrl,
            request.Website,
            request.TimeZone,
            request.Currency);

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> EnableInvoicingAsync(long id, EnableInvoicingRequest request, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);

        // Exclude the company itself so it can re-save its own RUC
        var exists = await _companyRepository.ExistsByRucAsync(request.Ruc, id, ct);

        if (exists)
            throw new ConflictException(
                $"Una empresa con el RUC {request.Ruc} ya existe.");

        company.EnableInvoicing(
            request.Ruc,
            request.LegalName,
            request.FiscalAddress,
            request.Ubigeo,
            request.TaxRegime);

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> VerifyFiscalDataAsync(long id, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);

        company.VerifyFiscalData();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> DisableInvoicingAsync(long id, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);

        company.DisableInvoicing();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> DeactivateAsync(long id, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);

        company.Deactivate();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> ActivateAsync(long id, CancellationToken ct = default)
    {
        var company = await GetCompanyOrThrowAsync(id, ct);

        company.Activate();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    private async Task<Company> GetCompanyOrThrowAsync(long id, CancellationToken ct)
    {
        return await _companyRepository.GetByIdAsync(id, ct) ?? throw new NotFoundException(
            $"Empresa con ID {id} no fue encontrada.");
    }

    internal static CompanyResponse MapToResponse(Company company)
    {
        return new CompanyResponse(
            company.Id,
            company.Name,
            company.Ruc,
            company.LegalName,
            company.Phone,
            company.Email,
            company.Address,
            company.City,
            company.Country,
            company.LogoUrl,
            company.Website,
            company.TimeZone,
            company.Currency,
            company.IsActive,
            company.FiscalAddress,
            company.Ubigeo,
            company.TaxRegime,
            company.FiscalStatus,
            company.CanInvoice);
    }
}