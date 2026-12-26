
using ClosedXML.Excel;
using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using System.Globalization;

namespace FazSeller.Infrastructure.Imports.ProductPlatforms
{
    public class ExcelProductPlatformImportReader : IExcelProductPlatformImportReader
    {
        public IEnumerable<ProductPlatformImportRowDto> Read(Stream fileStream)
        {
            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheets.First();

            foreach (var row in worksheet.RowsUsed().Skip(1)) // Skip header
            {
                var sku = row.Cell(1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(sku))
                    continue;

                var platformSku = row.Cell(2).GetString().Trim();

                var listingUrl = row.Cell(6).GetString().Trim();

                var errors = new List<string>();
                var price = ReadDecimal(row.Cell(3), "Precio", errors);
                var stockLimit = ReadInt(row.Cell(4), "Tope de stock", errors);
                var isActive = ReadBool(row.Cell(5), "Activo", errors);

                yield return new ProductPlatformImportRowDto(
                    RowNumber: row.RowNumber(),
                    Sku: sku,
                    PlatformSku: string.IsNullOrWhiteSpace(platformSku) ? null : platformSku,
                    Price: price,
                    StockLimit: stockLimit,
                    IsActive: isActive,
                    ListingUrl: string.IsNullOrWhiteSpace(listingUrl) ? null : listingUrl,
                    ParseError: errors.Count == 0 ? null : string.Join(" ", errors)
                );
            }
        }

        private static decimal? ReadDecimal(IXLCell cell, string label, List<string> errors)
        {
            if (cell.IsEmpty())
                return null;

            if (cell.DataType == XLDataType.Number)
                return (decimal)cell.GetDouble();

            var text = cell.GetString().Trim();
            if (text.Length == 0)
                return null;

            // Solo punto decimal: aceptar "12,50" como texto sería ambiguo con "1,250".
            if (decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var value))
                return value;

            errors.Add($"{label} inválido: '{text}' (usa punto como separador decimal).");
            return null;
        }

        private static int? ReadInt(IXLCell cell, string label, List<string> errors)
        {
            if (cell.IsEmpty())
                return null;

            if (cell.DataType == XLDataType.Number)
            {
                var number = cell.GetDouble();
                if (number == Math.Floor(number) && number >= int.MinValue && number <= int.MaxValue)
                    return (int)number;

                errors.Add($"{label} inválido: '{number}' (debe ser un número entero).");
                return null;
            }

            var text = cell.GetString().Trim();
            if (text.Length == 0)
                return null;

            if (int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
                return value;

            errors.Add($"{label} inválido: '{text}' (debe ser un número entero).");
            return null;
        }

        private static bool? ReadBool(IXLCell cell, string label, List<string> errors)
        {
            var text = cell.GetString().Trim();
            if (text.Length == 0)
                return null;

            if (text.Equals("SI", StringComparison.OrdinalIgnoreCase)
                || text.Equals("SÍ", StringComparison.OrdinalIgnoreCase)
                || text.Equals("TRUE", StringComparison.OrdinalIgnoreCase)
                || text == "1")
                return true;

            if (text.Equals("NO", StringComparison.OrdinalIgnoreCase)
                || text.Equals("FALSE", StringComparison.OrdinalIgnoreCase)
                || text == "0")
                return false;

            errors.Add($"{label} inválido: '{text}' (usa SI o NO).");
            return null;
        }
    }
}