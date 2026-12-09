
using FazSeller.Application.DTOs;

namespace FazSeller.Application.Interfaces
{
    public interface IExcelProductPlatformImportReader
    {
        IEnumerable<ProductPlatformImportRowDto> Read(Stream fileStream);
    }
}