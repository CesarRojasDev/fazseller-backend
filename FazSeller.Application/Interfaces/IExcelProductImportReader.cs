
using FazSeller.Application.DTOs;

namespace FazSeller.Application.Interfaces
{
    public interface IExcelProductImportReader
    {
        IEnumerable<ProductImportRowDto> Read(Stream fileStream);
    }
}