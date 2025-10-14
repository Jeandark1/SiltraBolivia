using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_PackageLoad_CargoLoad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CargoDescription",
                table: "PackageLoads",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<decimal>(
                name: "CargoLength",
                table: "PackageLoads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CargoWidth",
                table: "PackageLoads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Cargoheight",
                table: "PackageLoads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "PackageLoads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDangerous",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFragile",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPerishable",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IshighValue",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Photo",
                table: "PackageLoads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Pieces",
                table: "PackageLoads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "RequiresCooling",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "PackageLoads",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoLength",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "CargoWidth",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "Cargoheight",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "IsDangerous",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "IsFragile",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "IsPerishable",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "IshighValue",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "Photo",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "Pieces",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "RequiresCooling",
                table: "PackageLoads");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "PackageLoads");

            migrationBuilder.AlterColumn<string>(
                name: "CargoDescription",
                table: "PackageLoads",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
