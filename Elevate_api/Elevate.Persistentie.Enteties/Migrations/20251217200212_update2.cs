using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elevate.Persistentie.Entities.Migrations
{
    /// <inheritdoc />
    public partial class update2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Route_Location_LocationId",
                table: "Route");

            migrationBuilder.DropForeignKey(
                name: "FK_Session_Location_LocationId",
                table: "Session");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLocation_Location_LocationId",
                table: "UserLocation");

            migrationBuilder.DropTable(
                name: "Location");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "UserLocation",
                newName: "ClimbLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLocation_LocationId",
                table: "UserLocation",
                newName: "IX_UserLocation_ClimbLocationId");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Session",
                newName: "ClimbLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Session_LocationId",
                table: "Session",
                newName: "IX_Session_ClimbLocationId");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Route",
                newName: "ClimbLocationId");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Route",
                newName: "CreateAt");

            migrationBuilder.RenameIndex(
                name: "IX_Route_LocationId",
                table: "Route",
                newName: "IX_Route_ClimbLocationId");

            migrationBuilder.CreateTable(
                name: "ClimbLocation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClimbLocation", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Route_ClimbLocation_ClimbLocationId",
                table: "Route",
                column: "ClimbLocationId",
                principalTable: "ClimbLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Session_ClimbLocation_ClimbLocationId",
                table: "Session",
                column: "ClimbLocationId",
                principalTable: "ClimbLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLocation_ClimbLocation_ClimbLocationId",
                table: "UserLocation",
                column: "ClimbLocationId",
                principalTable: "ClimbLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Route_ClimbLocation_ClimbLocationId",
                table: "Route");

            migrationBuilder.DropForeignKey(
                name: "FK_Session_ClimbLocation_ClimbLocationId",
                table: "Session");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLocation_ClimbLocation_ClimbLocationId",
                table: "UserLocation");

            migrationBuilder.DropTable(
                name: "ClimbLocation");

            migrationBuilder.RenameColumn(
                name: "ClimbLocationId",
                table: "UserLocation",
                newName: "LocationId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLocation_ClimbLocationId",
                table: "UserLocation",
                newName: "IX_UserLocation_LocationId");

            migrationBuilder.RenameColumn(
                name: "ClimbLocationId",
                table: "Session",
                newName: "LocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Session_ClimbLocationId",
                table: "Session",
                newName: "IX_Session_LocationId");

            migrationBuilder.RenameColumn(
                name: "CreateAt",
                table: "Route",
                newName: "CreatedDate");

            migrationBuilder.RenameColumn(
                name: "ClimbLocationId",
                table: "Route",
                newName: "LocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Route_ClimbLocationId",
                table: "Route",
                newName: "IX_Route_LocationId");

            migrationBuilder.CreateTable(
                name: "Location",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Address = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Latitude = table.Column<double>(type: "double", nullable: false),
                    Longitude = table.Column<double>(type: "double", nullable: false),
                    Name = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Location", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Route_Location_LocationId",
                table: "Route",
                column: "LocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Session_Location_LocationId",
                table: "Session",
                column: "LocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLocation_Location_LocationId",
                table: "UserLocation",
                column: "LocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
