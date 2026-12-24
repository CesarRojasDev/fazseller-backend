using FazSeller.Application.DTOs;
using FazSeller.Application.Interfaces;
using FazSeller.Application.UseCases.Imports.Products;
using FazSeller.Application.UseCases.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazSeller.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductUseCases _productUseCases;
        private readonly IImportProductsUseCase _importProductsUseCase;
        private readonly ICurrentUserService _currentUser;

        public ProductController(IProductUseCases productUseCases, IImportProductsUseCase importProductsUseCase, ICurrentUserService currentUser)
        {
            _productUseCases = productUseCases;
            _importProductsUseCase = importProductsUseCase;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductFilterRequest filter, CancellationToken ct)
        {
            var result = await _productUseCases.GetAllAsync(_currentUser.CompanyId, filter, ct);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var product = await _productUseCases.GetByIdAsync(id, _currentUser.CompanyId, ct);
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken ct)
        {
            var product = await _productUseCases.CreateAsync(_currentUser.CompanyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateProductRequest request, CancellationToken ct)
        {
            var product = await _productUseCases.UpdateAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(product);
        }

        [HttpPatch("{id:long}/rename")]
        public async Task<IActionResult> Rename(long id, [FromBody] RenameProductRequest request, CancellationToken ct)
        {
            var product = await _productUseCases.RenameAsync(id, _currentUser.CompanyId, request, ct);
            return Ok(product);
        }

        [HttpPatch("{id:long}/deactivate")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken ct)
        {
            await _productUseCases.DeactivateAsync(id, _currentUser.CompanyId, ct);
            return NoContent();
        }

        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, CancellationToken ct)
        {
            await _productUseCases.ActivateAsync(id, _currentUser.CompanyId, ct);
            return Ok();
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Import(IFormFile file, CancellationToken ct)
        {
             if (file is null || file.Length == 0)
                 return BadRequest("Debe adjuntar un archivo Excel (.xlsx).");

             await using var stream = file.OpenReadStream();

             var request = new ImportProductsRequest(_currentUser.CompanyId, stream);
             var result = await _importProductsUseCase.ExecuteAsync(request, ct);

             return Ok(result);
        }
    }
}