using Madely.Application.DTOs.NewFolder;
using Madely.Application.DTOs.Products;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Services
{
    public class ProductService :IProductService
    { 

        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateProductAsync(CreateProductDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);

            if (category == null) throw new Exception("category not found ");


            var store = await _unitOfWork.Stores.GetByIdAsync(dto.StoreId);
            if (store == null) throw new Exception("store not found");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId, 
                StoreId = dto.StoreId,
            };

            await _unitOfWork.Products.AddAsync(product);

            await _unitOfWork.CompleteAsync();

        }

        public async Task DeleteProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null) throw new Exception("product not found");

            _unitOfWork.Products.Delete(product);

            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();

            return products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                StoreId = p.StoreId
            }); }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
            { return null; }

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                StoreId = product.StoreId
            };
        }

        public  async Task updateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;
            product.StoreId = dto.StoreId;

            _unitOfWork.Products.Update(product);

            await _unitOfWork.CompleteAsync();
        }
    }
}
