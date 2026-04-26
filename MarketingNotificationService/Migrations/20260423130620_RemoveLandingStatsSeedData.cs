using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketingNotificationService.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLandingStatsSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LandingPageStats",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "LandingPageStats",
                columns: new[] { "Id", "HiredThisMonthCount", "LastUpdatedAtUtc", "MonthKey", "TotalHiredCount", "TotalStudentCount" },
                values: new object[] { 1, 0, new DateTime(2026, 4, 23, 12, 43, 56, 348, DateTimeKind.Utc).AddTicks(539), "2026-04", 0, 0 });
        }
    }
}
