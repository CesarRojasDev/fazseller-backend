using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Companies;

public class CompanyUseCases : ICompanyUseCases
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompanyUseCases(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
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
        var company = await _companyRepository.GetByIdAsync(id, ct) ?? throw new NotFoundException(
            $"Empresa con ID {id} no fue encontrada.");
        
        return MapToResponse(company);
    }

    public async Task<CompanyResponse> CreateAsync(CreateCompanyRequest request, CancellationToken ct = default)
    {
        var exists = await _companyRepository
            .ExistsByRucAsync(request.Ruc, ct);

        if (exists)
            throw new ConflictException(
                $"Una empresa con el RUC {request.Ruc} ya existe.");

        var company = Company.Create(
            request.Name,
            request.Ruc,
            request.Phone,
            request.Email);

        _companyRepository.Add(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> UpdateAsync(long id, UpdateCompanyRequest request, CancellationToken ct = default)
    {
        var company = await _companyRepository
            .GetByIdAsync(id, ct);

        if (company is null)
            throw new NotFoundException(
                $"Empresa con ID {id} no fue encontrada.");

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
            request.Currency,
            request.LegalName);

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> DeactivateAsync(long id, CancellationToken ct = default)
    {
        var company = await _companyRepository
            .GetByIdAsync(id, ct);

        if (company is null)
            throw new NotFoundException(
                $"Empresa con ID {id} no fue encontrada.");

        company.Deactivate();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> ActivateAsync(long id, CancellationToken ct = default)
    {
        var company = await _companyRepository
            .GetByIdAsync(id, ct);

        if (company is null)
            throw new NotFoundException(
                $"Empresa con ID {id} no fue encontrada.");

        company.Activate();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(company);
    }

    public async Task<CompanyResponse> GetByRucAsync(string ruc, CancellationToken ct = default)
    {
        var company = await _companyRepository.GetByRucAsync(ruc, ct) ?? throw new NotFoundException(
            $"Empresa con RUC {ruc} no fue encontrada."); 
        
        return MapToResponse(company);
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
            company.IsActive);
    }
}