using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcomSaaS.Migrations
{
    /// <inheritdoc />
    public partial class AddStripeFieldsToDefaultSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsStripeEnabled",
                table: "DefaultSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStripeLive",
                table: "DefaultSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "StripePublishableKey",
                table: "DefaultSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StripeSecretKey",
                table: "DefaultSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StripeWebhookSecret",
                table: "DefaultSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AddedDateTime", "IsStripeEnabled", "IsStripeLive", "StripePublishableKey", "StripeSecretKey", "StripeWebhookSecret" },
                values: new object[] { new DateTime(2026, 4, 7, 14, 15, 0, 375, DateTimeKind.Local).AddTicks(1481), false, false, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsStripeEnabled",
                table: "DefaultSettings");

            migrationBuilder.DropColumn(
                name: "IsStripeLive",
                table: "DefaultSettings");

            migrationBuilder.DropColumn(
                name: "StripePublishableKey",
                table: "DefaultSettings");

            migrationBuilder.DropColumn(
                name: "StripeSecretKey",
                table: "DefaultSettings");

            migrationBuilder.DropColumn(
                name: "StripeWebhookSecret",
                table: "DefaultSettings");

            migrationBuilder.UpdateData(
                table: "DefaultSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddedDateTime",
                value: new DateTime(2026, 4, 7, 13, 19, 23, 157, DateTimeKind.Local).AddTicks(3337));
        }
    }
}
