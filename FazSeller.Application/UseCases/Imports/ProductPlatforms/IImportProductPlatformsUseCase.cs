using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Imports.ProductPlatforms
{
    public interface IImportProductPlatformsUseCase
    {
        Task<ImportProductPlatformsResponse> ExecuteAsync(ImportProductPlatformsRequest request, CancellationToken ct = default);
    }
}