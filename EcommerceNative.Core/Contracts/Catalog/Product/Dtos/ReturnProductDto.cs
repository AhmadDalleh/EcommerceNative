using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class ReturnProductDto
    {
        public List<ProductDto> products { get; set; }
        public int TotalCount { get; set; }
    }
}
