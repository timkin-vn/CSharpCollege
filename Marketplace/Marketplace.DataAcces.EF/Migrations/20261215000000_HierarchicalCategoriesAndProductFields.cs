using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Marketplace.DataAcces.EF.Migrations
{
    /// <inheritdoc />
    public partial class HierarchicalCategoriesAndProductFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Categories: добавить ParentId (самоссылка)
            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                schema: "public",
                table: "Categories",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentId",
                schema: "public",
                table: "Categories",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Categories_ParentId",
                schema: "public",
                table: "Categories",
                column: "ParentId",
                principalSchema: "public",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // 2. Products: добавить Sku, Brand, ImageUrl
            migrationBuilder.AddColumn<string>(
                name: "Sku",
                schema: "public",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Brand",
                schema: "public",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "public",
                table: "Products",
                type: "text",
                nullable: true);

            // 3. Уникальный индекс на SKU (для поиска и дедупликации)
            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                schema: "public",
                table: "Products",
                column: "Sku",
                unique: true,
                filter: "\"Sku\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Sku",
                schema: "public",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Sku",
                schema: "public",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Brand",
                schema: "public",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "public",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Categories_ParentId",
                schema: "public",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_ParentId",
                schema: "public",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "ParentId",
                schema: "public",
                table: "Categories");
        }
    }
}
