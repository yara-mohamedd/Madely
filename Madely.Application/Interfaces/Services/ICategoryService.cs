using Madely.Application.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();

        Task<CategoryResponseDto?> GetByIdAsync(int id);

        Task CreateAsync(CreateCategoryDto dto);

        Task UpdateAsync(int id, UpdateCategoryDto dto);

        Task DeleteAsync(int id);
    }
}
