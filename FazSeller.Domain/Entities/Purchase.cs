using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Purchase : EntityBase
    {
        private const decimal IgvRate = 0.18m;
        private readonly List<PurchaseItem> _items = new();

        public long CompanyId { get; private set; }
        public long SupplierId { get; private set; }
        public PurchaseDocumentType DocumentType { get; private set; }
        public string? DocumentNumber { get; private set; }
        public DateOnly PurchaseDate { get; private set; }
        public IgvMode IgvMode { get; private set; }
        public decimal Subtotal { get; private set; }   // suma de las líneas
        public decimal Discount { get; private set; }
        public decimal TaxableBase { get; private set; }
        public decimal Igv { get; private set; }
        public decimal Total { get; private set; }
        public string? Notes { get; private set; }
        public PurchaseStatus Status { get; private set; } = PurchaseStatus.Draft;
        public Supplier Supplier { get; private set; } = null!;
        public IReadOnlyCollection<PurchaseItem> Items => _items;

        private Purchase() { }

        public static Purchase Create(
            long companyId, long supplierId, PurchaseDocumentType documentType,
            string? documentNumber, DateOnly purchaseDate, IgvMode igvMode, string? notes = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (supplierId <= 0) throw new ArgumentException("El proveedor es inválido.");
            if (!Enum.IsDefined(documentType)) throw new ArgumentException("El tipo de documento es inválido.");
            if (purchaseDate == default) throw new ArgumentException("La fecha de compra es obligatoria.");
            if (!Enum.IsDefined(igvMode)) throw new ArgumentException("El tipo de IGV es inválido.");

            var requiresNumber = documentType is PurchaseDocumentType.Factura or PurchaseDocumentType.Boleta;

            if (requiresNumber && string.IsNullOrWhiteSpace(documentNumber))
                throw new ArgumentException("El número de documento es obligatorio.");

            return new Purchase
            {
                CompanyId = companyId,
                SupplierId = supplierId,
                DocumentType = documentType,
                DocumentNumber = string.IsNullOrWhiteSpace(documentNumber)
                    ? null
                    : documentNumber.Trim().ToUpperInvariant(),
                PurchaseDate = purchaseDate,
                IgvMode = igvMode,
                Notes = notes?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }

        public void AddItem(long productId, int quantity, decimal unitCost)
        {
            EnsureDraft();
            _items.Add(PurchaseItem.Create(productId, quantity, Round(unitCost)));
            Recalculate();
        }

        // Llamar después de agregar los productos
        public void ApplyDiscount(decimal discount)
        {
            EnsureDraft();
            if (discount < 0 || discount > Subtotal)
                throw new ArgumentException("El descuento es inválido.");

            Discount = Round(discount);
            Recalculate();
        }

        // Costo para inventario: lo realmente pagado por unidad (con IGV y descuento)
        public decimal GetInventoryUnitCost(PurchaseItem item) =>
            Subtotal == 0 ? 0 : Round(item.UnitCost * Total / Subtotal);

        public void MarkAsReceived()
        {
            if (Status != PurchaseStatus.Draft || _items.Count == 0)
                throw new InvalidOperationException("La compra no se puede recibir.");

            Status = PurchaseStatus.Received;
            UpdatedAt = DateTime.UtcNow;
        }

        private void Recalculate()
        {
            Subtotal = _items.Sum(i => i.Quantity * i.UnitCost);
            var net = Subtotal - Discount;

            switch (IgvMode)
            {
                case IgvMode.Included:
                    TaxableBase = Round(net / (1 + IgvRate));
                    Igv = net - TaxableBase;
                    break;
                case IgvMode.Added:
                    TaxableBase = net;
                    Igv = Round(net * IgvRate);
                    break;
                default: // Sin IGV
                    TaxableBase = net;
                    Igv = 0;
                    break;
            }

            Total = TaxableBase + Igv;
        }

        private void EnsureDraft()
        {
            if (Status != PurchaseStatus.Draft)
                throw new InvalidOperationException("Solo se puede editar un borrador.");
        }

        private static decimal Round(decimal value) =>
            Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}