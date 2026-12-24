using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Purchases
{
    public interface IPurchaseUseCases
    {
        Task<PurchaseResponse> UpdateShippingAsync(long id, long companyId, UpdateShippingRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> CreateAsOrderedAsync(long companyId, CreatePurchaseRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> OrderAsync(long id, long companyId, CancellationToken ct = default);
        Task<PurchaseResponse> ReceiveAsync(long id, long companyId, ReceivePurchaseRequest? request = null, CancellationToken ct = default);
        Task<PagedResponse<PurchaseResponse>> GetAllAsync(long companyId, PurchaseFilterRequest filter, CancellationToken ct = default);
        Task<PurchaseResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<PurchaseResponse> CreateAsDraftAsync(long companyId, CreatePurchaseRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> CreateAndReceiveAsync(long companyId, CreatePurchaseRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> AddPaymentAsync(long id, long companyId, PurchasePaymentRequest request, CancellationToken ct = default);
        Task<PurchaseResponse> CancelAsync(long id, long companyId, CancellationToken ct = default);
    }
}