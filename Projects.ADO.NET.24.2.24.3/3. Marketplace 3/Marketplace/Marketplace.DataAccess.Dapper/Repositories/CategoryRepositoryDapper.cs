using System.Data;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.DataAccess.Dapper.Infrastructure;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class CategoryRepositoryDapper : ICategoryRepository
    {
        private const string Select = """
            select c."Id", c."Name", c."Description", c."ImagePath", c."IsActive", c."SortOrder",
                (select count(*)::int from "Products" p where p."CategoryId" = c."Id" and not p."IsDeleted") "ProductsCount"
            from "Categories" c
            """;

        public IEnumerable<ProductCategoryDto> GetAll(string? search, bool? isActive)
        {
            var where = new List<string> { "true" };
            var parameters = new DynamicParameters();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("""(strpos(lower(c."Name"), lower(@search)) > 0 or strpos(lower(c."Description"), lower(@search)) > 0)""");
                parameters.Add("search", search);
            }

            if (isActive != null)
            {
                where.Add("""c."IsActive" = @isActive""");
                parameters.Add("isActive", isActive.Value);
            }

            using var db = Db.Open();
            return db.Query<ProductCategoryDto>(
                $"""{Select} where {string.Join(" and ", where)} order by c."SortOrder", c."Name" """, parameters).ToList();
        }

        public ProductCategoryDto? GetById(int id)
        {
            using var db = Db.Open();
            return db.QueryFirstOrDefault<ProductCategoryDto>($"""{Select} where c."Id" = @id""", new { id });
        }

        public int Create(ProductCategoryDto category)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""
                insert into "Categories" ("Name", "Description", "ImagePath", "IsActive", "SortOrder")
                values (@Name, @Description, @ImagePath, @IsActive, @SortOrder) returning "Id"
                """, category);
        }

        public bool Update(ProductCategoryDto category)
        {
            using var db = Db.Open();
            return db.Execute("""
                update "Categories" set "Name" = @Name, "Description" = @Description, "ImagePath" = @ImagePath,
                    "IsActive" = @IsActive, "SortOrder" = @SortOrder
                where "Id" = @Id
                """, category) > 0;
        }

        public bool SetActive(int id, bool isActive)
        {
            using var db = Db.Open();
            return db.Execute("""update "Categories" set "IsActive" = @isActive where "Id" = @id""", new { id, isActive }) > 0;
        }

        public bool Delete(int id)
        {
            using var db = Db.Open();
            return db.Execute("""
                delete from "Categories" where "Id" = @id
                    and not exists (select 1 from "Products" where "CategoryId" = @id)
                """, new { id }) > 0;
        }

        public int CountProducts(int categoryId)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""select count(*)::int from "Products" where "CategoryId" = @categoryId""", new { categoryId });
        }

        public bool NameExists(string name, int excludeId)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<bool>(
                """select exists(select 1 from "Categories" where lower("Name") = lower(@name) and "Id" <> @excludeId)""",
                new { name, excludeId });
        }
    }
}
