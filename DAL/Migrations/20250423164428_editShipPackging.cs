using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class editShipPackging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TbShipingPackgingEname",
                table: "TbShipingPackging",
                newName: "ShipingPackgingEname");

            migrationBuilder.RenameColumn(
                name: "TbShipingPackgingAname",
                table: "TbShipingPackging",
                newName: "ShipingPackgingAname");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShipingPackgingEname",
                table: "TbShipingPackging",
                newName: "TbShipingPackgingEname");

            migrationBuilder.RenameColumn(
                name: "ShipingPackgingAname",
                table: "TbShipingPackging",
                newName: "TbShipingPackgingAname");
        }
    }
}
