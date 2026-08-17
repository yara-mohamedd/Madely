using Madely.API.Extensions;
using Madely.Application.DTOs.Review;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _service;

        public ReviewsController(IReviewService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProduct(
            int productId)
        {
            var reviews =
                await _service.GetByProductIdAsync(productId);

            return Ok(reviews);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateReviewDto dto)
        {
            var customerId = User.GetUserId();

            var review =
                await _service.CreateAsync(
                    customerId,
                    dto);

            return Ok(review);
        }

        [Authorize(Roles = "Customer")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateReviewDto dto)
        {
            var customerId = User.GetUserId();

            await _service.UpdateAsync(
                id,
                customerId,
                dto);

            return NoContent();
        }

        [Authorize(Roles = "Customer")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customerId = User.GetUserId();

            await _service.DeleteAsync(
                id,
                customerId);

            return NoContent();
        }
    }
}