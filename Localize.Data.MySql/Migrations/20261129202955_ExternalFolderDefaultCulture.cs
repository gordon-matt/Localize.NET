using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Localize.Data.MySql.Migrations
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
                type: "varchar(32)",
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
