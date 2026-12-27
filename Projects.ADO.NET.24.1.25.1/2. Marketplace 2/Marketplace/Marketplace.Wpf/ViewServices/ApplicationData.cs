using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using System.Collections.ObjectModel;
using System.Linq;

namespace Marketplace.Wpf.ViewServices
{
    public class ApplicationData
    {
        public Client Client { get; set; }
        public bool IsAdmin { get; set; }
        
        public string AdminName { get; set; }

        public ObservableCollection<OrderProductDto> CartItems { get; } = new();

        public void AddToCart(ProductDto product, decimal currentPrice)
        {
            var existing = CartItems.FirstOrDefault(x => x.ProductId == product.Id);
            if (existing != null)
            {
                existing.Count++;
            }
            else
            {
                CartItems.Add(new OrderProductDto
                {
                    ProductId = product.Id,
                    Product = product,
                    Price = currentPrice,
                    Count = 1
                });
            }
        }

        public void ClearCart() => CartItems.Clear();
    }
}