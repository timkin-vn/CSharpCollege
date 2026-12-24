using System.Collections.Generic;

namespace Marketplace.Common.Dtos
{
    public class ProductCategoryDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int? ParentId { get; set; }

        public int? ParentCategoryId { get; set; }

        public IEnumerable<ProductCategoryDto> Children { get; set; }

        public bool IsRoot => ParentId == null;
    }
}