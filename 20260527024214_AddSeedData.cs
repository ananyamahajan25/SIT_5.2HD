using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aboriginal_art_gallery_api.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "Biography", "Name", "Tribe" },
                values: new object[] { 2, "Known for significant contributions to contemporary Aboriginal art.", "Clifford Possum Tjapaltjarri", "Anmatyerre" });

            migrationBuilder.InsertData(
                table: "Exhibitions",
                columns: new[] { "Id", "ExhibitionDate", "ExhibitionName", "Location" },
                values: new object[] { 2, new DateTime(2026, 7, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Dreaming Stories", "Melbourne Cultural Gallery" });

            migrationBuilder.InsertData(
                table: "Artifacts",
                columns: new[] { "Id", "ArtType", "ArtistId", "Title", "YearCreated" },
                values: new object[] { 3, "Dot Painting", 2, "Bush Medicine Dreaming", 2023 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Artifacts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Exhibitions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
