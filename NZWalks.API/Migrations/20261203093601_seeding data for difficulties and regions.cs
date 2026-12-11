using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class seedingdatafordifficultiesandregions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("17cbca09-16ef-460a-953f-863b2c752b8b"), "Medium" },
                    { new Guid("40a53169-0c94-4c8f-8008-e335aa4a9255"), "Hard" },
                    { new Guid("54e9f3db-e79c-40ba-a0ce-9e49cd1a5ae1"), "Easy" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("1b51a067-b207-4517-9d99-1aace5e30875"), "WGN", "Wellington", "https://example.com/images/wellington.jpg" },
                    { new Guid("3efec142-7a01-41e4-b3a6-b2c491619ce5"), "AUK", "Auckland", "https://example.com/images/auckland.jpg" },
                    { new Guid("e8d86449-7696-4ba0-b802-65b35273095d"), "CHC", "Christchurch", "https://example.com/images/christchurch.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("17cbca09-16ef-460a-953f-863b2c752b8b"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("40a53169-0c94-4c8f-8008-e335aa4a9255"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("54e9f3db-e79c-40ba-a0ce-9e49cd1a5ae1"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("1b51a067-b207-4517-9d99-1aace5e30875"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("3efec142-7a01-41e4-b3a6-b2c491619ce5"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("e8d86449-7696-4ba0-b802-65b35273095d"));
        }
    }
}
