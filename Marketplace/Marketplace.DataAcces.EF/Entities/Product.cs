using System.Collections.Generic;

namespace Marketplace.DataAcces.EF.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        /// <summary>Артикул товара (SKU).</summary>
        public string Sku { get; set; }

        /// <summary>Бренд производителя.</summary>
        public string Brand { get; set; }

        /// <summary>URL главного изображения.</summary>
        public string ImageUrl { get; set; }

        public int CategoryId { get; set; }

        public ProductCategory Category { get; set; }

        public ICollection<ProductPrice> Prices { get; set; } = new List<ProductPrice>();

        public ICollection<ProductCount> Counts { get; set; } = new List<ProductCount>();
    }
}
