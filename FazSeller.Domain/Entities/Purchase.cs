using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Purchase : AuditableEntity
    {
        private const decimal IgvRate = 0.18m;
        private readonly List<PurchaseItem> _items = new();
        private readonly List<PurchasePayment> _payments = new();

        public string Code => $"OC-{Id:D6}";  // código de la compra, no se guarda en la BD
        public long CompanyId { get; private set; }
        public long SupplierId { get; private set; }
        public long WarehouseId { get; private set; }
        public PurchaseDocumentType DocumentType { get; private set; }
        public string? DocumentNumber { get; private set; }
        public DateOnly PurchaseDate { get; private set; }
        public DateOnly? ExpectedDeliveryDate { get; private set; } // fecha estimada de llegada
        public string? Carrier { get; private set; }      // agencia: Shalom, Olva, etc.
        public string? TrackingCode { get; private set; } // guía o número de envío
        public IgvMode IgvMode { get; private set; }
        public decimal Subtotal { get; private set; }     // suma de las líneas
        public decimal Discount { get; private set; }
        public decimal DeliveryCost { get; private set; } // envío cobrado por el proveedor (0 = no cobra)
        public decimal TaxableBase { get; private set; }
        public decimal Igv { get; private set; }
        public decimal Total { get; private set; }
        public string? Notes { get; private set; }
        public PurchaseStatus Status { get; private set; } = PurchaseStatus.Draft;
        public long? ReceivedByUserId { get; private set; }
        public DateTime? ReceivedAt { get; private set; }  // llegada real
        public long? CancelledByUserId { get; private set; }
        public DateTime? CancelledAt { get; private set; }
        public decimal PaidAmount => _payments.Sum(p => p.Amount);
        public decimal Balance => Total - PaidAmount;
        public Supplier Supplier { get; private set; } = null!;

        public IReadOnlyCollection<PurchaseItem> Items => _items;
        public IReadOnlyCollection<PurchasePayment> Payments => _payments;
        private Purchase() { }

        public static Purchase Create(
            long companyId, long supplierId, long warehouseId,
            PurchaseDocumentType documentType, string? documentNumber,
            DateOnly purchaseDate, IgvMode igvMode,
            DateOnly? expectedDeliveryDate = null, string? notes = null,
            string? carrier = null, string? trackingCode = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (supplierId <= 0) throw new ArgumentException("El proveedor es inválido.");
            if (warehouseId <= 0) throw new ArgumentException("El almacén es inválido.");
            if (!Enum.IsDefined(documentType)) throw new ArgumentException("El tipo de documento es inválido.");
            if (purchaseDate == default) throw new ArgumentException("La fecha de compra es obligatoria.");
            if (!Enum.IsDefined(igvMode)) throw new ArgumentException("El tipo de IGV es inválido.");

            var purchase = new Purchase
            {
                CompanyId = companyId,
                SupplierId = supplierId,
                WarehouseId = warehouseId,
                DocumentType = documentType,
                DocumentNumber = Normalize(documentNumber),
                PurchaseDate = purchaseDate,
                IgvMode = igvMode,
                Notes = notes?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            purchase.SetShippingInfo(expectedDeliveryDate, carrier, trackingCode);
            return purchase;
        }

        // Datos del envío: se pueden cambiar mientras no se reciba, aunque haya pagos
        public void SetShippingInfo(DateOnly? expectedDeliveryDate, string? carrier, string? trackingCode)
        {
            EnsurePending();
            if (expectedDeliveryDate < PurchaseDate)
                throw new ArgumentException("La fecha de llegada no puede ser anterior a la compra.");

            ExpectedDeliveryDate = expectedDeliveryDate;
            Carrier = string.IsNullOrWhiteSpace(carrier) ? null : carrier.Trim();
            TrackingCode = Normalize(trackingCode);
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddItem(long productId, int quantity, decimal unitCost)
        {
            EnsureDraft();
            if (_items.Any(i => i.ProductId == productId))
                throw new InvalidOperationException("El producto ya está en la compra.");

            _items.Add(PurchaseItem.Create(productId, quantity, Round(unitCost)));
            Recalculate();
        }

        public void RemoveItem(long productId)
        {
            EnsureDraft();
            if (_items.RemoveAll(i => i.ProductId == productId) == 0)
                throw new InvalidOperationException("El producto no está en la compra.");

            Recalculate();
        }

        public void SetDeliveryCost(decimal cost)
        {
            EnsureDraft();
            if (cost < 0)
                throw new ArgumentException("El costo de envío es inválido.");

            DeliveryCost = Round(cost);
            Recalculate();
        }

        // Llamar después de agregar los productos
        public void ApplyDiscount(decimal discount)
        {
            EnsureDraft();
            discount = Round(discount);
            if (discount < 0 || discount > Subtotal)
                throw new ArgumentException("El descuento es inválido.");

            Discount = discount;
            Recalculate();
        }

        public void AddPayment(PaymentMethod method, decimal amount, DateOnly paymentDate, string? operationNumber = null)
        {
            if (Status == PurchaseStatus.Cancelled)
                throw new InvalidOperationException("No se puede pagar una compra anulada.");
            if (_items.Count == 0)
                throw new InvalidOperationException("Agrega productos antes de registrar pagos.");

            amount = Round(amount);
            if (amount <= 0 || amount > Balance)
                throw new ArgumentException("El monto supera el saldo o no es válido.");

            _payments.Add(PurchasePayment.Create(method, amount, paymentDate, operationNumber));
            UpdatedAt = DateTime.UtcNow;
        }

        // Para corregir un pago mal registrado mientras la compra es borrador
        public void RemovePayment(PurchasePayment payment)
        {
            EnsurePending();
            if (!_payments.Remove(payment))
                throw new InvalidOperationException("El pago no pertenece a esta compra.");

            UpdatedAt = DateTime.UtcNow;
        }

        // La factura puede llegar junto con la mercadería
        public void SetDocumentNumber(string documentNumber)
        {
            EnsurePending();
            DocumentNumber = Normalize(documentNumber)
                ?? throw new ArgumentException("El número de documento es obligatorio.");
            UpdatedAt = DateTime.UtcNow;
        }

        // Comprado al proveedor, pero la mercadería todavía no llega
        public void MarkAsOrdered()
        {
            if (Status != PurchaseStatus.Draft || _items.Count == 0)
                throw new InvalidOperationException("La compra no se puede pedir.");

            Status = PurchaseStatus.Ordered;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsReceived(long userId)
        {
            if (userId <= 0) throw new ArgumentException("El usuario es inválido.");
            EnsurePending();
            if (_items.Count == 0)
                throw new InvalidOperationException("La compra no tiene productos.");

            var requiresNumber = DocumentType is PurchaseDocumentType.Factura or PurchaseDocumentType.Boleta;
            if (requiresNumber && DocumentNumber is null)
                throw new ArgumentException("El número de documento es obligatorio para recibir.");

            Status = PurchaseStatus.Received;
            ReceivedByUserId = userId;
            ReceivedAt = UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel(long userId)
        {
            if (userId <= 0) throw new ArgumentException("El usuario es inválido.");
            EnsurePending();
            if (_payments.Count > 0)
                throw new InvalidOperationException("La compra tiene pagos registrados.");

            Status = PurchaseStatus.Cancelled;
            CancelledByUserId = userId;
            CancelledAt = UpdatedAt = DateTime.UtcNow;
        }

        // Costo para inventario, con descuento y envío repartidos según el valor de cada línea.
        // hasTaxCredit = true: el IGV se usa como crédito fiscal, así que no es costo.
        public decimal GetInventoryUnitCost(PurchaseItem item, bool hasTaxCredit)
        {
            if (Subtotal == 0) return 0;

            var cost = hasTaxCredit ? TaxableBase : Total;
            return Math.Round(item.UnitCost * cost / Subtotal, 6, MidpointRounding.AwayFromZero);
        }

        private void Recalculate()
        {
            Subtotal = _items.Sum(i => i.Quantity * i.UnitCost);
            Discount = Math.Min(Discount, Subtotal); // por si se quitó un producto
            var net = Subtotal - Discount + DeliveryCost;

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
            UpdatedAt = DateTime.UtcNow;
        }

        private void EnsureDraft()
        {
            if (Status != PurchaseStatus.Draft)
                throw new InvalidOperationException("Solo se puede editar un borrador.");
            if (_payments.Count > 0)
                throw new InvalidOperationException("No se puede editar una compra con pagos.");
        }

        private void EnsurePending()
        {
            if (Status is not (PurchaseStatus.Draft or PurchaseStatus.Ordered))
                throw new InvalidOperationException("La compra ya fue recibida o anulada.");
        }

        private static string? Normalize(string? number) =>
            string.IsNullOrWhiteSpace(number) ? null : number.Trim().ToUpperInvariant();

        private static decimal Round(decimal value) =>
            Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}