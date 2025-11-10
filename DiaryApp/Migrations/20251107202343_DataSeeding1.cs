using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class DataSeeding1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "CreatedOn", "Title" },
                values: new object[,]
                {
                    { 1, "Went to shopping with friends", new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220), "Went Shopping" },
                    { 2, "Had fun at art class", new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220), "Art Class" },
                    { 3, "Wend riding and enjoyed well", new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220), "Went Riding" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "CreatedOn", "Title" },
                values: new object[,]
                {
                    { 4, "Went to shopping with friends", new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220), "Went Shopping" },
                    { 5, "Had fun at art class", new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220), "Art Class" },
                    { 6, "Wend riding and enjoyed well", new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220), "Went Riding" }
                });
        }
    }
}
