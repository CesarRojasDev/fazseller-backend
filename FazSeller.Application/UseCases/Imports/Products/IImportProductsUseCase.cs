
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Imports.Products
{
    public interface IImportProductsUseCase
    {
        Task<ImportProductsResponse> ExecuteAsync(ImportProductsRequest request, CancellationToken ct = default);
    }
}