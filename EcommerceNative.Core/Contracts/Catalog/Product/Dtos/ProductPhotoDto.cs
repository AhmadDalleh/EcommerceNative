using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class ProductPhotoDto 
    {
        public int Id { get; set; }
        public int ProductId { get; set; }

        public string PictureUrl { get; set; }

        public int DisplayOrder { get; set; }
    }
}
