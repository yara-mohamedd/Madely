using Madely.Application.DTOs.Category;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Services
{
    public class CategoryService :ICategoryService
    {

        private readonly IUnitOfWork _unitOfWork;

        public CategoryService( IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
            };
            await _unitOfWork.Categories.AddAsync(category);

            await _unitOfWork.CompleteAsync();
        }

      

        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
           var categories = await _unitOfWork.Categories.GetAllAsync();

            return categories.Select(c => new CategoryResponseDto
            {
                Name = c.Name,
                Id = c.Id,
            });
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
              var categories = await _unitOfWork.Categories.GetByIdAsync(id);

            if (categories == null)
                return null;
            return new CategoryResponseDto
            {
                Id = categories.Id,
                Name = categories.Name,
            };
        }

        public async Task UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null) throw new Exception("not found ");

            category.Name = dto.Name;
           _unitOfWork.Categories.Update(category);
            await _unitOfWork.CompleteAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                throw new Exception("Category not found");

            _unitOfWork.Categories.Delete(category);

            await _unitOfWork.CompleteAsync();


        }
    }
}
