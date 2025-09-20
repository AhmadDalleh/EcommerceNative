namespace EcommerceNative.Core.Entities.Catalog
{
    public class ProductCategory : BaseEntity<int>
    {
        public int? ProductId { get; set; }
        public int? CategoryId { get; set; }

        public Product? Product { get; set; }
        public Category? Category { get; set; }

        private ProductCategory() { }

        public ProductCategory(int id,int productId, int categoryId):base(id)
        {
            ProductId = productId;
            CategoryId = categoryId;
        }
    }
}