using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Localize.Data.Npgsql.Migrations
{
    /// <inheritdoc />
    public partial class ExternalStrings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExternalFolders",
                schema: "localize",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScopeId = table.Column<string>(type: "character varying(64)", unicode: false, maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Path = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalFolders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalStrings",
                schema: "localize",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FolderId = table.Column<int>(type: "integer", nullable: false),
                    RelativePath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CultureCode = table.Column<string>(type: "character varying(32)", unicode: false, maxLength: 32, nullable: false),
                    TextKey = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    KeyPath = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    TextValue = table.Column<string>(type: "text", nullable: true),
                    Fingerprint = table.Column<string>(type: "character varying(64)", unicode: false, maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalStrings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalFolders_ScopeId",
                schema: "localize",
                table: "ExternalFolders",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalStrings_FolderId_Fingerprint",
                schema: "localize",
                table: "ExternalStrings",
                columns: new[] { "FolderId", "Fingerprint" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExternalFolders",
                schema: "localize");

            migrationBuilder.DropTable(
                name: "ExternalStrings",
                schema: "localize");
        }
    }
}
