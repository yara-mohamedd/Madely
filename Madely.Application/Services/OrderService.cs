using Madely.Application.DTOs.Order;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;
using Madely.Domain.Enums;

namespace Madely.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderResponseDto> CheckoutAsync(
            int customerId)
        {
            var cart =
                await _unitOfWork.CartRepository
                    .GetCartWithItemsAsync(customerId);

            if (cart == null || !cart.Items.Any())
            {
                throw new InvalidOperationException(
                    "Cart is empty.");
            }

            decimal totalAmount = 0;

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            foreach (var cartItem in cart.Items)
            {
                var product = cartItem.Product;

                if (product == null)
                {
                    throw new KeyNotFoundException(
                        "Product not found.");
                }

                if (product.StockQuantity < cartItem.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Not enough stock for product: {product.Name}");
                }

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = cartItem.Quantity,
                    UnitPrice = product.Price
                };

                order.Items.Add(orderItem);

                totalAmount +=
                    product.Price * cartItem.Quantity;

                product.StockQuantity -= cartItem.Quantity;

                _unitOfWork.Products.Update(product);
            }

            order.TotalAmount = totalAmount;

            await _unitOfWork.OrderRepository
                .AddAsync(order);

            foreach (var cartItem in cart.Items)
            {
                _unitOfWork.CartRepository
                    .DeleteItem(cartItem);
            }

            await _unitOfWork.CompleteAsync();

            return MapToDto(order);
        }

        public async Task<IEnumerable<OrderResponseDto>>
            GetMyOrdersAsync(int customerId)
        {
            var orders =
                await _unitOfWork.OrderRepository
                    .GetCustomerOrdersAsync(customerId);

            return orders.Select(MapToDto);
        }

        public async Task<OrderResponseDto?> GetByIdAsync(
            int orderId,
            int customerId)
        {
            var order =
                await _unitOfWork.OrderRepository
                    .GetByIdWithItemsAsync(orderId);

            if (order == null)
                return null;

            if (order.CustomerId != customerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to view this order.");
            }

            return MapToDto(order);
        }

        public async Task CancelAsync(
            int orderId,
            int customerId)
        {
            var order =
                await _unitOfWork.OrderRepository
                    .GetByIdWithItemsAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException(
                    "Order not found.");
            }

            if (order.CustomerId != customerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to cancel this order.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending orders can be cancelled.");
            }

            foreach (var item in order.Items)
            {
                var product =
                    await _unitOfWork.Products
                        .GetByIdAsync(item.ProductId);

                if (product != null)
                {
                    product.StockQuantity += item.Quantity;

                    _unitOfWork.Products
                        .Update(product);
                }
            }

            order.Status = OrderStatus.Cancelled;

            _unitOfWork.Orders.Update(order);

            await _unitOfWork.CompleteAsync();
        }

        private static OrderResponseDto MapToDto(
            Order order)
        {
            return new OrderResponseDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,

                Items = order.Items
                    .Select(item => new OrderItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName =
                            item.Product?.Name ?? string.Empty,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        TotalPrice =
                            item.UnitPrice * item.Quantity
                    })
                    .ToList()
            };


        }
        public async Task<IEnumerable<SellerOrderResponseDto>>
    GetSellerOrdersAsync(int sellerId)
        {
            var orders =
                await _unitOfWork.OrderRepository
                    .GetSellerOrdersAsync(sellerId);

            return orders.Select(order =>
            {
                var sellerItems = order.Items
                    .Where(item =>
                        item.Product.Store.SellerId == sellerId)
                    .ToList();

                return new SellerOrderResponseDto
                {
                    OrderId = order.Id,

                    OrderDate = order.OrderDate,

                    Status = order.Status,

                    CustomerName = order.Customer.Name,

                    SellerTotalAmount = sellerItems.Sum(
                        item => item.UnitPrice * item.Quantity),

                    Items = sellerItems
                        .Select(item => new SellerOrderItemResponseDto
                        {
                            ProductId = item.ProductId,

                            ProductName = item.Product.Name,

                            Quantity = item.Quantity,

                            UnitPrice = item.UnitPrice,

                            TotalPrice =
                                item.UnitPrice * item.Quantity
                        })
                        .ToList()
                };
            });


        }
        public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders =
                await _unitOfWork.OrderRepository.GetAllOrdersAsync();

            return orders.Select(MapToDto);
        }

        public async Task UpdateStatusAsync(
    int orderId,
    OrderStatus newStatus)
        {
            var order =
                await _unitOfWork.OrderRepository
                    .GetByIdWithItemsAsync(orderId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (!IsValidStatusTransition(order.Status, newStatus))
                throw new InvalidOperationException(
                    $"Cannot change order status from {order.Status} to {newStatus}.");

            order.Status = newStatus;

            _unitOfWork.Orders.Update(order);

            await _unitOfWork.CompleteAsync();
        }

        private static bool IsValidStatusTransition(
    OrderStatus current,
    OrderStatus next)
        {
            return current switch
            {
                OrderStatus.Pending =>
                    next == OrderStatus.Confirmed ||
                    next == OrderStatus.Cancelled,

                OrderStatus.Confirmed =>
                    next == OrderStatus.Shipped ||
                    next == OrderStatus.Cancelled,

                OrderStatus.Shipped =>
                    next == OrderStatus.Delivered,

                OrderStatus.Delivered =>
                    false,

                OrderStatus.Cancelled =>
                    false,

                _ => false
            };
        }
    }
}