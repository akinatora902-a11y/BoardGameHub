using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoardGameHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedTwentyMoreShops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Shop",
                columns: new[] { "Id", "ApprovalStatus", "Description", "Name", "Owner", "OwnerId" },
                values: new object[,]
                {
                    { new Guid("b0000000-0000-0000-0000-000000000010"), true, "Role-playing games, dice and miniatures with a play area in the back.", "Roll for Initiative", "Boyan Petkov", null },
                    { new Guid("b0000000-0000-0000-0000-000000000011"), true, "Everything for Catan fans, with weekly trading and building nights.", "Settlers' Square", "Rositsa Marinova", null },
                    { new Guid("b0000000-0000-0000-0000-000000000012"), true, "Handmade wooden game pieces and a large selection of strategy games.", "The Wooden Meeple", "Kaloyan Iliev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000013"), true, "Chess, checkers and classic two-player games with regular tournaments.", "Checkmate Corner", "Anelia Dobreva", null },
                    { new Guid("b0000000-0000-0000-0000-000000000014"), true, "Euro games, deck builders and a friendly team that teaches new games.", "Cardboard Kingdom", "Hristo Vasilev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000015"), true, "A big open space with long tables, snacks and over 300 games to try.", "Game Night Garage", "Tsvetelina Nikolova", null },
                    { new Guid("b0000000-0000-0000-0000-000000000016"), true, "Fantasy miniatures, paints and war games for beginners and veterans.", "Orc & Elf Hobby Shop", "Stefan Kirilov", null },
                    { new Guid("b0000000-0000-0000-0000-000000000017"), true, "Family games, jigsaw puzzles and cooperative games for all ages.", "Puzzle & Play", "Mihaela Yordanova", null },
                    { new Guid("b0000000-0000-0000-0000-000000000018"), true, "Basement club for tabletop role-playing campaigns and one-shot nights.", "Dungeon Master's Cellar", "Radoslav Ganev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000019"), true, "Cozy lounge with party games, drinks and themed game evenings.", "Lucky Dice Lounge", "Desislava Stoeva", null },
                    { new Guid("b0000000-0000-0000-0000-000000000020"), true, "Heavy strategy and war games with a library you can borrow from.", "Strategy Station", "Vladimir Tsonev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000021"), true, "Coffee shop where you can play any game from the shelf for free.", "Meeples & Mugs", "Gergana Paneva", null },
                    { new Guid("b0000000-0000-0000-0000-000000000022"), true, "Quiet shop with classic and abstract games, plus a reading corner.", "The Rook & Raven", "Aleksandar Mitev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000023"), true, "Tavern-style place with medieval decor and fantasy board games.", "Tabletop Tavern", "Yoana Slavova", null },
                    { new Guid("b0000000-0000-0000-0000-000000000024"), true, "Specialized dice and accessories shop with a small playing area.", "Dice Tower", "Ivaylo Zhelev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000025"), true, "Games for children and parents, with weekend workshops for kids.", "Family Game Hub", "Silvia Angelova", null },
                    { new Guid("b0000000-0000-0000-0000-000000000026"), true, "Competitive card games and tournaments held every Friday evening.", "Black Pawn Games", "Todor Rusev", null },
                    { new Guid("b0000000-0000-0000-0000-000000000027"), false, "New shop planning a launch event with crafting and adventure games.", "Quest & Craft", "Petya Hadzhieva", null },
                    { new Guid("b0000000-0000-0000-0000-000000000028"), false, "Space-themed games and a planetarium-style play room, opening soon.", "Starlight Board Games", "Emil Borisov", null },
                    { new Guid("b0000000-0000-0000-0000-000000000029"), true, "Neighborhood club with a well-loved collection and monthly game jams.", "The Last Meeple", "Nadezhda Kostova", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000029"));
        }
    }
}
