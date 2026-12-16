using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplyRequestOfficerReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReviewRemarks",
                table: "SupplyRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "SupplyRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedByOfficerId",
                table: "SupplyRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplyRequests_ReviewedByOfficerId",
                table: "SupplyRequests",
                column: "ReviewedByOfficerId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplyRequests_AgricultureOfficers_ReviewedByOfficerId",
                table: "SupplyRequests",
                column: "ReviewedByOfficerId",
                principalTable: "AgricultureOfficers",
                principalColumn: "OfficerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplyRequests_AgricultureOfficers_ReviewedByOfficerId",
                table: "SupplyRequests");

            migrationBuilder.DropIndex(
                name: "IX_SupplyRequests_ReviewedByOfficerId",
                table: "SupplyRequests");

            migrationBuilder.DropColumn(
                name: "ReviewRemarks",
                table: "SupplyRequests");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "SupplyRequests");

            migrationBuilder.DropColumn(
                name: "ReviewedByOfficerId",
                table: "SupplyRequests");
        }
    }
}
