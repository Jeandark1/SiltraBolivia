using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_EntitysDocuments_DocumentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentStatus",
                table: "VehicleDocuments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DocumentStatus",
                table: "DriverDocuments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "DriverDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentStatus",
                table: "VehicleDocuments");

            migrationBuilder.DropColumn(
                name: "DocumentStatus",
                table: "DriverDocuments");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "DriverDocuments");
        }
    }
}
