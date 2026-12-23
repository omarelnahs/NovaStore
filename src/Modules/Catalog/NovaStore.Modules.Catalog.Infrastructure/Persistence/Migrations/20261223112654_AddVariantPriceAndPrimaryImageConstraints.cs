using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVariantPriceAndPrimaryImageConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_ProductVariants_CompareAtPrice",
                table: "ProductVariants",
                sql: "[CompareAtPrice] IS NULL OR [CompareAtPrice] > [Price]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProductVariants_Price",
                table: "ProductVariants",
                sql: "[Price] >= 0");

            migrationBuilder.CreateIndex(
                name: "UX_ProductImages_ProductId_Primary",
                table: "ProductImages",
                column: "ProductId",
                unique: true,
                filter: "[IsPrimary] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_ProductVariants_CompareAtPrice",
                table: "ProductVariants");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProductVariants_Price",
                table: "ProductVariants");

            migrationBuilder.DropIndex(
                name: "UX_ProductImages_ProductId_Primary",
                table: "ProductImages");
        }
    }
}
