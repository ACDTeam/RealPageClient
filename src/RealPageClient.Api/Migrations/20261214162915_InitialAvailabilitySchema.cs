using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shane32.RealPageClient.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialAvailabilitySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AllowedOrigins",
                columns: table => new
                {
                    Origin = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllowedOrigins", x => x.Origin);
                });

            migrationBuilder.CreateTable(
                name: "AllowedProperties",
                columns: table => new
                {
                    PropertyId = table.Column<int>(type: "INTEGER", nullable: false),
                    PmcId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllowedProperties", x => x.PropertyId);
                });

            migrationBuilder.CreateTable(
                name: "UnitCaches",
                columns: table => new
                {
                    PropertyId = table.Column<int>(type: "INTEGER", nullable: false),
                    PmcId = table.Column<int>(type: "INTEGER", nullable: false),
                    FetchedUtcTicks = table.Column<long>(type: "INTEGER", nullable: false),
                    Payload = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitCaches", x => x.PropertyId);
                    table.ForeignKey(
                        name: "FK_UnitCaches_AllowedProperties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "AllowedProperties",
                        principalColumn: "PropertyId",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AllowedOrigins");

            migrationBuilder.DropTable(
                name: "UnitCaches");

            migrationBuilder.DropTable(
                name: "AllowedProperties");
        }
    }
}
