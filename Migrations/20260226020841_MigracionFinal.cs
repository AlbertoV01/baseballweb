using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BaseballTeam.Migrations
{
    /// <inheritdoc />
    public partial class MigracionFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    Manager = table.Column<string>(type: "TEXT", nullable: false),
                    GamesWins = table.Column<int>(type: "INTEGER", nullable: false),
                    GamesLoses = table.Column<int>(type: "INTEGER", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    JuegosAtras = table.Column<double>(type: "REAL", nullable: false),
                    dateCreation = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    LocalTeamId = table.Column<int>(type: "INTEGER", nullable: false),
                    VisitingTeamId = table.Column<int>(type: "INTEGER", nullable: false),
                    HomeRaces = table.Column<int>(type: "INTEGER", nullable: false),
                    VisitingRaces = table.Column<int>(type: "INTEGER", nullable: false),
                    Finished = table.Column<bool>(type: "INTEGER", nullable: false),
                    dateCreation = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Games_Teams_LocalTeamId",
                        column: x => x.LocalTeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Games_Teams_VisitingTeamId",
                        column: x => x.VisitingTeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    TshirtNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    BattingAverage = table.Column<double>(type: "REAL", nullable: false),
                    TeamId = table.Column<int>(type: "INTEGER", nullable: true),
                    dateCreation = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Players_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Teams",
                columns: new[] { "Id", "City", "GamesLoses", "GamesWins", "JuegosAtras", "Manager", "Name", "Year", "dateCreation" },
                values: new object[,]
                {
                    { 1, "San Diego", 70, 92, 0.0, "Mike Shildt", "Padres", 2026, new DateTime(2026, 2, 26, 2, 8, 40, 828, DateTimeKind.Utc).AddTicks(5094) },
                    { 2, "Los Angeles", 72, 90, 0.0, "Dave Roberts", "Dodgers", 2026, new DateTime(2026, 2, 26, 2, 8, 40, 828, DateTimeKind.Utc).AddTicks(6840) },
                    { 3, "San Diego", 80, 82, 0.0, "Mike Shildt", "Padres", 2025, new DateTime(2026, 2, 26, 2, 8, 40, 828, DateTimeKind.Utc).AddTicks(6843) },
                    { 4, "Los Angeles", 62, 100, 0.0, "Dave Roberts", "Dodgers", 2025, new DateTime(2026, 2, 26, 2, 8, 40, 828, DateTimeKind.Utc).AddTicks(6844) },
                    { 5, "Boston", 81, 81, 0.0, "Alex Cora", "Boston Red Sox", 2024, new DateTime(2026, 2, 26, 2, 8, 40, 828, DateTimeKind.Utc).AddTicks(6846) },
                    { 6, "Toronto", 88, 74, 0.0, "John Schneider", "Blue Jays", 2024, new DateTime(2026, 2, 26, 2, 8, 40, 828, DateTimeKind.Utc).AddTicks(6847) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_LocalTeamId",
                table: "Games",
                column: "LocalTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_VisitingTeamId",
                table: "Games",
                column: "VisitingTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Players_TeamId",
                table: "Players",
                column: "TeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "Teams");
        }
    }
}
