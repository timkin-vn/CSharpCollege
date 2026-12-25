using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Entities
{
    public class ProductCategory
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
    }
}
