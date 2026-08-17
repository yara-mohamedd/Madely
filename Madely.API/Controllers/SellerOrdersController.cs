using Madely.API.Extensions;
using Madely.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Madely.API.Controllers
{
    [ApiController]
    [Route("api/seller/orders")]
    [Authorize(Roles = "Seller")]
    public class SellerOrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public SellerOrdersController(
            IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var sellerId = User.GetUserId();

            var orders =
                await _orderService
                    .GetSellerOrdersAsync(sellerId);

            return Ok(orders);
        }
    }
}