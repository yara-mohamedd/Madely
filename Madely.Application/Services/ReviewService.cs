using Madely.Application.DTOs.Review;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;

namespace Madely.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ReviewResponseDto>>
            GetByProductIdAsync(int productId)
        {
            var reviews =
                await _unitOfWork.ReviewRepository
                    .GetByProductIdAsync(productId);

            return reviews.Select(MapToDto);
        }

        public async Task<ReviewResponseDto>
            CreateAsync(
                int customerId,
                CreateReviewDto dto)
        {
            var product =
                await _unitOfWork.Products
                    .GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            var alreadyReviewed =
                await _unitOfWork.ReviewRepository
                    .GetByProductAndCustomerAsync(
                        dto.ProductId,
                        customerId);

            if (alreadyReviewed != null)
            {
                throw new InvalidOperationException(
                    "You have already reviewed this product.");
            }

            var purchased =
                await _unitOfWork.ReviewRepository
                    .CustomerPurchasedProductAsync(
                        customerId,
                        dto.ProductId);

            if (!purchased)
            {
                throw new UnauthorizedAccessException(
                    "You can only review products you purchased.");
            }

            var review = new Review
            {
                ProductId = dto.ProductId,
                CustomerId = customerId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ReviewRepository
                .AddAsync(review);

            await _unitOfWork.CompleteAsync();

            var createdReview =
                await _unitOfWork.ReviewRepository
                    .GetByIdAsync(review.Id);

            if (createdReview == null)
            {
                throw new InvalidOperationException(
                    "Failed to create review.");
            }

            return MapToDto(createdReview);
        }

        public async Task UpdateAsync(
            int reviewId,
            int customerId,
            UpdateReviewDto dto)
        {
            var review =
                await _unitOfWork.ReviewRepository
                    .GetByIdAsync(reviewId);

            if (review == null)
            {
                throw new KeyNotFoundException(
                    "Review not found.");
            }

            if (review.CustomerId != customerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to update this review.");
            }

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.ReviewRepository.Update(review);

            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(
            int reviewId,
            int customerId)
        {
            var review =
                await _unitOfWork.ReviewRepository
                    .GetByIdAsync(reviewId);

            if (review == null)
            {
                throw new KeyNotFoundException(
                    "Review not found.");
            }

            if (review.CustomerId != customerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to delete this review.");
            }

            _unitOfWork.ReviewRepository.Delete(review);

            await _unitOfWork.CompleteAsync();
        }

        private static ReviewResponseDto MapToDto(
            Review review)
        {
            return new ReviewResponseDto
            {
                Id = review.Id,
                ProductId = review.ProductId,
                ProductName =
                    review.Product?.Name ?? string.Empty,
                CustomerId = review.CustomerId,
                CustomerName =
                    review.Customer?.Name ?? string.Empty,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }
    }
}