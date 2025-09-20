using EcommerceNative.Core.Contracts.Catalog.Product.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcommerceNative.Core.Entities.Catalog;

namespace EcommerceNative.Core.Contracts.Catalog.Product;

public interface IProductRepository : IGenericRepository<Entities.Catalog.Product>
{
    Task<ReturnProductDto> GetAllAsync(ProductParams productParams);

    Task<bool> CreateAsync(CreateProductDto productDto);

    Task<bool> UpdateAsync(UpdateProductDto updateProductDto);

    Task DeleteAsync(Entities.Catalog.Product product);
}
