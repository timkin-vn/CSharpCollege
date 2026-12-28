using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace Marketplace.Tests.Services
{
    [TestFixture]
    public class OrderServiceTests
    {
        private Mock<IOrderRepository> _orderRepo = null!;
        private Mock<IProductRepository> _productRepo = null!;
        private OrderService _sut = null!;

        [SetUp]
        public void SetUp()
        {
            _orderRepo = new Mock<IOrderRepository>();
            _productRepo = new Mock<IProductRepository>();
            _sut = new OrderService(_orderRepo.Object, _productRepo.Object);
        }

        // AddProductToOrder

        [Test]
        public void AddProductToOrder_StockSufficient_NoExistingInOrder_AddsProduct()
        {
            // Arrange
            var product = MakeProduct(id: 1, stock: 10);
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>());

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);
            _orderRepo.Setup(r => r.AddProductToOrder(It.IsAny<OrderProductDto>())).Returns(42);

            // Act
            var result = _sut.AddProductToOrder(new OrderProduct
            {
                OrderId = 100,
                ProductId = 1,
                Count = 5,
                Price = 50m,
            });

            // Assert
            Assert.That(result, Is.EqualTo(42));
            _orderRepo.Verify(r => r.AddProductToOrder(
                It.Is<OrderProductDto>(d => d.Count == 5 && d.ProductId == 1 && d.OrderId == 100)),
                Times.Once);
        }

        [Test]
        public void AddProductToOrder_ExactStock_Allowed()
        {
            var product = MakeProduct(id: 1, stock: 5);
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>());

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);
            _orderRepo.Setup(r => r.AddProductToOrder(It.IsAny<OrderProductDto>())).Returns(1);

            var result = _sut.AddProductToOrder(new OrderProduct
            {
                OrderId = 100,
                ProductId = 1,
                Count = 5,
                Price = 10m,
            });

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void AddProductToOrder_ExceedsStock_Throws()
        {
            var product = MakeProduct(id: 1, stock: 3);
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>());

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);

            var ex = Assert.Throws<InvalidOperationException>(() =>
                _sut.AddProductToOrder(new OrderProduct
                {
                    OrderId = 100,
                    ProductId = 1,
                    Count = 4,
                    Price = 10m,
                }));

            Assert.That(ex!.Message, Does.Contain("Insufficient stock"));
            _orderRepo.Verify(r => r.AddProductToOrder(It.IsAny<OrderProductDto>()), Times.Never);
        }

        [Test]
        public void AddProductToOrder_ExistingInOrderPlusNewExceedsStock_Throws()
        {
            // stock=7, уже в заказе 5, добавляем 3 -> 8 > 7
            var product = MakeProduct(id: 1, stock: 7);
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>
            {
                new() { ProductId = 1, OrderId = 100, Count = 5, Price = 10m },
            });

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);

            Assert.Throws<InvalidOperationException>(() =>
                _sut.AddProductToOrder(new OrderProduct
                {
                    OrderId = 100,
                    ProductId = 1,
                    Count = 3,
                    Price = 10m,
                }));

            _orderRepo.Verify(r => r.AddProductToOrder(It.IsAny<OrderProductDto>()), Times.Never);
        }

        [Test]
        public void AddProductToOrder_ExistingDifferentProducts_OnlySameProductCounts()
        {
            // stock=5, уже в заказе есть другой товар (ProductId=2, Count=4) - не влияет
            var product = MakeProduct(id: 1, stock: 5);
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>
            {
                new() { ProductId = 2, OrderId = 100, Count = 4, Price = 10m },
            });

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);
            _orderRepo.Setup(r => r.AddProductToOrder(It.IsAny<OrderProductDto>())).Returns(7);

            var result = _sut.AddProductToOrder(new OrderProduct
            {
                OrderId = 100,
                ProductId = 1,
                Count = 5,
                Price = 10m,
            });

            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void AddProductToOrder_ProductNotFound_Throws()
        {
            _productRepo.Setup(r => r.GetProductById(It.IsAny<int>())).Returns((ProductDto)null!);

            Assert.Throws<InvalidOperationException>(() =>
                _sut.AddProductToOrder(new OrderProduct
                {
                    OrderId = 100,
                    ProductId = 1,
                    Count = 1,
                    Price = 10m,
                }));
        }

        [Test]
        public void AddProductToOrder_NoCounts_StockZero_ThrowsWhenAddingPositive()
        {
            var product = MakeProduct(id: 1, stock: 0, noCounts: true);
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>());

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);

            Assert.Throws<InvalidOperationException>(() =>
                _sut.AddProductToOrder(new OrderProduct
                {
                    OrderId = 100,
                    ProductId = 1,
                    Count = 1,
                    Price = 10m,
                }));
        }

        [Test]
        public void AddProductToOrder_MultipleCountEntries_UsesLastAsCurrentStock()
        {
            // История остатков: 3 -> 10 -> 2 (актуально 2)
            var product = MakeProduct(id: 1, stock: 2);
            product.Counts = new List<ProductCountDto>
            {
                new() { ProductId = 1, Count = 3 },
                new() { ProductId = 1, Count = 10 },
                new() { ProductId = 1, Count = 2 }, // последняя = текущий остаток
            };
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>());

            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);

            Assert.Throws<InvalidOperationException>(() =>
                _sut.AddProductToOrder(new OrderProduct
                {
                    OrderId = 100,
                    ProductId = 1,
                    Count = 3,
                    Price = 10m,
                }));
        }

        // AddOrderStatus

        [Test]
        public void AddOrderStatus_NotCreated_DoesNotValidateStock()
        {
            var orderStatus = new OrderStatus
            {
                OrderId = 100,
                Date = DateTime.UtcNow,
                Status = new Status
                {
                    Id = 2,
                    StatusText = "Processing",
                    StatusValue = OrderStatusEnum.ProcessingSubmitted,
                },
            };
            _orderRepo.Setup(r => r.AddOrderStatus(It.IsAny<OrderStatusDto>())).Returns(1);

            var id = _sut.AddOrderStatus(orderStatus);

            Assert.That(id, Is.EqualTo(1));
            _productRepo.Verify(r => r.GetProductById(It.IsAny<int>()), Times.Never);
        }

        [Test]
        public void AddOrderStatus_Created_StockSufficient_Succeeds()
        {
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>
            {
                new() { ProductId = 1, OrderId = 100, Count = 3, Price = 10m },
            });
            var product = MakeProduct(id: 1, stock: 5);

            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);
            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);
            _orderRepo.Setup(r => r.AddOrderStatus(It.IsAny<OrderStatusDto>())).Returns(99);

            var id = _sut.AddOrderStatus(new OrderStatus
            {
                OrderId = 100,
                Date = DateTime.UtcNow,
                Status = new Status { Id = 1, StatusText = "Created", StatusValue = OrderStatusEnum.Created },
            });

            Assert.That(id, Is.EqualTo(99));
        }

        [Test]
        public void AddOrderStatus_Created_StockInsufficient_Throws()
        {
            var order = MakeOrder(id: 100, products: new List<OrderProductDto>
            {
                new() { ProductId = 1, OrderId = 100, Count = 10, Price = 10m },
            });
            var product = MakeProduct(id: 1, stock: 5);

            _orderRepo.Setup(r => r.GetOrder(100)).Returns(order);
            _productRepo.Setup(r => r.GetProductById(1)).Returns(product);

            Assert.Throws<InvalidOperationException>(() =>
                _sut.AddOrderStatus(new OrderStatus
                {
                    OrderId = 100,
                    Date = DateTime.UtcNow,
                    Status = new Status { Id = 1, StatusText = "Created", StatusValue = OrderStatusEnum.Created },
                }));

            _orderRepo.Verify(r => r.AddOrderStatus(It.IsAny<OrderStatusDto>()), Times.Never);
        }

        // CreateOrder

        [Test]
        public void CreateOrder_WithProductsAllInStock_CreatesOrder()
        {
            var order = new Order
            {
                ClientId = 1,
                CreatedAt = DateTime.UtcNow,
                TotalCost = 100m,
                Products = new List<OrderProduct>
                {
                    new() { ProductId = 1, Count = 2, Price = 50m },
                },
            };
            _productRepo.Setup(r => r.GetProductById(1)).Returns(MakeProduct(1, stock: 5));
            _orderRepo.Setup(r => r.CreateOrder(It.IsAny<OrderDto>())).Returns(77);

            var id = _sut.CreateOrder(order);

            Assert.That(id, Is.EqualTo(77));
        }

        [Test]
        public void CreateOrder_WithProductsExceedingStock_Throws()
        {
            var order = new Order
            {
                ClientId = 1,
                CreatedAt = DateTime.UtcNow,
                TotalCost = 100m,
                Products = new List<OrderProduct>
                {
                    new() { ProductId = 1, Count = 99, Price = 50m },
                },
            };
            _productRepo.Setup(r => r.GetProductById(1)).Returns(MakeProduct(1, stock: 5));

            Assert.Throws<InvalidOperationException>(() => _sut.CreateOrder(order));
            _orderRepo.Verify(r => r.CreateOrder(It.IsAny<OrderDto>()), Times.Never);
        }

        // Helpers

        private static ProductDto MakeProduct(int id, int stock, bool noCounts = false)
        {
            return new ProductDto
            {
                Id = id,
                Name = $"Product {id}",
                Description = "desc",
                Category = new ProductCategoryDto { Id = 1, CategoryName = "Cat" },
                Prices = new List<ProductPriceDto>(),
                Counts = noCounts
                    ? new List<ProductCountDto>()
                    : new List<ProductCountDto> { new() { ProductId = id, Count = stock } },
            };
        }

        private static OrderDto MakeOrder(int id, List<OrderProductDto> products)
        {
            return new OrderDto
            {
                Id = id,
                ClientId = 1,
                CreatedAt = DateTime.UtcNow,
                TotalCost = 0m,
                Products = products,
                Statuses = new List<OrderStatusDto>(),
            };
        }
    }
}