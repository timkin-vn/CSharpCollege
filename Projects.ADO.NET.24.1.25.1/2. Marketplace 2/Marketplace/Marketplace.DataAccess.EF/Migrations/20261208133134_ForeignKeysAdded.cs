using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketplace.DataAccess.EF.Migrations
{
    /// <inheritdoc />
    public partial class ForeignKeysAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                schema: "public",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrices_ProductId",
                schema: "public",
                table: "ProductPrices",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCounts_ProductId",
                schema: "public",
                table: "ProductCounts",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductCounts_Products_ProductId",
                schema: "public",
                table: "ProductCounts",
                column: "ProductId",
                principalSchema: "public",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrices_Products_ProductId",
                schema: "public",
                table: "ProductPrices",
                column: "ProductId",
                principalSchema: "public",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                schema: "public",
                table: "Products",
                column: "CategoryId",
                principalSchema: "public",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductCounts_Products_ProductId",
                schema: "public",
                table: "ProductCounts");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrices_Products_ProductId",
                schema: "public",
                table: "ProductPrices");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                schema: "public",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                schema: "public",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrices_ProductId",
                schema: "public",
                table: "ProductPrices");

            migrationBuilder.DropIndex(
                name: "IX_ProductCounts_ProductId",
                schema: "public",
                table: "ProductCounts");
        }
    }
}
