using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGameHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentParticipantsToTournament : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentParticipants",
                table: "Tournament",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Current number of registered participants.");

            migrationBuilder.UpdateData(
                table: "Tournament",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000001"),
                column: "CurrentParticipants",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tournament",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000002"),
                column: "CurrentParticipants",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tournament",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000003"),
                column: "CurrentParticipants",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tournament",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000004"),
                column: "CurrentParticipants",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentParticipants",
                table: "Tournament");
        }
    }
}
