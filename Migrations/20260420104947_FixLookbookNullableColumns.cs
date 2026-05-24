using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcomSaaS.Migrations
{
    /// <inheritdoc />
    public partial class FixLookbookNullableColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lookbooks_Products_PinnedProduct1Id",
                table: "Lookbooks");

            migrationBuilder.DropForeignKey(
                name: "FK_Lookbooks_Products_PinnedProduct2Id",
                table: "Lookbooks");

            migrationBuilder.DropIndex(
                name: "IX_Lookbooks_PinnedProduct1Id",
                table: "Lookbooks");

            migrationBuilder.DropIndex(
                name: "IX_Lookbooks_PinnedProduct2Id",
                table: "Lookbooks");

            migrationBuilder.DropColumn(
                name: "PinnedProduct1Id",
                table: "Lookbooks");

            migrationBuilder.DropColumn(
                name: "PinnedProduct2Id",
                table: "Lookbooks");

            migrationBuilder.AlterColumn<string>(
                name: "PinPosition2",
                table: "Lookbooks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PinPosition1",
                table: "Lookbooks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 20, 15, 49, 45, 98, DateTimeKind.Local).AddTicks(5710));

            migrationBuilder.CreateIndex(
                name: "IX_Lookbooks_PinnedProductId1",
                table: "Lookbooks",
                column: "PinnedProductId1");

            migrationBuilder.CreateIndex(
                name: "IX_Lookbooks_PinnedProductId2",
                table: "Lookbooks",
                column: "PinnedProductId2");

            migrationBuilder.AddForeignKey(
                name: "FK_Lookbooks_Products_PinnedProductId1",
                table: "Lookbooks",
                column: "PinnedProductId1",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lookbooks_Products_PinnedProductId2",
                table: "Lookbooks",
                column: "PinnedProductId2",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lookbooks_Products_PinnedProductId1",
                table: "Lookbooks");

            migrationBuilder.DropForeignKey(
                name: "FK_Lookbooks_Products_PinnedProductId2",
                table: "Lookbooks");

            migrationBuilder.DropIndex(
                name: "IX_Lookbooks_PinnedProductId1",
                table: "Lookbooks");

            migrationBuilder.DropIndex(
                name: "IX_Lookbooks_PinnedProductId2",
                table: "Lookbooks");

            migrationBuilder.AlterColumn<string>(
                name: "PinPosition2",
                table: "Lookbooks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PinPosition1",
                table: "Lookbooks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PinnedProduct1Id",
                table: "Lookbooks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PinnedProduct2Id",
                table: "Lookbooks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 20, 14, 49, 30, 925, DateTimeKind.Local).AddTicks(236));

            migrationBuilder.CreateIndex(
                name: "IX_Lookbooks_PinnedProduct1Id",
                table: "Lookbooks",
                column: "PinnedProduct1Id");

            migrationBuilder.CreateIndex(
                name: "IX_Lookbooks_PinnedProduct2Id",
                table: "Lookbooks",
                column: "PinnedProduct2Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lookbooks_Products_PinnedProduct1Id",
                table: "Lookbooks",
                column: "PinnedProduct1Id",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Lookbooks_Products_PinnedProduct2Id",
                table: "Lookbooks",
                column: "PinnedProduct2Id",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
