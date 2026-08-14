using Madely.Application.DTOs.NewFolder;
using Madely.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Interfaces.Services
{
    public interface IProductService
    {

        Task<IEnumerable<ProductResponseDto>> GetAllAsync ();

        Task<ProductResponseDto> GetByIdAsync (int id);

        Task CreateProductAsync(CreateProductDto dto);

        Task updateProductAsync  ( int id , UpdateProductDto dto);

        Task DeleteProduct (int id );


    }
}
