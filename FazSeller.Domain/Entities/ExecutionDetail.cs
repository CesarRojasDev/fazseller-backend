
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class ExecutionDetail : EntityBase
    {
        public long ExecutionId { get; private set; }
        public long ProductPlatformId { get; private set; }
        public decimal? PreviousPrice { get; private set; }
        public decimal? NewPrice { get; private set; }
        public int? PreviousStock { get; private set; }
        public int? NewStock { get; private set; }
        public ExecutionDetailStatus Status { get; private set; } = ExecutionDetailStatus.Pending;
        public string? ResponseCode { get; private set; }
        public string? Message { get; private set; }
        public Execution Execution { get; private set; } = null!;
        public ProductPlatform ProductPlatform { get; private set; } = null!;

        private ExecutionDetail() { }

        internal static ExecutionDetail PriceChanged(ProductPlatform listing, decimal? previousPrice) =>
            new()
            {
                ProductPlatform = listing,
                PreviousPrice = previousPrice,
                NewPrice = listing.CurrentPrice,
                Status = ExecutionDetailStatus.Updated
            };
    }
}