using Madely.Application.DTOs.Wishlist;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;

namespace Madely.Application.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<WishlistResponseDto>
            GetMyWishlistAsync(int customerId)
        {
            var wishlist =
                await _unitOfWork.WishlistRepository
                    .GetByCustomerIdAsync(customerId);

            if (wishlist == null)
            {
                return new WishlistResponseDto();
            }

            return new WishlistResponseDto
            {
                Id = wishlist.Id,

                Items = wishlist.Items
                    .Select(item =>
                        new WishlistItemResponseDto
                        {
                            ProductId = item.ProductId,

                            ProductName =
                                item.Product.Name,

                            Price =
                                item.Product.Price,

                            ImageUrl =
                                item.Product.ImageUrl,

                            AddedAt =
                                item.AddedAt
                        })
                    .ToList()
            };
        }

        public async Task AddToWishlistAsync(
            int customerId,
            int productId)
        {
            var product =
                await _unitOfWork.Products
                    .GetByIdAsync(productId);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            var wishlist =
                await _unitOfWork.WishlistRepository
                    .GetByCustomerIdAsync(customerId);

            if (wishlist == null)
            {
                wishlist = new Wishlist
                {
                    CustomerId = customerId
                };

                await _unitOfWork.WishlistRepository
                    .AddWishlistAsync(wishlist);

                await _unitOfWork.CompleteAsync();
            }

            var existingItem =
                await _unitOfWork.WishlistRepository
                    .GetItemAsync(
                        wishlist.Id,
                        productId);

            if (existingItem != null)
            {
                throw new InvalidOperationException(
                    "Product is already in your wishlist.");
            }

            var item = new WishlistItem
            {
                WishlistId = wishlist.Id,
                ProductId = productId,
                AddedAt = DateTime.UtcNow
            };

            await _unitOfWork.WishlistRepository
                .AddItemAsync(item);

            await _unitOfWork.CompleteAsync();
        }

        public async Task RemoveFromWishlistAsync(
            int customerId,
            int productId)
        {
            var wishlist =
                await _unitOfWork.WishlistRepository
                    .GetByCustomerIdAsync(customerId);

            if (wishlist == null)
            {
                throw new KeyNotFoundException(
                    "Wishlist not found.");
            }

            var item =
                await _unitOfWork.WishlistRepository
                    .GetItemAsync(
                        wishlist.Id,
                        productId);

            if (item == null)
            {
                throw new KeyNotFoundException(
                    "Product is not in your wishlist.");
            }

            _unitOfWork.WishlistRepository
                .DeleteItem(item);

            await _unitOfWork.CompleteAsync();
        }
    }
}