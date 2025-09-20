using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class CreateProductDto
    {
        [Required(ErrorMessage ="Proudct Name is Required")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Short Description is Required")]
        [MaxLength(500)]
        public string ShortDescription { get; set; }

        
        [MaxLength(4000)]
        public string FullDescription { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 9999.99, ErrorMessage = "Price must be between 0.01 and 9999.99")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int StockQuantity { get; set; }

        public bool Published { get; set; }


        public IFormFileCollection? UploadedPhotos { get; set; }
        public List<CreateUpdateProductWithPhoto> ProductPhotos { get; set; } = new();

        public List<int> CategoryIds { get; set; } = new();
    }
}
