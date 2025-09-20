using EcommerceNative.Core.Contracts;
using EcommerceNative.Core.Contracts.Catalog.Dto;
using EcommerceNative.Core.Contracts.Catalog.Product;
using EcommerceNative.Core.Contracts.Catalog.Product.Dtos;
using EcommerceNative.Core.Entities.Catalog;
using EcommerceNative.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using EcommerceNative.Core.Entities.Catalog;
using System.Data.Common;
using AutoMapper;
using EcommerceNative.Core.Contracts.FileUploadManagerService;
using EcommerceNative.Core.Contracts.Services;
using Microsoft.EntityFrameworkCore;
using System.Net.Quic;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace EcommerceNative.Infrastructure.Repositories.Product
{
    public class ProductRepository :GenericRepository<Core.Entities.Catalog.Product>, IProductRepository 
    {

        private readonly AppDbContext context;
        private readonly IMapper mapper;
        //private readonly IFileUploadManagerService fileUploadManagerService;
        private readonly IImageManagementService imageManagementService;

        public ProductRepository(AppDbContext context, IMapper mapper, IImageManagementService imageManagementService) : base(context)
        {
            this.mapper = mapper;
            this.imageManagementService = imageManagementService;
        }


        public async Task<bool> CreateAsync(CreateProductDto productDto)
        {
            if (productDto == null) return false;
            var product = mapper.Map<Core.Entities.Catalog.Product>(productDto);

            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();
            var ImagePath = await imageManagementService.AddImageAsync(productDto.UploadedPhotos, productDto.Name);
            var photo = ImagePath.Select(path => new ProductPhoto
            {
                ProductId = product.Id,
                PictureUrl = path,
            }).ToList();
            await context.ProductsPhoto.AddRangeAsync(photo);
            await context.SaveChangesAsync();
            return true;   
        }


        public async Task DeleteAsync(Core.Entities.Catalog.Product product)
        {
            var photo = await context.ProductsPhoto.Where(m => m.ProductId == product.Id)
                .ToListAsync();
            foreach(var item in photo)
            {
                imageManagementService.DeleteImageAsync(item.PictureUrl);
            }
            context.Products.Remove(product);
            await context.SaveChangesAsync();
        }

        public async Task<ReturnProductDto> GetAllAsync(ProductParams productParams)
        {
            var query = context.Products
                .Include(m => m.ProductCategories)
                .Include(m => m.ProductPhotos)
                .AsNoTracking();
            var catquery = context.ProductCategories.Include(m => m.Category).AsNoTracking();

            if (!string.IsNullOrEmpty(productParams.Search))
            {
                var searchWords = productParams.Search.Split(' ');
                query = query.Where(m => searchWords.All(word =>

                m.Name.ToLower().Contains(word.ToLower())
                ||
                m.ShortDescription.ToLower().Contains(word.ToLower())

                ));
            }

            if (productParams.CategoryId.HasValue)
            {
                catquery = catquery.Where(m => m.CategoryId == productParams.CategoryId);
                query = query.Where(m => m.ProductCategories == catquery);
            }

            

            if (!string.IsNullOrEmpty(productParams.Sort))
            {
                query = productParams.Sort switch
                {
                    "PriceAce" => query.OrderBy(m => m.Price),
                    "PriceDec" => query.OrderByDescending(m => m.Price),
                    _ => query.OrderBy(m => m.Name),
                };
            }
            ReturnProductDto returnProductDto = new ReturnProductDto();
            returnProductDto.TotalCount = query.Count();
            query = query.Skip((productParams.pageSize) * (productParams.PageNumber - 1)).Take(productParams.pageSize);

            returnProductDto.products = mapper.Map<List<ProductDto>>(query);

            return returnProductDto;

        }

        
        public Task<Core.Entities.Catalog.Product> GetByIdAsync(int id, params Expression<Func<Core.Entities.Catalog.Product, object>>[] includes)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(UpdateProductDto updateProductDto)
        {
            if (updateProductDto is null)
            {
                return false;
            }

            var findProduct = await context.Products
                .Include(m => m.ProductCategories)
                .Include(m => m.ProductPhotos)
                .FirstOrDefaultAsync(m => m.Id == updateProductDto.Id);

            if(findProduct is null)
            {
                return false;
            }
            mapper.Map(updateProductDto, findProduct);
            var findPhoto = await context.ProductsPhoto.Where(m=>m.ProductId == updateProductDto.Id).ToListAsync();
            foreach(var item in findPhoto)
            {
                imageManagementService.DeleteImageAsync(item.PictureUrl);
            }
            context.ProductsPhoto.RemoveRange(findPhoto);
            var ImagePath = await imageManagementService.AddImageAsync(updateProductDto.UploadedPhotos, updateProductDto.Name);
            var photos = ImagePath.Select(path => new ProductPhoto
            {
                PictureUrl = path,
                ProductId = updateProductDto.Id,
            }).ToList();
            await context.ProductsPhoto.AddRangeAsync(photos);
            await context.SaveChangesAsync();
            return true;

        }

    }
}
