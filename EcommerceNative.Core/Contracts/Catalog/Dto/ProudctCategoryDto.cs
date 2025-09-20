using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Dto
{
    public class ProudctCategoryDto
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
    }
}
