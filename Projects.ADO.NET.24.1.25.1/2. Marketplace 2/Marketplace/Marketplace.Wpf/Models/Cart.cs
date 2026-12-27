using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.Models
{
    public class Cart
    {
        public List<OrderProductModel> Products { get; set; }

        public Cart(List<OrderProductModel> products)
        {
            Products = products;
        }
    }
}
