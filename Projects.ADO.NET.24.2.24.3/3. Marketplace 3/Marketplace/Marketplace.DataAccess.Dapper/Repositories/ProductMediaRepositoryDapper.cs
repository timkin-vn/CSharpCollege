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
    public class ProductMediaRepositoryDapper : IProductMediaRepository
    {
        public IEnumerable<ProductImageDto> GetImages(int productId)
        {
            using var db = Db.Open();
            return db.Query<ProductImageDto>("""
                select "Id", "ProductId", "Path", "IsMain", "SortOrder" from "ProductImages"
                where "ProductId" = @productId order by "SortOrder", "Id"
                """, new { productId }).ToList();
        }

        public void ReplaceImages(int productId, IEnumerable<ProductImageDto> images)
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();
            db.Execute("""delete from "ProductImages" where "ProductId" = @productId""", new { productId }, tx);
            db.Execute("""
                insert into "ProductImages" ("ProductId", "Path", "IsMain", "SortOrder")
                values (@productId, @Path, @IsMain, @SortOrder)
                """, images.Select(i => new { productId, i.Path, i.IsMain, i.SortOrder }), tx);
            tx.Commit();
        }

        public IEnumerable<ProductCharacteristicDto> GetCharacteristics(int productId)
        {
            using var db = Db.Open();
            return db.Query<ProductCharacteristicDto>("""
                select "Id", "ProductId", "Name", "Value", "SortOrder" from "ProductCharacteristics"
                where "ProductId" = @productId order by "SortOrder", "Id"
                """, new { productId }).ToList();
        }

        public void ReplaceCharacteristics(int productId, IEnumerable<ProductCharacteristicDto> characteristics)
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();
            db.Execute("""delete from "ProductCharacteristics" where "ProductId" = @productId""", new { productId }, tx);
            db.Execute("""
                insert into "ProductCharacteristics" ("ProductId", "Name", "Value", "SortOrder")
                values (@productId, @Name, @Value, @SortOrder)
                """, characteristics.Select(c => new { productId, c.Name, c.Value, c.SortOrder }), tx);
            tx.Commit();
        }
    }
}
