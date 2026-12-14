using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierRegionScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductID",
                table: "Quotations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    RegionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.RegionID);
                });

            migrationBuilder.CreateTable(
                name: "SupplierRegionScopes",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    RegionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierRegionScopes", x => new { x.SupplierID, x.RegionID });
                    table.ForeignKey(
                        name: "FK_SupplierRegionScopes_Regions_RegionID",
                        column: x => x.RegionID,
                        principalTable: "Regions",
                        principalColumn: "RegionID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SupplierRegionScopes_Users_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quotations_ProductID",
                table: "Quotations",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Regions_RegionName",
                table: "Regions",
                column: "RegionName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierRegionScopes_RegionID",
                table: "SupplierRegionScopes",
                column: "RegionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Quotations_Products_ProductID",
                table: "Quotations",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quotations_Products_ProductID",
                table: "Quotations");

            migrationBuilder.DropTable(
                name: "SupplierRegionScopes");

            migrationBuilder.DropTable(
                name: "Regions");

            migrationBuilder.DropIndex(
                name: "IX_Quotations_ProductID",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "ProductID",
                table: "Quotations");
        }
    }
}
