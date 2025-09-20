using EcommerceNative.Core.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }

        public string FullDescription { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public bool Published { get; set; }

        public string? Sku { get; set; }

        public List<ProductPhoto>? ProductPhotos { get; set; }
        public List<int> CategoryIds { get; set; }
    }
}
