using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectApi.Migrations
{
    /// <inheritdoc />
    public partial class ChangeQuantityToDecimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Free_Stock_Quantity",
                table: "SupplierInventories",
                type: "decimal(13,3)",
                precision: 13,
                scale: 3,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Committed_Quantity",
                table: "SupplierInventories",
                type: "decimal(13,3)",
                precision: 13,
                scale: 3,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "StockQuantity",
                table: "Quotations",
                type: "decimal(13,3)",
                precision: 13,
                scale: 3,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Products",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Products",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Products");

            migrationBuilder.AlterColumn<int>(
                name: "Free_Stock_Quantity",
                table: "SupplierInventories",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(13,3)",
                oldPrecision: 13,
                oldScale: 3);

            migrationBuilder.AlterColumn<int>(
                name: "Committed_Quantity",
                table: "SupplierInventories",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(13,3)",
                oldPrecision: 13,
                oldScale: 3);

            migrationBuilder.AlterColumn<int>(
                name: "StockQuantity",
                table: "Quotations",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(13,3)",
                oldPrecision: 13,
                oldScale: 3);
        }
    }
}
