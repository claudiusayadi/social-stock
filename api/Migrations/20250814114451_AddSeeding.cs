using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4574cb52-72de-4e8c-9a56-8d1ecaf53f92");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c6534471-b6fc-45e6-baf1-1085df53c7aa");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "87cdf36e-4c2c-46e3-b834-e53b679438bc", null, "Admin", "ADMIN" },
                    { "ba102bc3-a2d8-4686-8542-1302e50e3e13", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "87cdf36e-4c2c-46e3-b834-e53b679438bc");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ba102bc3-a2d8-4686-8542-1302e50e3e13");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "4574cb52-72de-4e8c-9a56-8d1ecaf53f92", null, "User", "USER" },
                    { "c6534471-b6fc-45e6-baf1-1085df53c7aa", null, "Admin", "ADMIN" }
                });
        }
    }
}
