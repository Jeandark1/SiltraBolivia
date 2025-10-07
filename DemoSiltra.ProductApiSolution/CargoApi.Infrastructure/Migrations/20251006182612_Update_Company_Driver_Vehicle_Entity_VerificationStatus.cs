using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_Company_Driver_Vehicle_Entity_VerificationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VerificationStatus",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerificationStatus",
                table: "Vehicles");
        }
    }
}
