using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Purchases
{
    public interface IPurchaseUseCases
    {
        Task<PagedResponse<PurchaseResponse>> GetAllAsync(long companyId, PurchaseFilterRequest filter, CancellationToken ct = default);
        Task<PurchaseResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<PurchaseResponse> CreateAsDraftAsync(long companyId, CreatePurchaseRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> CreateAndReceiveAsync(long companyId, CreatePurchaseRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> ReceiveAsync(long id, long companyId, CancellationToken ct = default);
    }
}