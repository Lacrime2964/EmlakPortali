using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class AddDemoListings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { -2, "Kiralık Daire" },
                    { -1, "Satılık Daire" }
                });

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "CategoryId", "City", "Description", "Price", "Title" },
                values: new object[,]
                {
                    { -2, -2, "İzmir", "Toplu taşımaya ve alışverişe yürüme mesafesinde.", 18500m, "Merkezde eşyalı 1+1 daire" },
                    { -1, -1, "Ankara", "Aydınlık salonlu, ara kat daire.", 3250000m, "Metroya yakın 2+1 daire" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: -1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: -1);
        }
    }
}
