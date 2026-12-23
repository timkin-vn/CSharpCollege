using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using NpgsqlTypes;

namespace Marketplace.DataAccess.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private const string SelectColumns = """
        select
            c."Id", c."Name", c."Description", c."ImagePath", c."IsActive", c."SortOrder",
            (select count(*) from "Products" p where p."CategoryId" = c."Id" and p."IsDeleted" = false)
        from
            "Categories" c
        """;

    public IEnumerable<ProductCategoryDto> GetAll(string? search, bool? isActive)
    {
        var sql = SelectColumns + """

            where
                (@search is null or c."Name" ilike '%' || @search || '%' or c."Description" ilike '%' || @search || '%')
                and (@isActive is null or c."IsActive" = @isActive)
            order by c."SortOrder", c."Name"
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("search", NpgsqlDbType.Text, string.IsNullOrWhiteSpace(search) ? null : search.Trim());
        command.AddParam("isActive", NpgsqlDbType.Boolean, isActive);

        var result = new List<ProductCategoryDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Read(reader));
        }

        return result;
    }

    public ProductCategoryDto? GetById(int id)
    {
        var sql = SelectColumns + """

            where c."Id" = @id
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("id", NpgsqlDbType.Integer, id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public int Create(ProductCategoryDto category)
    {
        const string sql = """
            insert into "Categories" ("Name", "Description", "ImagePath", "IsActive", "SortOrder")
            values (@name, @description, @imagePath, @isActive, @sortOrder)
            returning "Id"
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        AddFields(command, category);

        return (int)command.ExecuteScalar()!;
    }

    public bool Update(ProductCategoryDto category)
    {
        const string sql = """
            update "Categories"
            set "Name" = @name, "Description" = @description, "ImagePath" = @imagePath,
                "IsActive" = @isActive, "SortOrder" = @sortOrder
            where "Id" = @id
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        AddFields(command, category);
        command.AddParam("id", NpgsqlDbType.Integer, category.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool SetActive(int id, bool isActive)
    {
        const string sql = """update "Categories" set "IsActive" = @isActive where "Id" = @id""";

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("isActive", NpgsqlDbType.Boolean, isActive);
        command.AddParam("id", NpgsqlDbType.Integer, id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        const string sql = """delete from "Categories" where "Id" = @id""";

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("id", NpgsqlDbType.Integer, id);

        return command.ExecuteNonQuery() > 0;
    }

    public int CountProducts(int categoryId)
    {
        const string sql = """select count(*) from "Products" where "CategoryId" = @id""";

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("id", NpgsqlDbType.Integer, categoryId);

        return (int)(long)command.ExecuteScalar()!;
    }

    public bool NameExists(string name, int excludeId)
    {
        const string sql = """
            select exists (
                select 1 from "Categories" where lower("Name") = lower(@name) and "Id" <> @id)
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("name", NpgsqlDbType.Text, name);
        command.AddParam("id", NpgsqlDbType.Integer, excludeId);

        return (bool)command.ExecuteScalar()!;
    }

    private static void AddFields(NpgsqlCommand command, ProductCategoryDto category)
    {
        command.AddParam("name", NpgsqlDbType.Text, category.Name);
        command.AddParam("description", NpgsqlDbType.Text, category.Description ?? string.Empty);
        command.AddParam("imagePath", NpgsqlDbType.Text, category.ImagePath);
        command.AddParam("isActive", NpgsqlDbType.Boolean, category.IsActive);
        command.AddParam("sortOrder", NpgsqlDbType.Integer, category.SortOrder);
    }

    private static ProductCategoryDto Read(NpgsqlDataReader reader)
    {
        return new ProductCategoryDto
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.GetStringOrNull(2) ?? string.Empty,
            ImagePath = reader.GetStringOrNull(3),
            IsActive = reader.GetBoolean(4),
            SortOrder = reader.GetInt32(5),
            ProductsCount = (int)reader.GetInt64(6),
        };
    }
}
