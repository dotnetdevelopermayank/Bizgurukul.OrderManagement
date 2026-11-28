using Bizgurukul.OrderManagement.Application.DTOs.Products;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Bizgurukul.OrderManagement.Application.Services.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bizgurukul.OrderManagement.API.Controllers;

[ApiController]
[Route("products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // POST: /products
    // Only Admin can create products.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductDto request)
    {
        var response = await _productService.CreateAsync(request);

        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    // PUT: /products/{id}
    // Only Admin can update products.
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductDto request)
    {
        var response = await _productService.UpdateAsync(id, request);

        return Ok(response);
    }

    // GET: /products
    // Both Admin and Customer can view products.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _productService.GetAllAsync();

        return Ok(response);
    }
}