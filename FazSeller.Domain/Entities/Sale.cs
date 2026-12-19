using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;
namespace FazSeller.Domain.Entities
{
    public class Sale : EntityBase
    {
        private readonly List<SaleItem> _items = new();

        public long CompanyId { get; private set; }
        public long? CustomerId { get; private set; }
        public long? PlatformId { get; private set; }        // canal de venta
        public string? ExternalOrderId { get; private set; } // pedido en la plataforma
        public SaleStatus Status { get; private set; } = SaleStatus.Draft;
        public decimal Total { get; private set; }
        public Customer? Customer { get; private set; }
        public IReadOnlyCollection<SaleItem> Items => _items;

        private Sale() { }

        public static Sale Create(long companyId, long? customerId = null,
            long? platformId = null, string? externalOrderId = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            return new Sale
            {
                CompanyId = companyId,
                CustomerId = customerId,
                PlatformId = platformId,
                ExternalOrderId = externalOrderId?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }

        public void AddItem(long productId, int quantity, decimal unitPrice)
        {
            if (Status != SaleStatus.Draft)
                throw new InvalidOperationException("Solo se puede editar un borrador.");

            _items.Add(SaleItem.Create(productId, quantity, unitPrice));
            Total = _items.Sum(i => i.Quantity * i.UnitPrice);
        }

        public void Confirm()
        {
            if (Status != SaleStatus.Draft || _items.Count == 0)
                throw new InvalidOperationException("La venta no se puede confirmar.");

            Status = SaleStatus.Confirmed;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status != SaleStatus.Confirmed)
                throw new InvalidOperationException("Solo se puede anular una venta confirmada.");

            Status = SaleStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}