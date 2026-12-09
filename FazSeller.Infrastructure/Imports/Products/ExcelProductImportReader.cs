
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

            foreach (var row in worksheet.RowsUsed().Skip(1)) // Skip header
            {
                var sku = row.Cell(1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(sku))
                    continue;

                var name = row.Cell(2).GetString().Trim();
                var activeCell = row.Cell(3).GetString().Trim();

                bool isActive = true;
                if (!string.IsNullOrWhiteSpace(activeCell))
                {
                    isActive = activeCell.Equals("SI", StringComparison.OrdinalIgnoreCase)
                            || activeCell.Equals("TRUE", StringComparison.OrdinalIgnoreCase)
                            || activeCell == "1";
                }

                yield return new ProductImportRowDto(
                    RowNumber: row.RowNumber(),
                    Sku: sku,
                    Name: string.IsNullOrWhiteSpace(name) ? null : name,
                    IsActive: isActive
                );
            }
        }
    }
}