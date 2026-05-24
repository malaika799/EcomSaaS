using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcomSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddTopBarSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TopBarSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PromoMessagesJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailableCurrenciesJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailableLanguagesJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultCurrency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultLanguage = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopBarSettings", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 21, 16, 58, 48, 504, DateTimeKind.Local).AddTicks(7361));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TopBarSettings");

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 21, 16, 39, 53, 577, DateTimeKind.Local).AddTicks(6529));
        }
    }
}
