using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using NpgsqlTypes;

namespace Marketplace.DataAccess.Repositories;

public class ProductMediaRepository : IProductMediaRepository
{
    public IEnumerable<ProductImageDto> GetImages(int productId)
    {
        const string sql = """
            select "Id", "Path", "IsMain", "SortOrder" from "ProductImages"
            where "ProductId" = @id order by "SortOrder", "Id"
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("id", NpgsqlDbType.Integer, productId);

        var result = new List<ProductImageDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new ProductImageDto
            {
                Id = reader.GetInt32(0),
                ProductId = productId,
                Path = reader.GetString(1),
                IsMain = reader.GetBoolean(2),
                SortOrder = reader.GetInt32(3),
            });
        }

        return result;
    }

    public void ReplaceImages(int productId, IEnumerable<ProductImageDto> images)
    {
        using var connection = Db.Open();
        using var transaction = connection.BeginTransaction();

        using (var delete = new NpgsqlCommand("""delete from "ProductImages" where "ProductId" = @id""", connection, transaction))
        {
            delete.AddParam("id", NpgsqlDbType.Integer, productId);
            delete.ExecuteNonQuery();
        }

        foreach (var image in images)
        {
            using var insert = new NpgsqlCommand(
                """
                insert into "ProductImages" ("ProductId", "Path", "IsMain", "SortOrder")
                values (@productId, @path, @isMain, @sortOrder)
                """, connection, transaction);
            insert.AddParam("productId", NpgsqlDbType.Integer, productId);
            insert.AddParam("path", NpgsqlDbType.Text, image.Path);
            insert.AddParam("isMain", NpgsqlDbType.Boolean, image.IsMain);
            insert.AddParam("sortOrder", NpgsqlDbType.Integer, image.SortOrder);
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    public IEnumerable<ProductCharacteristicDto> GetCharacteristics(int productId)
    {
        const string sql = """
            select "Id", "Name", "Value", "SortOrder" from "ProductCharacteristics"
            where "ProductId" = @id order by "SortOrder", "Id"
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("id", NpgsqlDbType.Integer, productId);

        var result = new List<ProductCharacteristicDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new ProductCharacteristicDto
            {
                Id = reader.GetInt32(0),
                ProductId = productId,
                Name = reader.GetString(1),
                Value = reader.GetString(2),
                SortOrder = reader.GetInt32(3),
            });
        }

        return result;
    }

    public void ReplaceCharacteristics(int productId, IEnumerable<ProductCharacteristicDto> characteristics)
    {
        using var connection = Db.Open();
        using var transaction = connection.BeginTransaction();

        using (var delete = new NpgsqlCommand("""delete from "ProductCharacteristics" where "ProductId" = @id""", connection, transaction))
        {
            delete.AddParam("id", NpgsqlDbType.Integer, productId);
            delete.ExecuteNonQuery();
        }

        foreach (var item in characteristics)
        {
            using var insert = new NpgsqlCommand(
                """
                insert into "ProductCharacteristics" ("ProductId", "Name", "Value", "SortOrder")
                values (@productId, @name, @value, @sortOrder)
                """, connection, transaction);
            insert.AddParam("productId", NpgsqlDbType.Integer, productId);
            insert.AddParam("name", NpgsqlDbType.Text, item.Name);
            insert.AddParam("value", NpgsqlDbType.Text, item.Value);
            insert.AddParam("sortOrder", NpgsqlDbType.Integer, item.SortOrder);
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}
