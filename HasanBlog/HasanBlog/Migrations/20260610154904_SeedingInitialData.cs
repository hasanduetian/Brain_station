using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HasanBlog.Migrations
{
    /// <inheritdoc />
    public partial class SeedingInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Categories_categoryId",
                table: "Posts");

            migrationBuilder.RenameColumn(
                name: "categoryId",
                table: "Posts",
                newName: "CategoryId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Posts",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Posts_categoryId",
                table: "Posts",
                newName: "IX_Posts_CategoryId");

            migrationBuilder.RenameColumn(
                name: "Decription",
                table: "Categories",
                newName: "Description");

            migrationBuilder.AlterColumn<string>(
                name: "Author",
                table: "Posts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "All about technology and innovation.", "Technology" },
                    { 2, "Tips and insights on health and wellness.", "Health" },
                    { 3, "Exploring the world and travel experiences.", "Travel" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Author", "CategoryId", "Content", "FeatureImageUrl", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, "Hasan", 1, "Artificial Intelligence is evolving...", "https://example.com/ai.jpg", new DateTime(2026, 6, 10, 21, 48, 55, 184, DateTimeKind.Local).AddTicks(5956), "The Future of AI: Trends and Predictions" },
                    { 2, "Hasan", 2, "Healthy lifestyle tips...", "https://example.com/health.jpg", new DateTime(2026, 6, 10, 21, 48, 55, 184, DateTimeKind.Local).AddTicks(8299), "10 Tips for a Healthy Lifestyle" },
                    { 3, "Hasan", 3, "Best places to visit...", "https://example.com/travel.jpg", new DateTime(2026, 6, 10, 21, 48, 55, 184, DateTimeKind.Local).AddTicks(8305), "Top Travel Destinations for 2024" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Categories_CategoryId",
                table: "Posts",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Categories_CategoryId",
                table: "Posts");

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Posts",
                newName: "categoryId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Posts",
                newName: "ID");

            migrationBuilder.RenameIndex(
                name: "IX_Posts_CategoryId",
                table: "Posts",
                newName: "IX_Posts_categoryId");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Categories",
                newName: "Decription");

            migrationBuilder.AlterColumn<string>(
                name: "Author",
                table: "Posts",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Categories_categoryId",
                table: "Posts",
                column: "categoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
