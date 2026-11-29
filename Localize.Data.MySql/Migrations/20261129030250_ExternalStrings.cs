using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Localize.Data.MySql.Migrations
{
    /// <inheritdoc />
    public partial class ExternalStrings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Localize_ExternalFolders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ScopeId = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Path = table.Column<string>(type: "varchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Localize_ExternalFolders", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Localize_ExternalStrings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    FolderId = table.Column<int>(type: "int", nullable: false),
                    RelativePath = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    CultureCode = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    TextKey = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: false),
                    KeyPath = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                    TextValue = table.Column<string>(type: "longtext", nullable: true),
                    Fingerprint = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Localize_ExternalStrings", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Localize_ExternalFolders_ScopeId",
                table: "Localize_ExternalFolders",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_Localize_ExternalStrings_FolderId_Fingerprint",
                table: "Localize_ExternalStrings",
                columns: new[] { "FolderId", "Fingerprint" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Localize_ExternalFolders");

            migrationBuilder.DropTable(
                name: "Localize_ExternalStrings");
        }
    }
}
