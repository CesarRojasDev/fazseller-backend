
using ClosedXML.Excel;
using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;

namespace FazSeller.Infrastructure.Imports.Products
{
    public class ExcelProductImportReader : IExcelProductImportReader
    {
        public IEnumerable<ProductImportRowDto> Read(Stream fileStream)
        {
            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheets.First();

            // La columna D solo se lee si su encabezado es "Categoría", para no confundirla con otros datos
            var hasCategory = worksheet.Cell(1, 4).GetString().Trim()
                .StartsWith("Categor", StringComparison.OrdinalIgnoreCase);

            // Igual con la marca, en la columna E
            var hasBrand = worksheet.Cell(1, 5).GetString().Trim()
                .Equals("Marca", StringComparison.OrdinalIgnoreCase);

            foreach (var row in worksheet.RowsUsed().Skip(1)) // Skip header
            {
                var sku = row.Cell(1).GetString().Trim();
                var name = row.Cell(2).GetString().Trim();
                if (string.IsNullOrWhiteSpace(sku) && string.IsNullOrWhiteSpace(name))
                    continue;

                var activeCell = row.Cell(3).GetString().Trim();

                var category = hasCategory ? row.Cell(4).GetString().Trim() : null;
                var brand = hasBrand ? row.Cell(5).GetString().Trim() : null;

                bool isActive = true;
                if (!string.IsNullOrWhiteSpace(activeCell))
                {
                    isActive = activeCell.Equals("SI", StringComparison.OrdinalIgnoreCase)
                            || activeCell.Equals("TRUE", StringComparison.OrdinalIgnoreCase)
                            || activeCell == "1";
                }

                yield return new ProductImportRowDto(
                    RowNumber: row.RowNumber(),
                    Sku: string.IsNullOrWhiteSpace(sku) ? null : sku,
                    Name: string.IsNullOrWhiteSpace(name) ? null : name,
                    IsActive: isActive,
                    Category: string.IsNullOrWhiteSpace(category) ? null : category,
                    Brand: string.IsNullOrWhiteSpace(brand) ? null : brand
                );
            }
        }
    }
}