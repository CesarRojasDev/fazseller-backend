using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Una venta puede tener varios pagos (parte efectivo, parte tarjeta, etc.)
    public class SalePayment : EntityBase
    {
        public long SaleId { get; private set; }
        public PaymentMethod Method { get; private set; }
        public decimal Amount { get; private set; }      // monto recibido por este medio
        public string? Reference { get; private set; }   // N.º de operación (Yape/Plin) o voucher

        private SalePayment() { }

        internal static SalePayment Create(PaymentMethod method, decimal amount, string? reference)
        {
            if (!Enum.IsDefined(method))
                throw new ArgumentException("El medio de pago es inválido.");
            if (amount <= 0)
                throw new ArgumentException("El monto del pago debe ser mayor a cero.");

            return new SalePayment
            {
                Method = method,
                Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero),
                Reference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}