using Madely.Application.DTOs.Category;
using Madely.Application.DTOs.Store;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Interfaces.Services
{
    public interface IStoreService
    {
        Task<IEnumerable<StoreResponseDto>> GetAllAsync();

        Task<StoreResponseDto> GetByIdAsync(int id);

        Task UpdateStoreAsync(UpdateStoreDto dto, int id);

        Task create(CreateStoreDto dto);

        Task DeleteAsync(int id);
        Task updateAsync(int id, UpdateStoreDto dto);
    }
}
