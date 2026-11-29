using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Localize.Data.Sql.Migrations
{
    /// <inheritdoc />
    public partial class ExternalFolderDefaultCulture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultCulture",
                schema: "localize",
                table: "ExternalFolders",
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
                schema: "localize",
                table: "ExternalFolders");
        }
    }
}
