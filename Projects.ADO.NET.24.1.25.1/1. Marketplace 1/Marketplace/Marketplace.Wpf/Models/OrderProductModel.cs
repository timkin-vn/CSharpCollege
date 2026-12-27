using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.Models
{
    public class OrderProductModel
    {
        public Product Product { get; set; }
        public OrderProductModel(Product product)
        {
            Product = product;
            Count = 1;
        }
        public int Count { get; set; }

        public void Increase() => Count++;
        public void Decrease() => Count--;


        public static bool operator ==(OrderProductModel left, Product right)
        {
            if (left is null || right is null) return false;
            if (right is null) return false;
            return left.Product == right;
        }
        public static bool operator !=(OrderProductModel left, Product right) => !(left == right);
    }
}
