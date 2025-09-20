using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class ProductCategoryDto 
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
    }
}
