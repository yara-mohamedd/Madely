using Madely.Application.DTOs.Products;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;

namespace Madely.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateProductAsync(
            CreateProductDto dto,
            int sellerId)
        {
            var category =
                await _unitOfWork.Categories
                    .GetByIdAsync(dto.CategoryId);

            if (category == null)
            {
                throw new KeyNotFoundException(
                    "Category not found.");
            }

            var store =
                await _unitOfWork.Stores
                    .GetByIdAsync(dto.StoreId);

            if (store == null)
            {
                throw new KeyNotFoundException(
                    "Store not found.");
            }

            if (store.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not the owner of this store.");
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                StoreId = dto.StoreId
            };

            await _unitOfWork.Products.AddAsync(product);

            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteProductAsync(
            int id,
            int sellerId)
        {
            var product =
                await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            var store =
                await _unitOfWork.Stores
                    .GetByIdAsync(product.StoreId);

            if (store == null)
            {
                throw new KeyNotFoundException(
                    "Store not found.");
            }

            if (store.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not the owner of this product.");
            }

            _unitOfWork.Products.Delete(product);

            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products =
                await _unitOfWork.Products.GetAllAsync();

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
            });
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product =
                await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return null;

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

        public async Task UpdateProductAsync(
            int id,
            UpdateProductDto dto,
            int sellerId)
        {
            var product =
                await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            var currentStore =
                await _unitOfWork.Stores
                    .GetByIdAsync(product.StoreId);

            if (currentStore == null)
            {
                throw new KeyNotFoundException(
                    "Store not found.");
            }

            if (currentStore.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not the owner of this product.");
            }

            var category =
                await _unitOfWork.Categories
                    .GetByIdAsync(dto.CategoryId);

            if (category == null)
            {
                throw new KeyNotFoundException(
                    "Category not found.");
            }

            var newStore =
                await _unitOfWork.Stores
                    .GetByIdAsync(dto.StoreId);

            if (newStore == null)
            {
                throw new KeyNotFoundException(
                    "Store not found.");
            }

            if (newStore.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not the owner of the new store.");
            }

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