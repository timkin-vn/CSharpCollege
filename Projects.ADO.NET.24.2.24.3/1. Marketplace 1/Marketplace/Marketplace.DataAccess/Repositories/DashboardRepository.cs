using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using NpgsqlTypes;

namespace Marketplace.DataAccess.Repositories;

public class DashboardRepository : IDashboardRepository
{
    public DashboardStatsDto GetStats(int lowStockThreshold, int recentCount)
    {
        var result = new DashboardStatsDto();

        const string countsSql = """
            select
                (select count(*) from "Categories"),
                (select count(*) from "Products" where "IsDeleted" = false),
                (select count(*) from "Products" where "IsDeleted" = false and "IsActive" = true),
                (select count(*) from "Products" where "IsDeleted" = false and "IsActive" = false)
            """;

        using var connection = Db.Open();

        using (var command = new NpgsqlCommand(countsSql, connection))
        using (var reader = command.ExecuteReader())
        {
            reader.Read();
            result.CategoriesCount = (int)reader.GetInt64(0);
            result.ProductsCount = (int)reader.GetInt64(1);
            result.ActiveProductsCount = (int)reader.GetInt64(2);
            result.InactiveProductsCount = (int)reader.GetInt64(3);
        }

        result.LowStockProducts = ReadList(connection,
            ProductQueries.SelectList + """
             and p."IsActive" = true and coalesce(pc."Count", 0) <= @threshold
            order by coalesce(pc."Count", 0), p."Name"
            limit @limit
            """, lowStockThreshold, recentCount * 2);

        result.RecentlyAddedProducts = ReadList(connection,
            ProductQueries.SelectList + """
             order by p."CreatedAt" desc, p."Id" desc limit @limit
            """, lowStockThreshold, recentCount);

        result.RecentlyUpdatedProducts = ReadList(connection,
            ProductQueries.SelectList + """
             order by p."UpdatedAt" desc, p."Id" desc limit @limit
            """, lowStockThreshold, recentCount);

        return result;
    }

    private static List<ProductDto> ReadList(NpgsqlConnection connection, string sql, int threshold, int limit)
    {
        var list = new List<ProductDto>();

        using var command = new NpgsqlCommand(sql, connection);
        if (sql.Contains("@threshold"))
        {
            command.AddParam("threshold", NpgsqlDbType.Integer, threshold);
        }

        command.AddParam("limit", NpgsqlDbType.Integer, limit);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(ProductQueries.ReadListItem(reader));
        }

        return list;
    }
}
