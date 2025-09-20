using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceNative.Core.Entities.Catalog
{
    public class Product:BaseEntity<int>
    {
        public string? Name { get;  set; }
        public string? ShortDescription { get;  set; }
        public string? FullDescription { get;  set; }
        public decimal? Price { get;  set; }
        public int? StockQuantity { get;  set; }
        public bool? Published { get;  set; }


        public string? Sku { get;  set; }

        public ICollection<ProductPhoto>? ProductPhotos { get;  set; }
        public ICollection<ProductCategory>? ProductCategories { get;  set; }

        private Product()
        {
            ProductPhotos = new List<ProductPhoto>();
            ProductCategories = new List<ProductCategory>();
        }

        public Product(
            int id,
            string name,
            string shortDescription,
            string fullDescription,
            decimal price,
            int stockQuantity,
            bool published) : base(id)
        {
            SetDetails(name, shortDescription, fullDescription, price, stockQuantity, published);
            ProductPhotos = new List<ProductPhoto>();
            ProductCategories = new List<ProductCategory>();
        }

        public void SetDetails(
            string name,
            string shortDescription,
            string fullDescription,
            decimal price,
            int stockQuantity,
            bool published
            )
        {

            Name = name;
            ShortDescription = shortDescription;
            FullDescription = fullDescription;
            Price = price;
            StockQuantity = stockQuantity;
            Published = published;
        }

    }
}