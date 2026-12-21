using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;
using System.Text.RegularExpressions;

namespace FazSeller.Domain.Entities
{
    public class SaleDocument : EntityBase
    {
        private const decimal IgvRate = 0.18m;
        private const decimal DniRequiredFrom = 700m; // boletas desde S/ 700 exigen DNI

        public long CompanyId { get; private set; }
        public long SaleId { get; private set; }
        public SaleDocumentType Type { get; private set; }
        public string Series { get; private set; } = null!;
        public int Correlative { get; private set; }
        public string DocumentNumber { get; private set; } = null!;   // B001-00000042
        public string? CustomerDocumentNumber { get; private set; }   // DNI o RUC
        public DateTime IssuedAt { get; private set; }
        public decimal TaxableBase { get; private set; }
        public decimal Igv { get; private set; }
        public decimal Total { get; private set; }
        public SaleDocumentStatus Status { get; private set; } = SaleDocumentStatus.Issued;

        // Solo para notas de crédito/débito
        public long? ReferenceDocumentId { get; private set; }
        public string? Reason { get; private set; }

        public bool IsNote => Type is SaleDocumentType.NotaCredito or SaleDocumentType.NotaDebito;

        private SaleDocument() { }

        // Boleta, Factura o Nota de venta por el total de la venta
        internal static SaleDocument Issue(
            Sale sale, SaleDocumentType type, int correlative, string? customerDocumentNumber)
        {
            if (type is not (SaleDocumentType.Boleta or SaleDocumentType.Factura or SaleDocumentType.NotaVenta))
                throw new ArgumentException("El tipo de comprobante es inválido para una venta.");

            var doc = Clean(customerDocumentNumber);

            if (type == SaleDocumentType.Factura && (doc is null || !Regex.IsMatch(doc, @"^\d{11}$")))
                throw new ArgumentException("Para factura ingresa un RUC válido de 11 dígitos.");

            if (type == SaleDocumentType.Boleta)
            {
                if (doc is not null && !Regex.IsMatch(doc, @"^\d{8}$"))
                    throw new ArgumentException("El DNI debe tener 8 dígitos.");

                if (sale.Total >= DniRequiredFrom && doc is null)
                    throw new ArgumentException($"Las boletas desde S/ {DniRequiredFrom:0} requieren el DNI del cliente.");
            }

            return Build(sale, type, SeriesFor(type), correlative, doc, sale.Total, null, null);
        }

        // Nota de crédito o débito contra un comprobante existente
        internal static SaleDocument IssueNote(
            Sale sale, SaleDocumentType type, SaleDocument reference,
            int correlative, decimal total, string reason)
        {
            if (type is not (SaleDocumentType.NotaCredito or SaleDocumentType.NotaDebito))
                throw new ArgumentException("El tipo de nota es inválido.");

            if (reference.Type is not (SaleDocumentType.Boleta or SaleDocumentType.Factura))
                throw new InvalidOperationException("Solo se pueden emitir notas sobre boletas o facturas.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("El motivo de la nota es obligatorio.");

            if (total <= 0)
                throw new ArgumentException("El monto de la nota debe ser mayor a cero.");

            // La serie de la nota empieza con la letra del comprobante que modifica (B o F)
            var series = SeriesFor(type, reference.Type);

            return Build(sale, type, series, correlative, reference.CustomerDocumentNumber,
                total, reference.Id, reason.Trim());
        }

        // Anula el comprobante (p. ej. cuando una nota de crédito lo cubre completo)
        internal void Void()
        {
            if (Status == SaleDocumentStatus.Voided)
                throw new InvalidOperationException("El comprobante ya está anulado.");

            Status = SaleDocumentStatus.Voided;
            UpdatedAt = DateTime.UtcNow;
        }

        public static string SeriesFor(SaleDocumentType type, SaleDocumentType? referenceType = null)
        {
            var prefix = referenceType == SaleDocumentType.Factura ? "F" : "B";

            return type switch
            {
                SaleDocumentType.Boleta => "B001",
                SaleDocumentType.Factura => "F001",
                SaleDocumentType.NotaVenta => "NV01",
                SaleDocumentType.NotaCredito => $"{prefix}C01",
                SaleDocumentType.NotaDebito => $"{prefix}D01",
                _ => throw new ArgumentException("El tipo de comprobante es inválido.")
            };
        }

        private static SaleDocument Build(
            Sale sale, SaleDocumentType type, string series, int correlative,
            string? customerDocumentNumber, decimal total, long? referenceId, string? reason)
        {
            if (correlative <= 0) throw new ArgumentException("El correlativo es inválido.");

            total = Round(total);

            // Nota de venta: sin valor fiscal, no desglosa IGV
            var taxable = type == SaleDocumentType.NotaVenta ? total : Round(total / (1 + IgvRate));
            var igv = total - taxable;

            return new SaleDocument
            {
                CompanyId = sale.CompanyId,
                SaleId = sale.Id,
                Type = type,
                Series = series,
                Correlative = correlative,
                DocumentNumber = $"{series}-{correlative:D8}",
                CustomerDocumentNumber = customerDocumentNumber,
                IssuedAt = DateTime.UtcNow,
                TaxableBase = taxable,
                Igv = igv,
                Total = total,
                ReferenceDocumentId = referenceId,
                Reason = reason,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static decimal Round(decimal value) =>
            Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}