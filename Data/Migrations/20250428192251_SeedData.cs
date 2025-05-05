using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcommerceApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1261));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1294));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1296));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImageName", "Price", "ProductDate", "ProductName" },
                values: new object[,]
                {
                    { 4, 1, "Slide, collide and score to win the Sorry! game! Who knows what will happen next as players chase their opponents around the board, trying to get their 3 pawns from start to home first? Will a player draw a card that tells them to move ahead 2 spaces or back 6? Will someone land on a slide or will an opponent land on a player's space, sending them back to the start? This iconic children's game is a great choice for game nights and one of the best indoor games for kids. Kids board games like Sorry! make great family gifts for 8 year old boys and girls and up. Add this family board game for kids to your next Family Game Night!", "sorry.jpg", 9.84m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1299), "Sorry!" },
                    { 5, 2, "Exploding Kittens is a highly-strategic, kitty powered version of Russian Roulette. Players draw cards until somebody draws an Exploding Kitten, at which point they explode and are out of the game. To avoid exploding, they can defuse the kitten with a laser pointer or catnip sandwich OR use powerful action cards to move or avoid the Exploding Kitten. Betray your friends. Try not to explode. The last player left alive wins.", "exploding-kittens.webp", 19.99m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1301), "Exploding Kittens" },
                    { 6, 1, "Go 4 the win! The Connect 4 Classic Grid game is the popular strategy game for kids and adults in which 2 players go head-to-head in a battle to own the grid! Players choose red or gold discs. Then they drop the discs into the grid, starting in the middle or at the edge to stack their colored discs upwards, horizontally, or diagonally. Use strategy to block opponents while competing to be the first player to get 4 in a row to win. Looking for fun travel games or some classic games for kids? The Connect 4 game is a great choice for a playdate, a rainy day activity, or any time your kids want a fun game to play with a friend. 2-player board games like Connect 4 are great indoor games for kids. Childrens board games make excellent kids gifts for 6 year old boys and girls and up.", "connect4.jpg", 9.89m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1303), "Connect 4" },
                    { 7, 1, "If you loved playing the Candy Land board game when you were a child, you can share the experience with your loved ones and start down the \"magical\" road to sweet surprises! This adorable version of the classic Candy Land game features gingerbread men as movers, colored cards, and fun illustrations that kids love, with different destinations like Cookie Commons and the chunky Chocolate Mountain. Players choose their cards, move their pawns, and let their imaginations soar as they make their way to the castle to win! For 2 to 4 players.", "candyland.jpg", 12.99m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1306), "Candy Land" },
                    { 8, 1, "Put letters together, build words, add up your points and win! This classic game features the classic Scrabble equipment for a big-time word-on-word showdown. Do you see a word your opponent hasn't seen. A double or triple letter or word space that will let you earn big points. Could the luck of the draw win you the game. Use your letters to score points and challenge your family and friends. It’s your word against theirs! For 2-4 players.", "scrabble.jpg", 33.59m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1308), "Scrabble" },
                    { 9, 1, "Catan is the original strategy board game. Settlers seek to tame the remote but rich isle of Catan. Start by revealing Catan’s many harbors and regions: pastures, fields, mountains, hills, forests, and desert. The random mix creates a different game board virtually every game. Guide your settlers to victory through trading and development. Use resources – grain, wool, ore, brick, and lumber – to buy handy development cards to build roads, settlements, and cities. Acquire your resources through trades, cards, or lucky dice. Catan is an easy-to-learn board game and fun for game night with friends or family! Catan is a great family strategy board game for children, teens, and adults, ages 10 and older.", "catan.jpg", 25m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1312), "Catan" },
                    { 10, 1, "Want a game experience that combines skill, suspense, laughter, and maybe a little luck? Look for the Jenga game! It's an easy-to-play game that's fun for the whole family. Carefully pull a wood block out of the tower and place it on top. It's simple at first, but as more Jenga blocks get pulled, the tower becomes unsteady. Players will be on the edge of their seats trying to keep the tower from tumbling. Quick to set up, this Jenga game for can be played nearly anytime, anywhere. It comes with an easy-to-use stacking sleeve for storage, making it one of the best travel games! The Jenga game is one of the best family games for game night, and fun party games make excellent family gifts or gifts for kids.", "jenga.jpg", 10.49m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1315), "Jenga" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "ProductDate",
                value: new DateTime(2025, 4, 19, 19, 49, 25, 525, DateTimeKind.Local).AddTicks(8292));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "ProductDate",
                value: new DateTime(2025, 4, 19, 19, 49, 25, 525, DateTimeKind.Local).AddTicks(8337));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "ProductDate",
                value: new DateTime(2025, 4, 19, 19, 49, 25, 525, DateTimeKind.Local).AddTicks(8339));
        }
    }
}
