using FazSeller.Application.DTOs;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IExecutionRepository
    {
        // Últimos cambios de precio de una publicación, del más reciente al más antiguo
        Task<List<ListingPriceHistoryResponse>> GetPriceHistoryAsync(
            long productPlatformId, long companyId, CancellationToken ct = default);

        void Add(Execution execution);
    }
}
