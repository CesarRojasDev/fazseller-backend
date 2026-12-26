using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Sales
{
    public interface ISaleUseCases
    {
        Task<PagedResponse<SaleResponse>> GetAllAsync(long companyId, SaleFilterRequest filter, CancellationToken ct = default);
        Task<SaleResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<SaleResponse> CreateAsync(long companyId, CreateSaleRequest request, CancellationToken ct = default);
        // Corrige la comisión y el costo fijo que cobró la plataforma
        Task<SaleResponse> AdjustPlatformFeesAsync(long id, long companyId, AdjustPlatformFeesRequest request, CancellationToken ct = default);
        Task<SaleResponse> CancelAsync(long id, long companyId, CancelSaleRequest request, CancellationToken ct = default);
    }
}