using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elevate.Persistentie.Entities.Migrations
{
    /// <inheritdoc />
    public partial class RouteEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AngelType",
                table: "Route",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MovementType",
                table: "Route",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TechnicalStyle",
                table: "Route",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AngelType",
                table: "Route");

            migrationBuilder.DropColumn(
                name: "MovementType",
                table: "Route");

            migrationBuilder.DropColumn(
                name: "TechnicalStyle",
                table: "Route");
        }
    }
}
