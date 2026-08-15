using Madely.API.Extensions;
using Madely.Application.DTOs.Cart;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [Authorize(Roles = "Customer")]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var customerId = User.GetUserId();

            var cart =
                await _cartService.GetCartAsync(customerId);

            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddToCart(
            AddToCartDto dto)
        {
            var customerId = User.GetUserId();

            await _cartService.AddToCartAsync(
                customerId,
                dto);

            return Ok(new
            {
                message = "Product added to cart."
            });
        }

        [HttpPut("items/{productId}")]
        public async Task<IActionResult> UpdateItem(
            int productId,
            UpdateCartItemDto dto)
        {
            var customerId = User.GetUserId();

            await _cartService.UpdateItemAsync(
                customerId,
                productId,
                dto);

            return NoContent();
        }

        [HttpDelete("items/{productId}")]
        public async Task<IActionResult> RemoveItem(
            int productId)
        {
            var customerId = User.GetUserId();

            await _cartService.RemoveItemAsync(
                customerId,
                productId);

            return NoContent();
        }
    }
}