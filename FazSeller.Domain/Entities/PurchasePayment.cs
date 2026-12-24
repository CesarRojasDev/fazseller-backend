using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class PurchasePayment : AuditableEntity
    {
        public long PurchaseId { get; private set; }
        public PaymentMethod Method { get; private set; }
        public decimal Amount { get; private set; }
        public DateOnly PaymentDate { get; private set; }
        public string? OperationNumber { get; private set; }

        private PurchasePayment() { }

        internal static PurchasePayment Create(
            PaymentMethod method, decimal amount, DateOnly paymentDate, string? operationNumber)
        {
            if (!Enum.IsDefined(method)) throw new ArgumentException("El medio de pago es inválido.");
            if (amount <= 0) throw new ArgumentException("El monto es inválido.");
            if (paymentDate == default) throw new ArgumentException("La fecha de pago es obligatoria.");

            return new PurchasePayment
            {
                Method = method,
                Amount = amount,
                PaymentDate = paymentDate,
                OperationNumber = operationNumber?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}