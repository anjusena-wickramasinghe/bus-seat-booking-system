using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusSeatBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddBusLayout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BusLayout",
                table: "BusSchedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusLayout",
                table: "BusSchedules");
        }
    }
}
