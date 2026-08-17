using Madely.Application.DTOs.Review;

namespace Madely.Application.Interfaces.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewResponseDto>>
            GetByProductIdAsync(int productId);

        Task<ReviewResponseDto>
            CreateAsync(
                int customerId,
                CreateReviewDto dto);

        Task UpdateAsync(
            int reviewId,
            int customerId,
            UpdateReviewDto dto);

        Task DeleteAsync(
            int reviewId,
            int customerId);
    }
}