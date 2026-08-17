using Madely.API.Extensions;
using Madely.Application.DTOs.Products;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ProductQueryDto query)
    {
        var result = await _service.GetAllAsync(query);

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [Authorize(Roles = "Seller")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProductDto dto)
    {
        var sellerId = User.GetUserId();

        await _service.CreateProductAsync(
            dto,
            sellerId);

        return Ok(new
        {
            message = "Product created successfully."
        });
    }

    [Authorize(Roles = "Seller")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductDto dto)
    {
        var sellerId = User.GetUserId();

        await _service.UpdateProductAsync(
            id,
            dto,
            sellerId);

        return NoContent();
    }

    [Authorize(Roles = "Seller")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sellerId = User.GetUserId();

        await _service.DeleteProductAsync(
            id,
            sellerId);

        return NoContent();
    }
}