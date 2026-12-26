
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Execution : AuditableEntity
    {
        public long CompanyId { get; private set; }
        public long? PlatformAccountId { get; private set; }
        public ExecutionType Type { get; private set; } = ExecutionType.Update;
        public ExecutionStatus Status { get; private set; } = ExecutionStatus.Pending;
        public int TotalProducts { get; private set; }
        public int TotalSuccessful { get; private set; }
        public int TotalFailed { get; private set; }
        public int TotalUnchanged { get; private set; }
        public DateTime? StartedAt { get; private set; }
        public DateTime? FinishedAt { get; private set; }
        public string? Message { get; private set; }
        public Company Company { get; private set; } = null!;
        public PlatformAccount? PlatformAccount { get; private set; }
        public ICollection<ExecutionDetail> Details { get; private set; } = new List<ExecutionDetail>();
        private Execution() { }

        public static Execution Create(long companyId, long? platformAccountId, ExecutionType type)
        {
            return new Execution
            {
                CompanyId = companyId,
                PlatformAccountId = platformAccountId,
                Type = type,
                Status = ExecutionStatus.Pending
            };
        }

        // Deja registrado qué precios cambiaron, por qué y quién hizo el cambio
        public static Execution RecordPriceChanges(long companyId, long platformAccountId, string reason,
            IReadOnlyCollection<(ProductPlatform Listing, decimal? PreviousPrice)> changes)
        {
            var execution = Create(companyId, platformAccountId, ExecutionType.PriceChange);
            execution.Start();

            foreach (var (listing, previousPrice) in changes)
                execution.Details.Add(ExecutionDetail.PriceChanged(listing, previousPrice));

            execution.UpdateCounters(successful: changes.Count, failed: 0, unchanged: 0);
            execution.MarkAsCompleted();
            execution.Message = reason;
            return execution;
        }

        public void Start()
        {
            Status = ExecutionStatus.InProgress;
            StartedAt = DateTime.UtcNow;
        }

        public void MarkAsCompleted()
        {
            Status = ExecutionStatus.Completed;
            FinishedAt = DateTime.UtcNow;
        }

        public void MarkAsFailed(string message)
        {
            Status = ExecutionStatus.Failed;
            FinishedAt = DateTime.UtcNow;
            Message = message;
        }

        public void UpdateCounters(int successful, int failed, int unchanged)
        {
            TotalSuccessful = successful;
            TotalFailed = failed;
            TotalUnchanged = unchanged;
            TotalProducts = successful + failed + unchanged;
        }
    }
}