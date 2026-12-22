using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCookieSubs.Shared.Database.Migrations
{
    /// <inheritdoc />
    public partial class V12RefreshReconcile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RefreshRequested",
                table: "library_paths",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "FileMtimeMs",
                table: "library_path_items",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "library_path_items",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefreshRequested",
                table: "library_paths");

            migrationBuilder.DropColumn(
                name: "FileMtimeMs",
                table: "library_path_items");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "library_path_items");
        }
    }
}
