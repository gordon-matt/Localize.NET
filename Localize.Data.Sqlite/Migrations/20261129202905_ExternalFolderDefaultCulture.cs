using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Localize.Data.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class ExternalFolderDefaultCulture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultCulture",
                table: "Localize_ExternalFolders",
                type: "TEXT",
                unicode: false,
                maxLength: 32,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultCulture",
                table: "Localize_ExternalFolders");
        }
    }
}
