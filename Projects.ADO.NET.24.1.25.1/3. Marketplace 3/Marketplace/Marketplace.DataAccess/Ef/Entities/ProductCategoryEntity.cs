using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Ef.Entities
{
    public class ProductCategoryEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}