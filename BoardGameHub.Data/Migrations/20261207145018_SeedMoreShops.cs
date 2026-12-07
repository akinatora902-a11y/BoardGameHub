using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoardGameHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreShops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Shop",
                columns: new[] { "Id", "ApprovalStatus", "Description", "Name", "Owner", "OwnerId" },
                values: new object[,]
                {
                    { new Guid("b0000000-0000-0000-0000-000000000004"), true, "Relaxed cafe with more than 200 board games to play on the spot.", "Rolling Dice Cafe", "Nikolay Stoyanov", null },
                    { new Guid("b0000000-0000-0000-0000-000000000005"), true, "Card and strategy games store with regular Magic and Catan nights.", "Castle & Cards", "Elena Koleva", null },
                    { new Guid("b0000000-0000-0000-0000-000000000006"), true, "Board games, miniatures and a quiet corner for chess tournaments.", "Pawn & Pixel", "Dimitar Hristov", null },
                    { new Guid("b0000000-0000-0000-0000-000000000007"), true, "Family friendly game space with a big collection of co-op games.", "The Meeple House", "Svetla Ivanova", null },
                    { new Guid("b0000000-0000-0000-0000-000000000008"), true, "Fantasy and role-playing games shop with weekly campaigns.", "Dragon's Den Games", "Plamen Angelov", null },
                    { new Guid("b0000000-0000-0000-0000-000000000009"), true, "Seaside store with party games and tournaments every weekend.", "Board Game Harbour", "Vera Todorova", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Shop",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000009"));
        }
    }
}
