using Madely.API.Extensions;
using Madely.Application.DTOs.Store;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly IStoreService _service;

        public StoresController(IStoreService service)
        {
            _service = service;
        }

        // Public
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        // Public
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var store = await _service.GetByIdAsync(id);

            if (store == null)
                return NotFound();

            return Ok(store);
        }

        // Seller only
        [Authorize(Roles = "Seller")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateStoreDto dto)
        {
            var sellerId = User.GetUserId();

            await _service.CreateAsync(dto, sellerId);

            return Ok(new
            {
                message = "Store created successfully."
            });
        }

        // Seller only
        [Authorize(Roles = "Seller")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateStoreDto dto)
        {
            var sellerId = User.GetUserId();

            await _service.UpdateStoreAsync(
                dto,
                id,
                sellerId);

            return NoContent();
        }

        // Seller only
        [Authorize(Roles = "Seller")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sellerId = User.GetUserId();

            await _service.DeleteAsync(
                id,
                sellerId);

            return NoContent();
        }
    }
}