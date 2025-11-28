using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CongestionTax.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TollFeeTimes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StartHour = table.Column<int>(type: "INTEGER", nullable: false),
                    StartMinute = table.Column<int>(type: "INTEGER", nullable: false),
                    EndHour = table.Column<int>(type: "INTEGER", nullable: false),
                    EndMinute = table.Column<int>(type: "INTEGER", nullable: false),
                    Amount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TollFeeTimes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TollFreeDates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TollFreeDates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TollFreeVehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VehicleType = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TollFreeVehicles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TollFeeTimes",
                columns: new[] { "Id", "Amount", "EndHour", "EndMinute", "StartHour", "StartMinute" },
                values: new object[,]
                {
                    { 1, 8, 6, 29, 6, 0 },
                    { 2, 13, 6, 59, 6, 30 },
                    { 3, 18, 7, 59, 7, 0 },
                    { 4, 13, 8, 29, 8, 0 },
                    { 5, 8, 14, 59, 8, 30 },
                    { 6, 13, 15, 29, 15, 0 },
                    { 7, 18, 16, 59, 15, 30 },
                    { 8, 13, 17, 59, 17, 0 },
                    { 9, 8, 18, 29, 18, 0 },
                    { 10, 0, 5, 59, 18, 30 }
                });

            migrationBuilder.InsertData(
                table: "TollFreeDates",
                columns: new[] { "Id", "Date" },
                values: new object[,]
                {
                    { 1, new DateTime(2013, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2013, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2013, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2013, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2013, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2013, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, new DateTime(2013, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, new DateTime(2013, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, new DateTime(2013, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, new DateTime(2013, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, new DateTime(2013, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "TollFreeVehicles",
                columns: new[] { "Id", "VehicleType" },
                values: new object[,]
                {
                    { 1, "Motorbike" },
                    { 2, "Emergency" },
                    { 3, "Bus" },
                    { 4, "Diplomat" },
                    { 5, "Military" },
                    { 6, "Foreign" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TollFreeVehicles_VehicleType",
                table: "TollFreeVehicles",
                column: "VehicleType",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TollFeeTimes");

            migrationBuilder.DropTable(
                name: "TollFreeDates");

            migrationBuilder.DropTable(
                name: "TollFreeVehicles");
        }
    }
}
