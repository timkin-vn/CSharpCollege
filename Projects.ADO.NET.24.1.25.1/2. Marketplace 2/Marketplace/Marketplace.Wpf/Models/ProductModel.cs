using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public Administrator Administrator { get; set; }
        public Product Product { get; set; }
        public DateTime Date { get; set; }
    }
}
