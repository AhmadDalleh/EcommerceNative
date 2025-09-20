using System.ComponentModel.DataAnnotations;

namespace EcommerceNative.Core.Contracts.Catalog.Product.Dtos
{
    public class CreateUpdateProductPhotoDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string PictureUrl { get; set; }


        public int DisplayOrder { get; set; }
    }
}