using EcommerceNative.Core.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Infrastructure.Data.Configurations.CatalogConfigurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.Property(p => p.Sku)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PRD-' + FORMAT(NEXT VALUE FOR shared.SkuSequence, '00000')");
            

            builder.HasMany(p => p.ProductPhotos)
              .WithOne(pp => pp.Product)
              .HasForeignKey(pp => pp.ProductId)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.ProductCategories)
                .WithOne(pc => pc.Product)
                .HasForeignKey(pc => pc.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
