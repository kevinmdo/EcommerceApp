using EcommerceApp.Models;
using Humanizer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Board Games" },
                new Category { CategoryId = 2, CategoryName = "Card Games" },
                new Category { CategoryId = 3, CategoryName = "Puzzles" },
                new Category { CategoryId = 4, CategoryName = "Toys" }
            );

            builder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    CategoryId = 1,
                    ProductName = "Monopoly",
                    ProductDate = DateTime.Now,
                    Price = 19.99m,
                    Description = "Buy, sell, dream, and scheme the way to riches with the Monopoly board game! Select a favorite Monopoly token, place it on Go, and roll the dice to own it all! Featuring classic Monopoly gameplay, this favorite family board game is all about buying, selling, and trading properties to win. Chance or Community cards can be a game changer. They can make a player richer--or send someone to Jail! Looking for games for Fam-ily Game Night? The Monopoly game is a Family Game Night staple. It’s a fun indoor activity for kids ages 8 and up and a great family gift.",
                    ImageName = "monopoly.webp"
                },
                new Product
                {
                    ProductId = 2,
                    CategoryId = 2,
                    ProductName = "Uno",
                    ProductDate = DateTime.Now,
                    Price = 5.99m,
                    Description = "UNO, the classic card game of matching colors and numbers that is easy to pick up…impossible to put down, now comes with customizable Wild Cards for added excitement! Players take turns racing to get rid of all their cards by matching a card in their hand with the current card shown on top of the deck. Special Action cards deliver game-changing moments and help defeat opponents! Use the Swap Hands card to change hands with any other opponent and use the 3 customizable (and erasable) Wild Cards to write your own rules! You’ll find 19 cards of each color (red, green, blue, and yellow), plus 8 Draw Two, Reverse and Skip cards in every color, along with 4 Wild Cards, 4 Wild Draw Four cards, 1 Wild Swap Hands Card and 3 Wild Customizable cards. If you can’t make a match, you must draw from the central pile! Don’t forget to shout “UNO” when you only have one card remaining! The player to get rid of all the cards in their hand scores points for any cards their opponents are left holding. The first player to reach 500 points wins. Get Wild 4 UNO! includes 112 cards and instructions.. Colors and decorations may vary.",
                    ImageName = "uno.webp"
                },
                new Product
                {
                    ProductId = 3,
                    CategoryId = 3,
                    ProductName = "Rainbow Mandala Mirage - 1000 Piece Jigsaw Puzzle",
                    ProductDate = DateTime.Now,
                    Price = 15.25m,
                    Description = "Dive into the enchanting world of 'Rainbow Mandala Mirage,' a puzzle experience that transcends the ordinary. In this 1000-piece challenge, vibrant hues dance across each piece, creating a mesmerizing mandala that captivates and delights. This isn't just a jigsaw puzzle; it's a journey into a kaleidoscope of color, where every piece brings you closer to unveiling a spectacular, vivid masterpiece.",
                    ImageName = "mirage.webp"
                },
                new Product
                {
                    ProductId = 4,
                    CategoryId = 1,
                    ProductName = "Sorry!",
                    ProductDate = DateTime.Now,
                    Price = 9.84m,
                    Description = "Slide, collide and score to win the Sorry! game! Who knows what will happen next as players chase their opponents around the board, trying to get their 3 pawns from start to home first? Will a player draw a card that tells them to move ahead 2 spaces or back 6? Will someone land on a slide or will an opponent land on a player's space, sending them back to the start? This iconic children's game is a great choice for game nights and one of the best indoor games for kids. Kids board games like Sorry! make great family gifts for 8 year old boys and girls and up. Add this family board game for kids to your next Family Game Night!",
                    ImageName = "sorry.jpg"
                },
                new Product
                {
                    ProductId = 5,
                    CategoryId = 2,
                    ProductName = "Exploding Kittens",
                    ProductDate = DateTime.Now,
                    Price = 19.99m,
                    Description = "Exploding Kittens is a highly-strategic, kitty powered version of Russian Roulette. Players draw cards until somebody draws an Exploding Kitten, at which point they explode and are out of the game. To avoid exploding, they can defuse the kitten with a laser pointer or catnip sandwich OR use powerful action cards to move or avoid the Exploding Kitten. Betray your friends. Try not to explode. The last player left alive wins.",
                    ImageName = "exploding-kittens.webp"
                },
                new Product
                {
                    ProductId = 6,
                    CategoryId = 1,
                    ProductName = "Connect 4",
                    ProductDate = DateTime.Now,
                    Price = 9.89m,
                    Description = "Go 4 the win! The Connect 4 Classic Grid game is the popular strategy game for kids and adults in which 2 players go head-to-head in a battle to own the grid! Players choose red or gold discs. Then they drop the discs into the grid, starting in the middle or at the edge to stack their colored discs upwards, horizontally, or diagonally. Use strategy to block opponents while competing to be the first player to get 4 in a row to win. Looking for fun travel games or some classic games for kids? The Connect 4 game is a great choice for a playdate, a rainy day activity, or any time your kids want a fun game to play with a friend. 2-player board games like Connect 4 are great indoor games for kids. Childrens board games make excellent kids gifts for 6 year old boys and girls and up.",
                    ImageName = "connect4.jpg"
                },
                new Product
                {
                    ProductId = 7,
                    CategoryId = 1,
                    ProductName = "Candy Land",
                    ProductDate = DateTime.Now,
                    Price = 12.99m,
                    Description = "If you loved playing the Candy Land board game when you were a child, you can share the experience with your loved ones and start down the \"magical\" road to sweet surprises! This adorable version of the classic Candy Land game features gingerbread men as movers, colored cards, and fun illustrations that kids love, with different destinations like Cookie Commons and the chunky Chocolate Mountain. Players choose their cards, move their pawns, and let their imaginations soar as they make their way to the castle to win! For 2 to 4 players.",
                    ImageName = "candyland.jpg"
                },
                new Product
                {
                    ProductId = 8,
                    CategoryId = 1,
                    ProductName = "Scrabble",
                    ProductDate = DateTime.Now,
                    Price = 33.59m,
                    Description = "Put letters together, build words, add up your points and win! This classic game features the classic Scrabble equipment for a big-time word-on-word showdown. Do you see a word your opponent hasn't seen. A double or triple letter or word space that will let you earn big points. Could the luck of the draw win you the game. Use your letters to score points and challenge your family and friends. It’s your word against theirs! For 2-4 players.",
                    ImageName = "scrabble.jpg"
                },
                new Product
                {
                    ProductId = 9,
                    CategoryId = 1,
                    ProductName = "Catan",
                    ProductDate = DateTime.Now,
                    Price = 25,
                    Description = "Catan is the original strategy board game. Settlers seek to tame the remote but rich isle of Catan. Start by revealing Catan’s many harbors and regions: pastures, fields, mountains, hills, forests, and desert. The random mix creates a different game board virtually every game. Guide your settlers to victory through trading and development. Use resources – grain, wool, ore, brick, and lumber – to buy handy development cards to build roads, settlements, and cities. Acquire your resources through trades, cards, or lucky dice. Catan is an easy-to-learn board game and fun for game night with friends or family! Catan is a great family strategy board game for children, teens, and adults, ages 10 and older.",
                    ImageName = "catan.jpg"
                },
                new Product
                {
                    ProductId = 10,
                    CategoryId = 1,
                    ProductName = "Jenga",
                    ProductDate = DateTime.Now,
                    Price = 10.49m,
                    Description = "Want a game experience that combines skill, suspense, laughter, and maybe a little luck? Look for the Jenga game! It's an easy-to-play game that's fun for the whole family. Carefully pull a wood block out of the tower and place it on top. It's simple at first, but as more Jenga blocks get pulled, the tower becomes unsteady. Players will be on the edge of their seats trying to keep the tower from tumbling. Quick to set up, this Jenga game for can be played nearly anytime, anywhere. It comes with an easy-to-use stacking sleeve for storage, making it one of the best travel games! The Jenga game is one of the best family games for game night, and fun party games make excellent family gifts or gifts for kids.",
                    ImageName = "jenga.jpg"
                },
                new Product
                {
                    ProductId = 11,
                    CategoryId = 3,
                    ProductName = "Happy Beads 500-Piece Puzzle",
                    ProductDate = DateTime.Now,
                    Price = 17.99m,
                    Description = "Known for her dotted mandala stones, artist Elspeth McLean also paints designs on beads. This puzzle showcases some of her amazing and intricate designs. Puzzles help develop fine-motor skills, hand-eye coordination, memory, focus and concentration skills. Plus, they offer a great way to spend time with family or friends, building relationships and making memories. 500-piece puzzle measures 19-1/2 x 14-1/4\" when complete. For ages 12 and up.",
                    ImageName = "happy-beads.webp"
                },
                new Product
                {
                    ProductId = 12,
                    CategoryId = 3,
                    ProductName = "Land of Dinosaurs 100 Piece Puzzle",
                    ProductDate = DateTime.Now,
                    Price = 21.99m,
                    Description = "Land of Dinosaurs 100-piece jigsaw puzzle is the perfect puzzle for young paleontology enthusiasts! This giant, floor-sized puzzle features triceratops, stegosaurus, brontosaurus, and other dinosaurs living in perfect harmony! Puzzles are the perfect project for children and for family activities. Children feel challenged by the task, and proud of its completion! Age: 5+ Piece Count: 100 glossy pieces that fit and snap together with ease. Puzzle Size: 27 x 18 inches when finished.",
                    ImageName = "dinosaurs.jpg"
                },
                new Product
                {
                    ProductId = 13,
                    CategoryId = 3,
                    ProductName = "Tree of Life 1000 Piece Puzzle",
                    ProductDate = DateTime.Now,
                    Price = 26.99m,
                    Description = "Puzzle your way through the Tree of Life, featuring a wild abundance of plants and animals. 1000 piece jigsaw puzzles are a great activity for the whole family to enjoy. The Tree of Life is inspired by a medieval tapestry. Illustrated by Jennifer Orkin Lewis @augustwren.",
                    ImageName = "tree-of-life.webp"
                },
                new Product
                {
                    ProductId = 14,
                    CategoryId = 4,
                    ProductName = "Nerf Elite 2.0 Ultimate Blaster Pack",
                    ProductDate = DateTime.Now,
                    Price = 33.99m,
                    Description = "Get ready for dart-blasting battles with the Nerf Elite 2.0 Ultimate Blaster Pack that includes 3 Nerf Elite 2.0 blasters, 50 Nerf Elite foam darts, detachable scope, and detachable barrel. The blasters are easy to load, prime, and fire, so they're perfect for first-time Nerf battlers. It's a great gift set for anyone new to Nerf dart games and for Nerf fans building their blaster collection. The Eaglepoint RD-8 blaster features an 8-dart rotating drum, unleashes 8 darts in a row with bolt-action priming, and has onboard dart storage, 3 tactical rails, and a barrel attachment point for the barrel. The Tetrad QS-4 blaster features 4-dart blasting, fires 4 darts in a row with pump-action priming, and has a tactical rail. The Trio TD-3 blaster launches 3 darts in a row and has a tactical rail. Attach the scope to a tactical rail on any of the 3 blasters to customize for every mission or battle. Eyewear recommended (not included).",
                    ImageName = "nerf-guns.webp"
                },
                new Product
                {
                    ProductId = 15,
                    CategoryId = 4,
                    ProductName = "Lego Classic Creative Large Brick Box",
                    ProductDate = DateTime.Now,
                    Price = 59.99m,
                    Description = "Build up a storm with this big box of classic LEGO® bricks in 33 different colors. With lots of different windows and doors, along with other special pieces to inspire you, you can really run with your imagination. With some ideas to get you started, this set provides the perfect creative toolkit for budding builders of all ages to enjoy some classic LEGO construction. It comes in a convenient plastic storage box and is an ideal supplement to any existing LEGO collection.",
                    ImageName = "lego.jpg"
                },
                new Product
                {
                    ProductId = 16,
                    CategoryId = 4,
                    ProductName = "Hot Wheels 1:64 Scale Die-Cast Toy Cars 5-Pack",
                    ProductDate = DateTime.Now,
                    Price = 5.69m,
                    Description = "Hit the gas on any Hot Wheels collection with a 5-pack of assorted vehicles in 1:64 scale. Each die-cast toy car or truck features authentic details and eye-catching decos that kids and collectors love. These packs all have a specific theme to appeal to collectors and car enthusiasts alike. Vehicles are perfect for play or display kids and collectors will want them all. Each pack sold separately. Subject to availability. Styles, colors and decorations may vary.",
                    ImageName = "hot-wheels.jpg"
                },
                new Product
                {
                    ProductId = 17,
                    CategoryId = 4,
                    ProductName = "Rubik's Cube",
                    ProductDate = DateTime.Now,
                    Price = 9.36m,
                    Description = "The Rubik’s Cube is the classic color-matching puzzle that can be enjoyed at home or on the move. The original, classic 3x3 Rubik’s Cube is a highly addictive brain teaser puzzle that has fascinated fans all around the world for decades. The Rubiks Cube features six different sides, each made up of nine colorful squares. A must-have for puzzle lovers, the aim is to try to twist and turn the Rubix Cube to its original state, with every side having the same solid color. There are... wait for it... 43,252,003,274,489,856,000 ways of arranging the squares, and only one of these is the solution. Turn and twist away – can you solve it? The new and improved Rubik’s Cube 3x3 features a mechanism that results in smoother, faster, and more reliable play. The traditional stickers have been replaced with plastic tiles which means no fading, peeling, or cheating. The original Rubik’s Cube is a true combination of math, art, and science- it is meant to challenge your mind and problem-solving skills. The 3x3 Cube is the world’s best-known puzzle and has fascinated fans since its 1980 launch. We believe that anyone can “twist, turn and learn” to become a Rubik’s Cube solver. Not only is this the most loved of all puzzle games, but it has also become a crowd-favorite fidget pack for stress relief. Rubik's Cubes also make the great gifts for kids who love sensory toys. No matter where you are, bring along your Rubik’s Cube to keep your hands busy and your mind moving. This classic toy is great for teen boys gift ideas or holiday stocking stuffers- it is the present that never goes out of style. Do you have what it takes to solve the most iconic puzzle in the world?",
                    ImageName = "rubiks-cube.jpg"
                }
            );
        }
    }
}
