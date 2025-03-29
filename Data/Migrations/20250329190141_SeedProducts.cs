using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcommerceApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Board Games" },
                    { 2, "Card Games" },
                    { 3, "Puzzles" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImageName", "Price", "ProductDate", "ProductName" },
                values: new object[,]
                {
                    { 1, 1, "It’s a Family Game Night staple! Players buy, sell, dream, and scheme their way to riches with the Monopoly board game!", "monopoly.webp", 20m, new DateTime(2025, 3, 29, 14, 1, 41, 311, DateTimeKind.Local).AddTicks(5103), "Monopoly" },
                    { 2, 2, "UNO is the classic and beloved card game that’s easy to pick up and impossible to put down!", "uno.webp", 5.99m, new DateTime(2025, 3, 29, 14, 1, 41, 311, DateTimeKind.Local).AddTicks(5136), "Uno" },
                    { 3, 3, "In this 1000-piece challenge, vibrant hues dance across each piece, creating a mesmerizing mandala that captivates and delights.", "mirage.webp", 15.25m, new DateTime(2025, 3, 29, 14, 1, 41, 311, DateTimeKind.Local).AddTicks(5143), "Rainbow Mandala Mirage - 1000 Piece Jigsaw Puzzle" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);
        }
    }
}
