using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Imports.ProductPlatforms;
using FazSeller.Application.UseCases.ProductsPlaform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductPlatformController : ControllerBase
    {
        private readonly IProductPlatformUseCases _productPlatformUseCases;
        private readonly ICurrentUserService _currentUser;
        private readonly IImportProductPlatformsUseCase _importProductPlatformsUseCase;

        public ProductPlatformController(IProductPlatformUseCases productPlatformUseCases, ICurrentUserService currentUser, IImportProductPlatformsUseCase importProductPlatformsUseCase)
        {
            _productPlatformUseCases = productPlatformUseCases;
            _currentUser = currentUser;
            _importProductPlatformsUseCase = importProductPlatformsUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductPlatformFilterRequest filter, CancellationToken ct)
        {
            var result = await _productPlatformUseCases.GetAllAsync(_currentUser.CompanyId, filter, ct);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct);
            return Ok(productPlatform);
        }

        [HttpGet("by-product/{productId:long}")]
        public async Task<IActionResult> GetByProductId(long productId, CancellationToken ct)
        {
            var result = await _productPlatformUseCases.GetByProductIdAsync(productId, _currentUser.CompanyId, ct);
            return Ok(result);
        }

        [HttpGet("by-platform-account/{platformAccountId:long}")]
        public async Task<IActionResult> GetByPlatformAccountId(long platformAccountId, CancellationToken ct)
        {
            var result = await _productPlatformUseCases.GetByPlatformAccountIdAsync(platformAccountId, _currentUser.CompanyId, ct);
            return Ok(result);
        }

        [HttpGet("by-platform-account/{platformAccountId:long}/pending-sync")]
        public async Task<IActionResult> GetPendingSync(long platformAccountId, CancellationToken ct)
        {
            var result = await _productPlatformUseCases.GetPendingSyncAsync(platformAccountId, _currentUser.CompanyId, ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductPlatformRequest request, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = productPlatform.Id }, productPlatform);
        }

        [HttpPatch("{id:long}/platform-sku")]
        public async Task<IActionResult> ChangePlatformSku(long id, [FromBody] ChangePlatformSkuRequest request, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.ChangePlatformSkuAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(productPlatform);
        }

        [HttpPatch("{id:long}/price")]
        public async Task<IActionResult> UpdatePrice(long id, [FromBody] UpdatePriceRequest request, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.UpdatePriceAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(productPlatform);
        }

        [HttpPatch("{id:long}/stock")]
        public async Task<IActionResult> UpdateStock(long id, [FromBody] UpdateStockRequest request, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.UpdateStockAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(productPlatform);
        }

        [HttpPatch("{id:long}/price-and-stock")]
        public async Task<IActionResult> UpdatePriceAndStock(long id, [FromBody] UpdatePriceAndStockRequest request, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.UpdatePriceAndStockAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(productPlatform);
        }

        [HttpPatch("{id:long}/mark-synced")]
        public async Task<IActionResult> MarkAsSynced(long id, [FromBody] MarkAsSyncedRequest request, CancellationToken ct)
        {
            var productPlatform = await _productPlatformUseCases.MarkAsSyncedAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(productPlatform);
        }

        [HttpPatch("{id:long}/mark-error")]
        public async Task<IActionResult> MarkAsError(long id, CancellationToken ct)
        {
            await _productPlatformUseCases.MarkAsErrorAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/deactivate")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _productPlatformUseCases.DeactivateAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _productPlatformUseCases.ActivateAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Import([FromForm] long platformAccountId, IFormFile file, CancellationToken ct)
        {
            if (file is null || file.Length == 0)
                return BadRequest("Debe adjuntar un archivo Excel (.xlsx).");

            if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("El archivo debe ser un Excel (.xlsx).");

            await using var stream = file.OpenReadStream();

            var request = new ImportProductPlatformsRequest(_currentUser.CompanyId, platformAccountId, stream);
            var result = await _importProductPlatformsUseCase.ExecuteAsync(request, ct);

            return Ok(result);
        }
    }
}