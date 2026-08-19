using Madely.API.Extensions;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _service;

        public WishlistController(
            IWishlistService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyWishlist()
        {
            var customerId = User.GetUserId();

            var wishlist =
                await _service.GetMyWishlistAsync(
                    customerId);

            return Ok(wishlist);
        }

        [HttpPost("items/{productId}")]
        public async Task<IActionResult> Add(
            int productId)
        {
            var customerId = User.GetUserId();

            await _service.AddToWishlistAsync(
                customerId,
                productId);

            return Ok(new
            {
                message =
                    "Product added to wishlist."
            });
        }

        [HttpDelete("items/{productId}")]
        public async Task<IActionResult> Remove(
            int productId)
        {
            var customerId = User.GetUserId();

            await _service.RemoveFromWishlistAsync(
                customerId,
                productId);

            return NoContent();
        }
    }
}