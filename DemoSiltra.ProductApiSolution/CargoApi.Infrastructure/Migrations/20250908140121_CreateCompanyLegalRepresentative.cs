using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateCompanyLegalRepresentative : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "VehicleDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "DriverDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "CompanyDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "VehicleDocuments");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "DriverDocuments");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "CompanyDocuments");
        }
    }
}
