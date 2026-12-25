using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Hecho comercial: qué se vendió, a quién, cuánto y cómo se pagó.
    // Los comprobantes fiscales viven en SaleDocument (1 venta -> N comprobantes).
    public class Sale : AuditableEntity
    {
        private readonly List<SaleItem> _items = new();
        private readonly List<SalePayment> _payments = new();
        private readonly List<SaleDocument> _documents = new();

        public string Code => $"VTA-{Id:D6}";  // código de la compra, no se guarda en la BD
        public long CompanyId { get; private set; }
        public long WarehouseId { get; private set; }      // de dónde sale la mercadería
        public long? CustomerId { get; private set; }       // null = Cliente general
        public long? ParentSaleId { get; private set; }     // venta original (cambios de producto)
        public long? CashSessionId { get; private set; }    // sesión de caja (módulo futuro)
        public DateTime SoldAt { get; private set; }
        public decimal Subtotal { get; private set; }       // suma de líneas (incluye IGV)
        public decimal Discount { get; private set; }
        public decimal Total { get; private set; }
        public decimal AmountPaid { get; private set; }     // suma de pagos recibidos
        public decimal ChangeGiven { get; private set; }    // vuelto (solo sale del efectivo)
        public string? Notes { get; private set; }
        public long? CancelledByUserId { get; private set; }
        public DateTime? CancelledAt { get; private set; }
        public string? CancelReason { get; private set; }
        public SaleStatus Status { get; private set; } = SaleStatus.Draft;
        public IReadOnlyCollection<SaleItem> Items => _items;
        public IReadOnlyCollection<SalePayment> Payments => _payments;
        public IReadOnlyCollection<SaleDocument> Documents => _documents;

        private Sale() { }

        public static Sale Create(
            long companyId,
            long warehouseId,
            long? customerId,
            long? parentSaleId = null,
            string? notes = null,
            long? cashSessionId = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (warehouseId <= 0) throw new ArgumentException("El almacén es inválido.");
            if (customerId is <= 0) throw new ArgumentException("El cliente es inválido.");
            if (parentSaleId is <= 0) throw new ArgumentException("La venta de origen es inválida.");

            return new Sale
            {
                CompanyId = companyId,
                WarehouseId = warehouseId,
                CustomerId = customerId,
                ParentSaleId = parentSaleId,
                CashSessionId = cashSessionId,
                SoldAt = DateTime.UtcNow,
                Notes = notes?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }

        public void AddItem(long productId, int quantity, decimal unitPrice)
        {
            EnsureDraft();
            _items.Add(SaleItem.Create(productId, quantity, Round(unitPrice)));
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

        public void AddPayment(PaymentMethod method, decimal amount, string? reference = null)
        {
            EnsureDraft();
            _payments.Add(SalePayment.Create(method, amount, reference));
        }

        // Llamar al final: valida productos y pagos, y cierra la venta
        public void Complete()
        {
            EnsureDraft();

            if (_items.Count == 0)
                throw new InvalidOperationException("La venta no tiene productos.");

            if (_payments.Count == 0)
                throw new InvalidOperationException("La venta no tiene pagos.");

            var paid = _payments.Sum(p => p.Amount);
            if (paid < Total)
                throw new ArgumentException("Los pagos no cubren el total de la venta.");

            var change = Round(paid - Total);
            var cashReceived = _payments.Where(p => p.Method == PaymentMethod.Cash).Sum(p => p.Amount);

            // Tarjeta y Yape/Plin son montos exactos: el vuelto solo sale del efectivo
            if (change > cashReceived)
                throw new ArgumentException("El vuelto no puede ser mayor a lo recibido en efectivo.");

            AmountPaid = Round(paid);
            ChangeGiven = change;
            Status = SaleStatus.Completed;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId, string reason)
        {
            if (Status != SaleStatus.Completed)
                throw new InvalidOperationException("Solo se puede anular una venta completada.");
            if (userId <= 0)
                throw new ArgumentException("El usuario es inválido.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Debes indicar el motivo de anulación.");
            if (_documents.Any(d => !d.IsNote
                                 && d.Type != SaleDocumentType.NotaVenta
                                 && d.Status == SaleDocumentStatus.Issued))
                throw new InvalidOperationException(
                    "Emite la nota de crédito por el total del comprobante antes de anular la venta.");

            foreach (var d in _documents.Where(d => d.Type == SaleDocumentType.NotaVenta
                                                 && d.Status == SaleDocumentStatus.Issued))
                d.Void();

            Status = SaleStatus.Cancelled;
            CancelledByUserId = userId;
            CancelReason = reason.Trim();
            CancelledAt = UpdatedAt = DateTime.UtcNow;
        }

        // Boleta, factura o nota de venta por el total de la venta
        public SaleDocument IssueDocument(SaleDocumentType type, int correlative, string? customerDocumentNumber)
        {
            if (Status != SaleStatus.Completed)
                throw new InvalidOperationException("Solo se puede emitir comprobante de una venta completada.");

            if (_documents.Any(d => !d.IsNote && d.Status == SaleDocumentStatus.Issued))
                throw new InvalidOperationException("La venta ya tiene un comprobante vigente.");

            var document = SaleDocument.Issue(this, type, correlative, customerDocumentNumber);
            _documents.Add(document);
            return document;
        }

        // Nota de crédito o débito sobre un comprobante de esta venta
        public SaleDocument IssueNote(
            SaleDocumentType type, SaleDocument reference, int correlative, decimal total, string reason)
        {
            if (Status == SaleStatus.Draft)
                throw new InvalidOperationException("La venta aún no está completada.");

            if (!_documents.Contains(reference))
                throw new InvalidOperationException("El comprobante no pertenece a esta venta.");

            if (reference.Status != SaleDocumentStatus.Issued)
                throw new InvalidOperationException("El comprobante de referencia está anulado.");

            var credited = _documents
                .Where(d => d.Type == SaleDocumentType.NotaCredito
                         && d.ReferenceDocumentId == reference.Id
                         && d.Status == SaleDocumentStatus.Issued)
                .Sum(d => d.Total);

            if (type == SaleDocumentType.NotaCredito && credited + Round(total) > reference.Total)
                throw new ArgumentException("Las notas de crédito superan el total del comprobante.");

            var note = SaleDocument.IssueNote(this, type, reference, correlative, total, reason);
            _documents.Add(note);

            // Si las notas de crédito cubren todo el comprobante, queda anulado
            if (type == SaleDocumentType.NotaCredito && credited + note.Total == reference.Total)
                reference.Void();

            return note;
        }

        private void Recalculate()
        {
            Subtotal = _items.Sum(i => i.LineTotal);
            Total = Round(Subtotal - Discount);
        }

        private void EnsureDraft()
        {
            if (Status != SaleStatus.Draft)
                throw new InvalidOperationException("Solo se puede editar una venta en borrador.");
        }

        private static decimal Round(decimal value) =>
            Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}