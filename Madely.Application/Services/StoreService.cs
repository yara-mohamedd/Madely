using Madely.Application.DTOs.Store;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;

namespace Madely.Application.Services
{

    public class StoreService : IStoreService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StoreService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(
            CreateStoreDto dto,
            int sellerId)
        {
            var existingStore =
                await _unitOfWork.Stores
                    .FirstOrDefaultAsync(
                        s => s.SellerId == sellerId);

            if (existingStore != null)
            {
                throw new InvalidOperationException(
                    "Seller already has a store.");
            }

            var store = new Store
            {
                Name = dto.Name,
                Description = dto.Description,
                SellerId = sellerId
            };

            await _unitOfWork.Stores.AddAsync(store);

            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id, int sellerId)
        {
            var store = await _unitOfWork.Stores.GetByIdAsync(id);

            if (store == null)
                throw new KeyNotFoundException("Store not found.");

            if (store.SellerId != sellerId)
                throw new UnauthorizedAccessException(
                    "You are not the owner of this store.");

            _unitOfWork.Stores.Delete(store);

            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<StoreResponseDto>> GetAllAsync()
        {
            var stores =
                await _unitOfWork.Stores.GetAllAsync();

            return stores.Select(s => new StoreResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description
            });
        }

        public async Task<StoreResponseDto?> GetByIdAsync(int id)
        {
            var store =
                await _unitOfWork.Stores.GetByIdAsync(id);

            if (store == null)
                return null;

            return new StoreResponseDto
            {
                Id = store.Id,
                Name = store.Name,
                Description = store.Description
            };
        }

        public async Task UpdateStoreAsync(
     UpdateStoreDto dto,
     int id,
     int sellerId)
        {
            var store = await _unitOfWork.Stores.GetByIdAsync(id);

            if (store == null)
                throw new KeyNotFoundException("Store not found.");

            if (store.SellerId != sellerId)
                throw new UnauthorizedAccessException(
                    "You are not the owner of this store.");

            store.Name = dto.Name;
            store.Description = dto.Description;

            _unitOfWork.Stores.Update(store);

            await _unitOfWork.CompleteAsync();
        }
    }
}