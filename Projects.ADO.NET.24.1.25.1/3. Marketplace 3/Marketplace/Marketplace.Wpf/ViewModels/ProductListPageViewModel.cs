using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Helpers;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class ProductListPageViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ApplicationData _applicationData;

        private readonly List<OrderProductModel> _orderProducts;

        public ProductListPageViewModel()
        {
            
        }

        public ProductListPageViewModel(
            IProductService productService,
            IOrderService orderService,
            ApplicationData applicationData)
        {
            _productService = productService;
            _orderService = orderService;
            _applicationData = applicationData;
            _orderProducts = new List<OrderProductModel>();
        }
        public Action<ProductPage> GoToPage { get; set; }
        public ObservableCollection<Common.BusinessModels.Product> Products
        {
            get
            {
                if( _productService == null ) return new ObservableCollection<Product>();
                return new ObservableCollection<Common.BusinessModels.Product>(
                    _productService.GetAllProducts()
                );
            }
        }
        private ProductCommand _goToProductCommand;
        public ProductCommand GoToProductCommand => _goToProductCommand ??= new ProductCommand(GoToProduct);
        private void GoToProduct(Product p)
        {
            var productPage = new ProductPage(new ProductPageViewModel(
                _productService, _applicationData, p
            ));
            GoToPage?.Invoke( productPage );
        }
        /* private ProductCommand _checkoutCommand;
        public ProductCommand CheckoutCommand => _checkoutCommand ??= new ProductCommand(Checkout);
        private void Checkout(Product p)
        {
            var price = p.Prices?.FirstOrDefault()?.Price ?? 0;
            var count = p.Counts?.Sum(c => c.Count) ?? 0;
            var status = OrderStatusEnum.Created;
            var statusText = EnumHelper.GetDescription(status);
            if (p is null || _applicationData is null || _applicationData.Client is null) return;
            var order = new Order
            {
                Client = _applicationData.Client,
                ClientId = _applicationData.Client.Id,
                Products = [
                    new() {
                        ProductId = p.Id,
                        Product = p,
                        Count = count,
                        Price = price
                    }
                    ],
                Statuses = [
                    new() {
                        Status = new() {
                            StatusText = statusText,
                            StatusValue = status,
                            Id = (int)status + 1
                        }
                    }
                    ],
                CreatedAt = DateTime.Now,
            };
            _orderService.CreateOrder( order );
        } */
        private ProductCommand _addToCart;
        public ProductCommand AddToCart => _addToCart ??= new ProductCommand(AddToCartFunction, p =>
        {
            var count = p.Counts?.Sum(c => c.Count) ?? 0;
            var orderProduct = _orderProducts.FirstOrDefault(op => op == p);
            if (orderProduct is null) return count > 0;
            return orderProduct.Count < count;
        });

        private void AddToCartFunction(Product product)
        {
            var orderProduct = _orderProducts.FirstOrDefault(op => op == product);
            // Debug.WriteLine(_orderProducts.Count);
            if( orderProduct is null )
            {
                _orderProducts.Add(new(product));
                RemoveFromCart.OnCanExecuteChanged();
                AddToCart.OnCanExecuteChanged();
                CreateOrder.OnCanExecuteChanged();
                return;
            }
            // Debug.WriteLine(orderProduct.Count);
            orderProduct?.Increase();
            RemoveFromCart.OnCanExecuteChanged();
            AddToCart.OnCanExecuteChanged();
            CreateOrder.OnCanExecuteChanged();
        }
        private ProductCommand _removeFromCart;
        public ProductCommand RemoveFromCart => _removeFromCart ??= new ProductCommand(RemoveFromCartFunction, p =>
        {
            var orderProduct = _orderProducts.FirstOrDefault(op => op == p);
            return orderProduct is not null;
        });
        private void RemoveFromCartFunction(Product product)
        {
            var orderProduct = _orderProducts.FirstOrDefault(op => op == product);
            // Debug.WriteLine(_orderProducts.Count);
            if (orderProduct is null)
            {
                RemoveFromCart.OnCanExecuteChanged();
                AddToCart.OnCanExecuteChanged();
                CreateOrder.OnCanExecuteChanged();
                return;
            }
            if(orderProduct.Count == 1)
            {
                _orderProducts.Remove(orderProduct);
                RemoveFromCart.OnCanExecuteChanged();
                AddToCart.OnCanExecuteChanged();
                CreateOrder.OnCanExecuteChanged();
                return;
            }
            orderProduct.Decrease();
            RemoveFromCart.OnCanExecuteChanged();
            AddToCart.OnCanExecuteChanged();
            CreateOrder.OnCanExecuteChanged();
        }
        private RelayCommand _createOrder;
        public RelayCommand CreateOrder => _createOrder ??= new RelayCommand(() =>
        {
            var cart = new Cart(_orderProducts);
            CreateOrderFunction(cart);
            _orderProducts.Clear();
            RemoveFromCart.OnCanExecuteChanged();
            AddToCart.OnCanExecuteChanged();
            CreateOrder.OnCanExecuteChanged();
        }, () =>
        {
            if (_orderProducts is null) return false;
            return _orderProducts.Count > 0;
        });

        private void CreateOrderFunction(Cart cart)
        {
            if (_applicationData is null || _applicationData.Client is null) return;

            var products = cart.Products;
            var order = new Order
            {
                Client = _applicationData.Client,
                ClientId = _applicationData.Client.Id,
                Products = products.Select(op =>
                {
                    var product = op.Product;
                    var price = product.Prices.Sum(s => s.Price);
                    var count = product.Counts.Sum(s => s.Count);
                    return new OrderProduct
                    {
                        Product = product,
                        ProductId = product.Id,
                        Price = price,
                        Count = count,
                    };
                }),
                Statuses = [
                    new OrderStatus {
                        Status = new OrderEnumConverter(OrderStatusEnum.Created)
                    }
                    ],
                TotalCost = products.Sum(p => p.Product.Prices.Sum(s => s.Price)),
                CreatedAt = DateTime.Now,
            };
            if (_orderService is null) return;
            var orders = _orderService.GetOrdersByClientId(_applicationData.Client.Id);
            var WasCreated = orders.Any(o =>
            {
                return o.Statuses.Last().Status.StatusValue == OrderStatusEnum.Created;
            });
            if(WasCreated)
            {
                return;
            }
            _orderService.CreateOrder(order);
        }
    }
}
