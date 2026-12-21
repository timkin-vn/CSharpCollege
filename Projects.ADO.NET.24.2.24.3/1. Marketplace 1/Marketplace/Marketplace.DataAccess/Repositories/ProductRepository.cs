using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using NpgsqlTypes;
using System.Text;

namespace Marketplace.DataAccess.Repositories;

public class ProductRepository : IProductRepository
{
    public int CreateProduct(ProductDto productDto)
    {
        const string sql = """
            insert into "Products" ("Name", "Sku", "Description", "CategoryId", "IsActive", "CreatedAt", "UpdatedAt")
            values (@name, @sku, @description, @categoryId, @isActive, @now, @now)
            returning "Id"
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("name", NpgsqlDbType.Text, productDto.Name);
        command.AddParam("sku", NpgsqlDbType.Text, productDto.Sku);
        command.AddParam("description", NpgsqlDbType.Text, productDto.Description ?? string.Empty);
        command.AddParam("categoryId", NpgsqlDbType.Integer, productDto.Category.Id);
        command.AddParam("isActive", NpgsqlDbType.Boolean, productDto.IsActive);
        command.AddParam("now", NpgsqlDbType.Timestamp, DateTime.Now);

        return (int)command.ExecuteScalar()!;
    }

    public bool UpdateProduct(ProductDto productDto)
    {
        const string sql = """
            update "Products"
            set "Name" = @name, "Sku" = @sku, "Description" = @description,
                "CategoryId" = @categoryId, "IsActive" = @isActive, "UpdatedAt" = @now
            where "Id" = @id and "IsDeleted" = false
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("name", NpgsqlDbType.Text, productDto.Name);
        command.AddParam("sku", NpgsqlDbType.Text, productDto.Sku);
        command.AddParam("description", NpgsqlDbType.Text, productDto.Description ?? string.Empty);
        command.AddParam("categoryId", NpgsqlDbType.Integer, productDto.Category.Id);
        command.AddParam("isActive", NpgsqlDbType.Boolean, productDto.IsActive);
        command.AddParam("now", NpgsqlDbType.Timestamp, DateTime.Now);
        command.AddParam("id", NpgsqlDbType.Integer, productDto.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteProduct(int productId)
    {
        using var connection = Db.Open();
        using var transaction = connection.BeginTransaction();

        // ProductImages и ProductCharacteristics удаляются каскадом.
        foreach (var table in new[] { "ProductPrices", "ProductCounts" })
        {
            using var history = new NpgsqlCommand($"delete from \"{table}\" where \"ProductId\" = @id", connection, transaction);
            history.AddParam("id", NpgsqlDbType.Integer, productId);
            history.ExecuteNonQuery();
        }

        using var command = new NpgsqlCommand("""delete from "Products" where "Id" = @id""", connection, transaction);
        command.AddParam("id", NpgsqlDbType.Integer, productId);
        var deleted = command.ExecuteNonQuery() > 0;

        transaction.Commit();
        return deleted;
    }

    public bool SoftDeleteProduct(int productId)
    {
        const string sql = """
            update "Products" set "IsDeleted" = true, "IsActive" = false, "UpdatedAt" = @now where "Id" = @id
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("now", NpgsqlDbType.Timestamp, DateTime.Now);
        command.AddParam("id", NpgsqlDbType.Integer, productId);

        return command.ExecuteNonQuery() > 0;
    }

    public bool SetProductActive(int productId, bool isActive)
    {
        const string sql = """
            update "Products" set "IsActive" = @isActive, "UpdatedAt" = @now
            where "Id" = @id and "IsDeleted" = false
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("isActive", NpgsqlDbType.Boolean, isActive);
        command.AddParam("now", NpgsqlDbType.Timestamp, DateTime.Now);
        command.AddParam("id", NpgsqlDbType.Integer, productId);

        return command.ExecuteNonQuery() > 0;
    }

    public bool IsProductInOrders(int productId)
    {
        const string sql = """select exists (select 1 from "OrderProducts" where "ProductId" = @id)""";

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("id", NpgsqlDbType.Integer, productId);

        return (bool)command.ExecuteScalar()!;
    }

    public bool SkuExists(string sku, int excludeProductId)
    {
        const string sql = """
            select exists (select 1 from "Products" where lower("Sku") = lower(@sku) and "Id" <> @id)
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("sku", NpgsqlDbType.Text, sku);
        command.AddParam("id", NpgsqlDbType.Integer, excludeProductId);

        return (bool)command.ExecuteScalar()!;
    }

    public IEnumerable<ProductDto> GetAllProducts() => GetProducts(new ProductFilter());

    public IEnumerable<ProductDto> GetProductsByCategory(int categoryId) =>
        GetProducts(new ProductFilter { CategoryId = categoryId });

    public IEnumerable<ProductDto> GetProducts(ProductFilter filter)
    {
        var sql = new StringBuilder(ProductQueries.SelectList);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            sql.Append(""" and (p."Name" ilike @search or p."Sku" ilike @search or p."Description" ilike @search)""");
        }

        if (filter.CategoryId.HasValue)
        {
            sql.Append(""" and p."CategoryId" = @categoryId""");
        }

        if (filter.IsActive.HasValue)
        {
            sql.Append(""" and p."IsActive" = @isActive""");
        }

        if (filter.OnlyLowStock)
        {
            sql.Append(""" and coalesce(pc."Count", 0) <= @threshold""");
        }

        // Сортировка только из белого списка — никакой подстановки пользовательского текста в SQL.
        var column = filter.SortBy switch
        {
            ProductSortField.Name => "p.\"Name\"",
            ProductSortField.Sku => "p.\"Sku\"",
            ProductSortField.Price => "coalesce(pr.\"Price\", 0)",
            ProductSortField.Count => "coalesce(pc.\"Count\", 0)",
            ProductSortField.CreatedAt => "p.\"CreatedAt\"",
            _ => "p.\"UpdatedAt\"",
        };
        sql.Append($" order by {column} {(filter.Descending ? "desc" : "asc")}, p.\"Id\"");

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql.ToString(), connection);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            command.AddParam("search", NpgsqlDbType.Text, "%" + filter.Search.Trim() + "%");
        }

        if (filter.CategoryId.HasValue)
        {
            command.AddParam("categoryId", NpgsqlDbType.Integer, filter.CategoryId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            command.AddParam("isActive", NpgsqlDbType.Boolean, filter.IsActive.Value);
        }

        if (filter.OnlyLowStock)
        {
            command.AddParam("threshold", NpgsqlDbType.Integer, filter.LowStockThreshold);
        }

        var result = new List<ProductDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(ProductQueries.ReadListItem(reader));
        }

        return result;
    }

    public ProductDto? GetProductById(int productId)
    {
        const string selectQuery = """
            select
                p."Id", p."Name", p."Sku", p."Description", p."IsActive", p."CreatedAt", p."UpdatedAt",
                c."Id", c."Name"
            from
                "Products" p
                join "Categories" c on p."CategoryId" = c."Id"
            where
                p."Id" = @productId
            """;

        using var connection = Db.Open();
        ProductDto result;

        using (var command = new NpgsqlCommand(selectQuery, connection))
        {
            command.AddParam("productId", NpgsqlDbType.Integer, productId);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            result = new ProductDto
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Sku = reader.GetString(2),
                Description = reader.GetStringOrNull(3) ?? string.Empty,
                IsActive = reader.GetBoolean(4),
                CreatedAt = reader.GetDateTime(5),
                UpdatedAt = reader.GetDateTime(6),
                Category = new ProductCategoryDto { Id = reader.GetInt32(7), Name = reader.GetString(8) },
            };
        }

        var prices = new List<ProductPriceDto>();
        using (var command = new NpgsqlCommand(
            """select "Id", "Price", "Date" from "ProductPrices" where "ProductId" = @id order by "Date" desc, "Id" desc""",
            connection))
        {
            command.AddParam("id", NpgsqlDbType.Integer, productId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prices.Add(new ProductPriceDto
                {
                    Id = reader.GetInt32(0),
                    ProductId = productId,
                    Price = reader.GetDecimal(1),
                    Date = reader.GetDateTime(2),
                });
            }
        }

        var counts = new List<ProductCountDto>();
        using (var command = new NpgsqlCommand(
            """select "Id", "Count", "Date", "ChangeReason" from "ProductCounts" where "ProductId" = @id order by "Date" desc, "Id" desc""",
            connection))
        {
            command.AddParam("id", NpgsqlDbType.Integer, productId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                counts.Add(new ProductCountDto
                {
                    Id = reader.GetInt32(0),
                    ProductId = productId,
                    Count = reader.GetInt32(1),
                    Date = reader.GetDateTime(2),
                    ChangeReason = reader.GetStringOrNull(3) ?? string.Empty,
                });
            }
        }

        result.Prices = prices;
        result.Counts = counts;
        return result;
    }

    public IEnumerable<ProductCategoryDto> GetAllCategories()
    {
        const string selectQuery = """select "Id", "Name" from "Categories" order by "SortOrder", "Name" """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(selectQuery, connection);
        using var reader = command.ExecuteReader();

        var result = new List<ProductCategoryDto>();
        while (reader.Read())
        {
            result.Add(new ProductCategoryDto { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }

        return result;
    }

    public bool AddProductPrice(ProductPriceDto productPriceDto)
    {
        const string sql = """
            insert into "ProductPrices" ("ProductId", "Price", "Date") values (@productId, @price, @date)
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("productId", NpgsqlDbType.Integer, productPriceDto.ProductId);
        command.AddParam("price", NpgsqlDbType.Numeric, productPriceDto.Price);
        command.AddParam("date", NpgsqlDbType.Timestamp, productPriceDto.Date);

        return command.ExecuteNonQuery() > 0;
    }

    public bool AddProductCount(ProductCountDto productCountDto)
    {
        const string sql = """
            insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
            values (@productId, @count, @date, @reason)
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("productId", NpgsqlDbType.Integer, productCountDto.ProductId);
        command.AddParam("count", NpgsqlDbType.Integer, productCountDto.Count);
        command.AddParam("date", NpgsqlDbType.Timestamp, productCountDto.Date);
        command.AddParam("reason", NpgsqlDbType.Text, productCountDto.ChangeReason ?? string.Empty);

        return command.ExecuteNonQuery() > 0;
    }
}
