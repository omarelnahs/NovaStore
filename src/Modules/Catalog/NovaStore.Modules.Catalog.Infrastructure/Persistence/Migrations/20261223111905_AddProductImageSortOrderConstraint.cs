using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductImageSortOrderConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_ProductImages_SortOrder",
                table: "ProductImages",
                sql: "[SortOrder] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_ProductImages_SortOrder",
                table: "ProductImages");
        }
    }
}
