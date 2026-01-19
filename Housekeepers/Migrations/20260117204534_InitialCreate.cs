using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Housekeepers.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Housekeepers",
                columns: table => new
                {
                    HousekeeperID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Age = table.Column<int>(type: "INTEGER", maxLength: 100, nullable: false),
                    Gender = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    OnWhatsApp = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    Location = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ServiceType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1500, nullable: false),
                    ProfilePhotoUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Housekeepers", x => x.HousekeeperID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Housekeepers_IsAvailable",
                table: "Housekeepers",
                column: "IsAvailable");

            migrationBuilder.CreateIndex(
                name: "IX_Housekeepers_Location",
                table: "Housekeepers",
                column: "Location");

            migrationBuilder.CreateIndex(
                name: "IX_Housekeepers_Search",
                table: "Housekeepers",
                columns: new[] { "Location", "ServiceType", "IsAvailable" });

            migrationBuilder.CreateIndex(
                name: "IX_Housekeepers_ServiceType",
                table: "Housekeepers",
                column: "ServiceType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Housekeepers");
        }
    }
}
