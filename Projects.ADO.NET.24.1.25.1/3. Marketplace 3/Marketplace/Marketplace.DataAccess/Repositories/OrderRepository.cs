using Dapper;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private static NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());

        public int CreateOrder(OrderDto orderDto)
        {
            const string sql = """
                insert into "Orders" ("ClientId", "Created", "TotalCost")
                values (@ClientId, @CreatedAt, @TotalCost)
                returning "Id"
                """;

            using var connection = CreateConnection();
            return connection.ExecuteScalar<int>(sql, orderDto);
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            const string sql = """
                update "Orders"
                set "ClientId" = @ClientId,
                    "Created" = @CreatedAt,
                    "TotalCost" = @TotalCost
                where "Id" = @Id
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, orderDto) == 1;
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Блокируем строку товара - сериализуем проверку остатков по одному товару
                var productExists = connection.ExecuteScalar<int?>(
                    """select "Id" from "Products" where "Id" = @productId for update""",
                    new { productId = orderProductDto.ProductId }, transaction);

                if (productExists == null)
                    throw new InvalidOperationException(
                        $"Product {orderProductDto.ProductId} not found.");

                // Текущий остаток = последняя запись в ProductCounts
                var stock = GetCurrentStock(connection, transaction, orderProductDto.ProductId);

                // Сколько этого товара уже в этом заказе
                var alreadyInOrder = connection.ExecuteScalar<int>(
                    """
                    select coalesce(sum("Count"), 0)
                    from "OrderProducts"
                    where "OrderId" = @orderId and "ProductId" = @productId
                    """,
                    new { orderId = orderProductDto.OrderId, productId = orderProductDto.ProductId },
                    transaction);

                var requestedTotal = alreadyInOrder + orderProductDto.Count;
                if (requestedTotal > stock)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product {orderProductDto.ProductId}. " +
                        $"Available: {stock}, already in order: {alreadyInOrder}, requested: {orderProductDto.Count}.");
                }

                var id = connection.ExecuteScalar<int>(
                    """
                    insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price")
                    values (@OrderId, @ProductId, @Count, @Price)
                    returning "Id"
                    """,
                    orderProductDto, transaction);

                transaction.Commit();
                return id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var existing = connection.QuerySingleOrDefault<OrderProductDto>(
                    """select "Id", "OrderId", "ProductId", "Count", "Price" from "OrderProducts" where "Id" = @Id""",
                    new { orderProductDto.Id }, transaction);

                if (existing == null)
                {
                    transaction.Rollback();
                    return false;
                }

                // Если количество увеличивается - проверяем остаток
                if (orderProductDto.Count > existing.Count)
                {
                    var stock = GetCurrentStock(connection, transaction, orderProductDto.ProductId);
                    var alreadyInOrder = connection.ExecuteScalar<int>(
                        """
                        select coalesce(sum("Count"), 0)
                        from "OrderProducts"
                        where "OrderId" = @orderId and "ProductId" = @productId and "Id" <> @currentId
                        """,
                        new
                        {
                            orderId = orderProductDto.OrderId,
                            productId = orderProductDto.ProductId,
                            currentId = orderProductDto.Id,
                        },
                        transaction);

                    if (alreadyInOrder + orderProductDto.Count > stock)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for product {orderProductDto.ProductId}. " +
                            $"Available: {stock}, in order: {alreadyInOrder}, requested: {orderProductDto.Count}.");
                    }
                }

                connection.Execute(
                    """
                    update "OrderProducts"
                    set "ProductId" = @ProductId, "Count" = @Count, "Price" = @Price
                    where "Id" = @Id
                    """,
                    orderProductDto, transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            const string sql = """delete from "OrderProducts" where "Id" = @orderProductId""";

            using var connection = CreateConnection();
            return connection.Execute(sql, new { orderProductId }) == 1;
        }

        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            if (orderStatusDto.Status == null)
                throw new ArgumentException("Status must be set", nameof(orderStatusDto));

            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // При переходе в статус "Created" перепроверяем все товары заказа
                if (orderStatusDto.Status.StatusValue == OrderStatusEnum.Created)
                {
                    ValidateOrderStock(connection, transaction, orderStatusDto.OrderId);
                }

                var id = connection.ExecuteScalar<int>(
                    """
                    insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
                    values (@OrderId, @StatusId, @Date)
                    returning "Id"
                    """,
                    new
                    {
                        orderStatusDto.OrderId,
                        StatusId = orderStatusDto.Status.Id,
                        orderStatusDto.Date,
                    },
                    transaction);

                transaction.Commit();
                return id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public OrderDto GetOrder(int orderId)
        {
            using var connection = CreateConnection();
            return LoadOrders(connection,
                whereSql: """where o."Id" = @orderId""",
                parameters: new { orderId }).FirstOrDefault()!;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            using var connection = CreateConnection();
            return LoadOrders(connection,
                whereSql: """where o."ClientId" = @clientId""",
                parameters: new { clientId });
        }

        private static int GetCurrentStock(NpgsqlConnection connection, NpgsqlTransaction transaction, int productId)
        {
            return connection.ExecuteScalar<int>(
                """
                select coalesce(
                    (select "Count" from "ProductCounts"
                     where "ProductId" = @productId
                     order by "Id" desc
                     limit 1), 0)
                """,
                new { productId }, transaction);
        }

        private static void ValidateOrderStock(NpgsqlConnection connection, NpgsqlTransaction transaction, int orderId)
        {
            var products = connection.Query<OrderProductDto>(
                """
                select "Id", "OrderId", "ProductId", "Count", "Price"
                from "OrderProducts"
                where "OrderId" = @orderId
                """,
                new { orderId }, transaction).ToList();

            foreach (var op in products)
            {
                var stock = GetCurrentStock(connection, transaction, op.ProductId);
                if (op.Count > stock)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product {op.ProductId}. " +
                        $"Available: {stock}, in order: {op.Count}.");
                }
            }
        }

        private static List<OrderDto> LoadOrders(
            NpgsqlConnection connection,
            string whereSql,
            object parameters)
        {
            var ordersQuery = $"""
                select
                    o."Id", o."Created", o."TotalCost",
                    c."Id" as "ClientId", c."Login", c."FirstName", c."LastName", c."Address"
                from "Orders" o
                join "Clients" c on o."ClientId" = c."Id"
                {whereSql}
                order by o."Id"
                """;

            var orders = connection.Query<OrderDto, ClientDto, OrderDto>(
                ordersQuery,
                (order, client) =>
                {
                    order.ClientId = client.Id;
                    order.Client = client;
                    return order;
                },
                parameters,
                splitOn: "ClientId").ToList();

            if (orders.Count == 0)
                return orders;

            var orderIds = orders.Select(o => o.Id).ToArray();

            var productsByOrder = LoadOrderProducts(connection, orderIds);
            var statusesByOrder = LoadOrderStatuses(connection, orderIds);

            foreach (var order in orders)
            {
                order.Products = productsByOrder.GetValueOrDefault(order.Id, new List<OrderProductDto>());
                order.Statuses = statusesByOrder.GetValueOrDefault(order.Id, new List<OrderStatusDto>());
            }

            return orders;
        }

        private static Dictionary<int, List<OrderProductDto>> LoadOrderProducts(
            NpgsqlConnection connection, int[] orderIds)
        {
            var rows = connection.Query<OrderProductRow>(
                """
                select
                    op."Id" as "OrderProductId",
                    op."OrderId",
                    op."ProductId",
                    op."Count",
                    op."Price",
                    p."Name" as "ProductName",
                    p."Description" as "ProductDescription",
                    c."Id" as "CategoryId",
                    c."Name" as "CategoryName"
                from "OrderProducts" op
                join "Products" p on op."ProductId" = p."Id"
                join "Categories" c on p."CategoryId" = c."Id"
                where op."OrderId" = any(@orderIds)
                order by op."Id"
                """,
                new { orderIds }).ToList();

            return rows.GroupBy(r => r.OrderId).ToDictionary(
                g => g.Key,
                g => g.Select(r => new OrderProductDto
                {
                    Id = r.OrderProductId,
                    OrderId = r.OrderId,
                    ProductId = r.ProductId,
                    Count = r.Count,
                    Price = r.Price,
                    Product = new ProductDto
                    {
                        Id = r.ProductId,
                        Name = r.ProductName,
                        Description = r.ProductDescription,
                        Category = new ProductCategoryDto
                        {
                            Id = r.CategoryId,
                            CategoryName = r.CategoryName,
                        },
                        Prices = new List<ProductPriceDto>(),
                        Counts = new List<ProductCountDto>(),
                    },
                }).ToList());
        }

        private static Dictionary<int, List<OrderStatusDto>> LoadOrderStatuses(
            NpgsqlConnection connection, int[] orderIds)
        {
            var rows = connection.Query<OrderStatusRow>(
                """
                select
                    os."Id",
                    os."OrderId",
                    os."Date",
                    s."Id" as "StatusId",
                    s."StatusText",
                    s."StatusValue"
                from "OrderStatuses" os
                join "Statuses" s on os."StatusId" = s."Id"
                where os."OrderId" = any(@orderIds)
                order by os."Id"
                """,
                new { orderIds }).ToList();

            return rows.GroupBy(r => r.OrderId).ToDictionary(
                g => g.Key,
                g => g.Select(r => new OrderStatusDto
                {
                    Id = r.Id,
                    OrderId = r.OrderId,
                    Date = r.Date,
                    Status = new StatusDto
                    {
                        Id = r.StatusId,
                        StatusText = r.StatusText,
                        StatusValue = r.StatusValue,
                    },
                }).ToList());
        }

        private class OrderProductRow
        {
            public int OrderProductId { get; set; }
            public int OrderId { get; set; }
            public int ProductId { get; set; }
            public int Count { get; set; }
            public decimal Price { get; set; }
            public string ProductName { get; set; } = null!;
            public string ProductDescription { get; set; } = null!;
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = null!;
        }

        private class OrderStatusRow
        {
            public int Id { get; set; }
            public int OrderId { get; set; }
            public DateTime Date { get; set; }
            public int StatusId { get; set; }
            public string StatusText { get; set; } = null!;
            public OrderStatusEnum StatusValue { get; set; }
        }
    }
}