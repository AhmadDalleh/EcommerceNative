namespace EcommerceNative.Core.Entities.Catalog
{
    public class ProductPhoto : BaseEntity<int>
    {
        public int? ProductId { get; set; }
        public string? PictureUrl { get; set; }
        public int? DisplayOrder {  get; set; }
        public Product? Product { get; set; }

        public ProductPhoto() { }
        public ProductPhoto(int id, int productId, string pictureUrl, int displayOrder)
        : base(id)
        {
            ProductId = productId;
            PictureUrl = pictureUrl;
            DisplayOrder = displayOrder;
        }
        public void Update(string pictureUrl, int displayOrder)
        {
            PictureUrl = pictureUrl;
            DisplayOrder = displayOrder;
        }
    }
}