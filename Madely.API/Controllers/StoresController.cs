using Madely.Application.DTOs.Store;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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

        [HttpPut]
    public async Task<IActionResult> Create(CreateStoreDto dto)
        {
            await _service.create(dto);

            return Ok();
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
