using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_Entitys_CargoLoad_PackageLoad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Cargoheight",
                table: "PackageLoads",
                newName: "CargoHeight");

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentVolume",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentWeight",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxHeightCapacity",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxLengthCapacity",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxVolumeCapacity",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxWeightCapacity",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxWidthCapacity",
                table: "CargoLoads",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentVolume",
                table: "CargoLoads");

            migrationBuilder.DropColumn(
                name: "CurrentWeight",
                table: "CargoLoads");

            migrationBuilder.DropColumn(
                name: "MaxHeightCapacity",
                table: "CargoLoads");

            migrationBuilder.DropColumn(
                name: "MaxLengthCapacity",
                table: "CargoLoads");

            migrationBuilder.DropColumn(
                name: "MaxVolumeCapacity",
                table: "CargoLoads");

            migrationBuilder.DropColumn(
                name: "MaxWeightCapacity",
                table: "CargoLoads");

            migrationBuilder.DropColumn(
                name: "MaxWidthCapacity",
                table: "CargoLoads");

            migrationBuilder.RenameColumn(
                name: "CargoHeight",
                table: "PackageLoads",
                newName: "Cargoheight");
        }
    }
}
