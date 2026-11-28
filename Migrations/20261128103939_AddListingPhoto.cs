using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class AddListingPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Photo",
                table: "Listings",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoContentType",
                table: "Listings",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "Photo", "PhotoContentType" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "Photo", "PhotoContentType" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Photo",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "PhotoContentType",
                table: "Listings");
        }
    }
}
