using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Historial de PDF generados. También es la base del límite mensual del plan,
    // por eso se conserva aunque se elimine el catálogo.
    public class CatalogGeneration : EntityBase
    {
        public long CompanyId { get; private set; }
        public long? CatalogId { get; private set; }
        public string CatalogName { get; private set; } = string.Empty;
        public string TemplateCode { get; private set; } = string.Empty;
        public int ProductCount { get; private set; }
        public long RequestedByUserId { get; private set; }
        public CatalogGenerationStatus Status { get; private set; } = CatalogGenerationStatus.InProgress;
        public DateTime? FinishedAt { get; private set; }
        public string? Error { get; private set; }

        public Company Company { get; private set; } = null!;
        public Catalog? Catalog { get; private set; }

        private CatalogGeneration() { }

        public static CatalogGeneration Start(Catalog catalog, int productCount, long userId) => new()
        {
            CompanyId = catalog.CompanyId,
            CatalogId = catalog.Id,
            CatalogName = catalog.Name,
            TemplateCode = catalog.TemplateCode,
            ProductCount = productCount,
            RequestedByUserId = userId
        };

        public void Complete() => Finish(CatalogGenerationStatus.Completed);

        public void Fail(string error)
        {
            Finish(CatalogGenerationStatus.Failed);
            Error = error.Length > 500 ? error[..500] : error;
        }

        private void Finish(CatalogGenerationStatus status)
        {
            Status = status;
            FinishedAt = DateTime.UtcNow;
            UpdatedAt = FinishedAt;
        }
    }
}
