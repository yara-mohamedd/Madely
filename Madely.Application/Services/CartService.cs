using Madely.Application.DTOs.Cart;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;

namespace Madely.Application.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CartResponseDto> GetCartAsync(
            int customerId)
        {
            var cart =
                await _unitOfWork.CartRepository
                    .GetCartWithItemsAsync(customerId);

            if (cart == null)
            {
                return new CartResponseDto();
            }

            var response = new CartResponseDto
            {
                Id = cart.Id
            };

            foreach (var item in cart.Items)
            {
                response.Items.Add(
                    new CartItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        UnitPrice = item.Product.Price,
                        Quantity = item.Quantity,
                        TotalPrice =
                            item.Product.Price * item.Quantity
                    });
            }

            response.TotalPrice =
                response.Items.Sum(x => x.TotalPrice);

            return response;
        }

        public async Task AddToCartAsync(
            int customerId,
            AddToCartDto dto)
        {
            if (dto.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            var product =
                await _unitOfWork.Products
                    .GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            if (product.StockQuantity < dto.Quantity)
            {
                throw new InvalidOperationException(
                    "Not enough stock available.");
            }

            var cart =
                await _unitOfWork.CartRepository
                    .GetCartWithItemsAsync(customerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId
                };

                await _unitOfWork.Carts.AddAsync(cart);

                await _unitOfWork.CompleteAsync();
            }

            var existingItem =
                await _unitOfWork.CartRepository
                    .GetCartItemAsync(
                        cart.Id,
                        dto.ProductId);

            if (existingItem != null)
            {
                var newQuantity =
                    existingItem.Quantity + dto.Quantity;

                if (product.StockQuantity < newQuantity)
                {
                    throw new InvalidOperationException(
                        "Not enough stock available.");
                }

                existingItem.Quantity = newQuantity;

                _unitOfWork.CartRepository
                    .UpdateItem(existingItem);
            }
            else
            {
                var item = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };

                await _unitOfWork.CartRepository
                    .AddItemAsync(item);
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateItemAsync(
            int customerId,
            int productId,
            UpdateCartItemDto dto)
        {
            if (dto.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            var cart =
                await _unitOfWork.CartRepository
                    .GetCartWithItemsAsync(customerId);

            if (cart == null)
            {
                throw new KeyNotFoundException(
                    "Cart not found.");
            }

            var item =
                await _unitOfWork.CartRepository
                    .GetCartItemAsync(
                        cart.Id,
                        productId);

            if (item == null)
            {
                throw new KeyNotFoundException(
                    "Product is not in the cart.");
            }

            var product =
                await _unitOfWork.Products
                    .GetByIdAsync(productId);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            if (product.StockQuantity < dto.Quantity)
            {
                throw new InvalidOperationException(
                    "Not enough stock available.");
            }

            item.Quantity = dto.Quantity;

            _unitOfWork.CartRepository
                .UpdateItem(item);

            await _unitOfWork.CompleteAsync();
        }

        public async Task RemoveItemAsync(
            int customerId,
            int productId)
        {
            var cart =
                await _unitOfWork.CartRepository
                    .GetCartWithItemsAsync(customerId);

            if (cart == null)
            {
                throw new KeyNotFoundException(
                    "Cart not found.");
            }

            var item =
                await _unitOfWork.CartRepository
                    .GetCartItemAsync(
                        cart.Id,
                        productId);

            if (item == null)
            {
                throw new KeyNotFoundException(
                    "Product is not in the cart.");
            }

            _unitOfWork.CartRepository
                .DeleteItem(item);

            await _unitOfWork.CompleteAsync();
        }
    }
}