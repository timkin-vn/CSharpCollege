using Marketplace.Common.Dtos;
using Npgsql;

namespace Marketplace.DataAccess.Infrastructure;

/// <summary>
/// Общий запрос «список товаров с последней ценой и остатком».
/// Используется и дашбордом, и списком товаров. Порядок колонок фиксирован (см. ReadListItem).
/// Запрос заканчивается условием where, поэтому дополнительные условия добавляются через " and ...".
/// </summary>
internal static class ProductQueries
{
    public const string SelectList = """
        select
            p."Id", p."Name", p."Sku", p."Description", p."IsActive", p."CreatedAt", p."UpdatedAt",
            c."Id", c."Name",
            coalesce(pr."Price", 0), coalesce(pc."Count", 0)
        from
            "Products" p
            join "Categories" c on c."Id" = p."CategoryId"
            left join lateral (
                select x."Price" from "ProductPrices" x
                where x."ProductId" = p."Id"
                order by x."Date" desc, x."Id" desc limit 1) pr on true
            left join lateral (
                select x."Count" from "ProductCounts" x
                where x."ProductId" = p."Id"
                order by x."Date" desc, x."Id" desc limit 1) pc on true
        where
            p."IsDeleted" = false
        """;

    public static ProductDto ReadListItem(NpgsqlDataReader reader)
    {
        var id = reader.GetInt32(0);
        var updatedAt = reader.GetDateTime(6);

        return new ProductDto
        {
            Id = id,
            Name = reader.GetString(1),
            Sku = reader.GetString(2),
            Description = reader.GetStringOrNull(3) ?? string.Empty,
            IsActive = reader.GetBoolean(4),
            CreatedAt = reader.GetDateTime(5),
            UpdatedAt = updatedAt,
            Category = new ProductCategoryDto { Id = reader.GetInt32(7), Name = reader.GetString(8) },
            Prices = new List<ProductPriceDto>
            {
                new ProductPriceDto { ProductId = id, Price = reader.GetDecimal(9), Date = updatedAt },
            },
            Counts = new List<ProductCountDto>
            {
                new ProductCountDto { ProductId = id, Count = reader.GetInt32(10), Date = updatedAt },
            },
        };
    }
}
