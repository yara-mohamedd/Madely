using Madely.API.Extensions;
using Madely.Application.DTOs.Store;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly IStoreService _service;

        public StoresController(IStoreService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok( await _service.GetByIdAsync(id));
        }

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

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
           int id,
           UpdateStoreDto dto)
        {
            await _service.updateAsync(id, dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();



        }
    }
    }
