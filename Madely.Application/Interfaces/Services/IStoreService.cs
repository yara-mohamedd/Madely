using Madely.Application.DTOs.Store;

namespace Madely.Application.Interfaces.Services
{
    public interface IStoreService
    {
        Task<IEnumerable<StoreResponseDto>> GetAllAsync();

        Task<StoreResponseDto?> GetByIdAsync(int id);

        Task CreateAsync(CreateStoreDto dto, int sellerId);

        Task UpdateStoreAsync(
            UpdateStoreDto dto,
            int id,
            int sellerId);

        Task DeleteAsync(
            int id,
            int sellerId);
    }
}