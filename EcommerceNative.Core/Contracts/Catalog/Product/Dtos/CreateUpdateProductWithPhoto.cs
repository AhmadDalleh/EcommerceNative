using System.ComponentModel.DataAnnotations;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class CreateUpdateProductWithPhoto
    {
        [Required]
        [MaxLength(1000)]
        public string PictureUrl { get; set; }


        public int DisplayOrder { get; set; }
    }
}