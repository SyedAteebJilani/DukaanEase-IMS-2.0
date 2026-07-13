using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DukaanEase.Migrations
{
    /// <inheritdoc />
    public partial class AddManufacturerBarcodeToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ManufacturerBarcode",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManufacturerBarcode",
                table: "Products");
        }
    }
}
