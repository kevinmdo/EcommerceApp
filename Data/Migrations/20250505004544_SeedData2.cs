using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcommerceApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedData2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[] { 4, "Toys" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "Price", "ProductDate" },
                values: new object[] { "Buy, sell, dream, and scheme the way to riches with the Monopoly board game! Select a favorite Monopoly token, place it on Go, and roll the dice to own it all! Featuring classic Monopoly gameplay, this favorite family board game is all about buying, selling, and trading properties to win. Chance or Community cards can be a game changer. They can make a player richer--or send someone to Jail! Looking for games for Fam-ily Game Night? The Monopoly game is a Family Game Night staple. It’s a fun indoor activity for kids ages 8 and up and a great family gift.", 19.99m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(444) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "ProductDate" },
                values: new object[] { "UNO, the classic card game of matching colors and numbers that is easy to pick up…impossible to put down, now comes with customizable Wild Cards for added excitement! Players take turns racing to get rid of all their cards by matching a card in their hand with the current card shown on top of the deck. Special Action cards deliver game-changing moments and help defeat opponents! Use the Swap Hands card to change hands with any other opponent and use the 3 customizable (and erasable) Wild Cards to write your own rules! You’ll find 19 cards of each color (red, green, blue, and yellow), plus 8 Draw Two, Reverse and Skip cards in every color, along with 4 Wild Cards, 4 Wild Draw Four cards, 1 Wild Swap Hands Card and 3 Wild Customizable cards. If you can’t make a match, you must draw from the central pile! Don’t forget to shout “UNO” when you only have one card remaining! The player to get rid of all the cards in their hand scores points for any cards their opponents are left holding. The first player to reach 500 points wins. Get Wild 4 UNO! includes 112 cards and instructions.. Colors and decorations may vary.", new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(483) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Description", "ProductDate" },
                values: new object[] { "Dive into the enchanting world of 'Rainbow Mandala Mirage,' a puzzle experience that transcends the ordinary. In this 1000-piece challenge, vibrant hues dance across each piece, creating a mesmerizing mandala that captivates and delights. This isn't just a jigsaw puzzle; it's a journey into a kaleidoscope of color, where every piece brings you closer to unveiling a spectacular, vivid masterpiece.", new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(486) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(488));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(490));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(493));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(495));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(498));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(500));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ProductDate",
                value: new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(503));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImageName", "Price", "ProductDate", "ProductName" },
                values: new object[,]
                {
                    { 11, 3, "Known for her dotted mandala stones, artist Elspeth McLean also paints designs on beads. This puzzle showcases some of her amazing and intricate designs. Puzzles help develop fine-motor skills, hand-eye coordination, memory, focus and concentration skills. Plus, they offer a great way to spend time with family or friends, building relationships and making memories. 500-piece puzzle measures 19-1/2 x 14-1/4\" when complete. For ages 12 and up.", "happy-beads.webp", 17.99m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(543), "Happy Beads 500-Piece Puzzle" },
                    { 12, 3, "Land of Dinosaurs 100-piece jigsaw puzzle is the perfect puzzle for young paleontology enthusiasts! This giant, floor-sized puzzle features triceratops, stegosaurus, brontosaurus, and other dinosaurs living in perfect harmony! Puzzles are the perfect project for children and for family activities. Children feel challenged by the task, and proud of its completion! Age: 5+ Piece Count: 100 glossy pieces that fit and snap together with ease. Puzzle Size: 27 x 18 inches when finished.", "dinosaurs.jpg", 21.99m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(546), "Land of Dinosaurs 100 Piece Puzzle" },
                    { 13, 3, "Puzzle your way through the Tree of Life, featuring a wild abundance of plants and animals. 1000 piece jigsaw puzzles are a great activity for the whole family to enjoy. The Tree of Life is inspired by a medieval tapestry. Illustrated by Jennifer Orkin Lewis @augustwren.", "tree-of-life.webp", 26.99m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(548), "Tree of Life 1000 Piece Puzzle" },
                    { 14, 4, "Get ready for dart-blasting battles with the Nerf Elite 2.0 Ultimate Blaster Pack that includes 3 Nerf Elite 2.0 blasters, 50 Nerf Elite foam darts, detachable scope, and detachable barrel. The blasters are easy to load, prime, and fire, so they're perfect for first-time Nerf battlers. It's a great gift set for anyone new to Nerf dart games and for Nerf fans building their blaster collection. The Eaglepoint RD-8 blaster features an 8-dart rotating drum, unleashes 8 darts in a row with bolt-action priming, and has onboard dart storage, 3 tactical rails, and a barrel attachment point for the barrel. The Tetrad QS-4 blaster features 4-dart blasting, fires 4 darts in a row with pump-action priming, and has a tactical rail. The Trio TD-3 blaster launches 3 darts in a row and has a tactical rail. Attach the scope to a tactical rail on any of the 3 blasters to customize for every mission or battle. Eyewear recommended (not included).", "nerf-guns.webp", 33.99m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(550), "Nerf Elite 2.0 Ultimate Blaster Pack" },
                    { 15, 4, "Build up a storm with this big box of classic LEGO® bricks in 33 different colors. With lots of different windows and doors, along with other special pieces to inspire you, you can really run with your imagination. With some ideas to get you started, this set provides the perfect creative toolkit for budding builders of all ages to enjoy some classic LEGO construction. It comes in a convenient plastic storage box and is an ideal supplement to any existing LEGO collection.", "lego.jpg", 59.99m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(553), "Lego Classic Creative Large Brick Box" },
                    { 16, 4, "Hit the gas on any Hot Wheels collection with a 5-pack of assorted vehicles in 1:64 scale. Each die-cast toy car or truck features authentic details and eye-catching decos that kids and collectors love. These packs all have a specific theme to appeal to collectors and car enthusiasts alike. Vehicles are perfect for play or display kids and collectors will want them all. Each pack sold separately. Subject to availability. Styles, colors and decorations may vary.", "hot-wheels.jpg", 5.69m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(555), "Hot Wheels 1:64 Scale Die-Cast Toy Cars 5-Pack" },
                    { 17, 4, "The Rubik’s Cube is the classic color-matching puzzle that can be enjoyed at home or on the move. The original, classic 3x3 Rubik’s Cube is a highly addictive brain teaser puzzle that has fascinated fans all around the world for decades. The Rubiks Cube features six different sides, each made up of nine colorful squares. A must-have for puzzle lovers, the aim is to try to twist and turn the Rubix Cube to its original state, with every side having the same solid color. There are... wait for it... 43,252,003,274,489,856,000 ways of arranging the squares, and only one of these is the solution. Turn and twist away – can you solve it? The new and improved Rubik’s Cube 3x3 features a mechanism that results in smoother, faster, and more reliable play. The traditional stickers have been replaced with plastic tiles which means no fading, peeling, or cheating. The original Rubik’s Cube is a true combination of math, art, and science- it is meant to challenge your mind and problem-solving skills. The 3x3 Cube is the world’s best-known puzzle and has fascinated fans since its 1980 launch. We believe that anyone can “twist, turn and learn” to become a Rubik’s Cube solver. Not only is this the most loved of all puzzle games, but it has also become a crowd-favorite fidget pack for stress relief. Rubik's Cubes also make the great gifts for kids who love sensory toys. No matter where you are, bring along your Rubik’s Cube to keep your hands busy and your mind moving. This classic toy is great for teen boys gift ideas or holiday stocking stuffers- it is the present that never goes out of style. Do you have what it takes to solve the most iconic puzzle in the world?", "rubiks-cube.jpg", 9.36m, new DateTime(2025, 5, 4, 19, 45, 43, 852, DateTimeKind.Local).AddTicks(557), "Rubik's Cube" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "Price", "ProductDate" },
                values: new object[] { "It’s a Family Game Night staple! Players buy, sell, dream, and scheme their way to riches with the Monopoly board game!", 20m, new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1261) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "ProductDate" },
                values: new object[] { "UNO is the classic and beloved card game that’s easy to pick up and impossible to put down!", new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1294) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Description", "ProductDate" },
                values: new object[] { "In this 1000-piece challenge, vibrant hues dance across each piece, creating a mesmerizing mandala that captivates and delights.", new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1296) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1299));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1301));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1303));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1306));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1308));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1312));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ProductDate",
                value: new DateTime(2025, 4, 28, 14, 22, 50, 761, DateTimeKind.Local).AddTicks(1315));
        }
    }
}
