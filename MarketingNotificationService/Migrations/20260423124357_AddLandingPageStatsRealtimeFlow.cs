using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketingNotificationService.Migrations
{
    /// <inheritdoc />
    public partial class AddLandingPageStatsRealtimeFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GraduatesCountLogs");

            migrationBuilder.DropTable(
                name: "PlacementDataLogs");

            migrationBuilder.CreateTable(
                name: "HiredStudents",
                columns: table => new
                {
                    StudentId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    FirstHiredAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HiredStudents", x => x.StudentId);
                });

            migrationBuilder.CreateTable(
                name: "LandingPageStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TotalStudentCount = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalHiredCount = table.Column<int>(type: "INTEGER", nullable: false),
                    HiredThisMonthCount = table.Column<int>(type: "INTEGER", nullable: false),
                    MonthKey = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false),
                    LastUpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LandingPageStats", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LandingPageStats",
                columns: new[] { "Id", "HiredThisMonthCount", "LastUpdatedAtUtc", "MonthKey", "TotalHiredCount", "TotalStudentCount" },
                values: new object[] { 1, 0, new DateTime(2026, 4, 23, 12, 43, 56, 348, DateTimeKind.Utc).AddTicks(539), "2026-04", 0, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HiredStudents");

            migrationBuilder.DropTable(
                name: "LandingPageStats");

            migrationBuilder.CreateTable(
                name: "GraduatesCountLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Count = table.Column<int>(type: "INTEGER", nullable: false),
                    Month = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GraduatesCountLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlacementDataLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlacementPercentage = table.Column<double>(type: "REAL", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlacementDataLogs", x => x.Id);
                });
        }
    }
}
