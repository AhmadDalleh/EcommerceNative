using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Entities.Catalog
{
    public class Category : BaseEntity<int>
    {
        public string? Name { get;  set; }
        public string? Description { get;  set; }
        public int? ParentCategoryId { get;  set; }
        public string? PictureId { get;  set; }
        public int? DisplayOrder { get;  set; }
        public bool? Published { get;  set; }
        public DateTime? CreatedOnUtc { get;  set; }
        public DateTime? UpdatedOnUtc { get;  set; }

        public ICollection<ProductCategory>? ProductCategories { get;  set; }

        private Category()
        {
            ProductCategories = new List<ProductCategory>();
        }

        public Category(
            int id,
            string name,
            string description,
            int parentCategoryId,
            string pictureId,
            int displayOrder,
            bool published)
            : base(id)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Description = description;
            ParentCategoryId = parentCategoryId;
            PictureId = pictureId;
            DisplayOrder = displayOrder;
            Published = published;
            CreatedOnUtc = DateTime.UtcNow;
            ProductCategories = new List<ProductCategory>();
        }

        public void UpdateDetails(string name, string description, int displayOrder, bool published)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));

            Name = name;
            Description = description;
            DisplayOrder = displayOrder;
            Published = published;
            UpdatedOnUtc = DateTime.UtcNow;
        }

    }
}
