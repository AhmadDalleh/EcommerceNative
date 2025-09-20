using EcommerceNative.Core.Contracts.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Product
{
    public class ProductParams : Params
    {
       public int? CategoryId { get; set; }
    }
}
