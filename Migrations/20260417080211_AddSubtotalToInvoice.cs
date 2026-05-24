using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcomSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddSubtotalToInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 17, 13, 2, 6, 983, DateTimeKind.Local).AddTicks(2770));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subtotal",
                table: "Invoices");

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 16, 15, 35, 48, 638, DateTimeKind.Local).AddTicks(8149));
        }
    }
}
