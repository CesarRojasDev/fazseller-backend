

using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Companies
{
    public interface ICompanyUseCases
    {
        Task<IReadOnlyList<CompanyResponse>> GetAllAsync(CancellationToken ct = default);

        Task<CompanyResponse> GetByIdAsync(long id, CancellationToken ct = default);
        Task<CompanyResponse> GetByRucAsync(string ruc, CancellationToken ct = default);
        Task<CompanyResponse> CreateAsync(CreateCompanyRequest request, CancellationToken ct = default);

        Task<CompanyResponse> UpdateAsync(long id, UpdateCompanyRequest request, CancellationToken ct = default);

        Task<CompanyResponse> EnableInvoicingAsync(long id, EnableInvoicingRequest request, CancellationToken ct = default);
        Task<CompanyResponse> VerifyFiscalDataAsync(long id, CancellationToken ct = default);
        Task<CompanyResponse> DisableInvoicingAsync(long id, CancellationToken ct = default);

        Task<CompanyResponse> DeactivateAsync(long id, CancellationToken ct = default);
        Task<CompanyResponse> ActivateAsync(long id, CancellationToken ct = default);
    }
}