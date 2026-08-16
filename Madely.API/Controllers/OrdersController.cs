using Madely.API.Extensions;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [Authorize(Roles = "Customer")]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var customerId = User.GetUserId();

            var order =
                await _orderService.CheckoutAsync(customerId);

            return Ok(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var customerId = User.GetUserId();

            var orders =
                await _orderService.GetMyOrdersAsync(customerId);

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customerId = User.GetUserId();

            var order =
                await _orderService.GetByIdAsync(
                    id,
                    customerId);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerId = User.GetUserId();

            await _orderService.CancelAsync(
                id,
                customerId);

            return NoContent();
        }
    }
}