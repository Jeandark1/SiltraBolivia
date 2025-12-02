using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addpackagecolumnas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // --- Cambio de nombre de columna ---
            migrationBuilder.RenameColumn(
                name: "DestinationAddress",
                table: "PackageLoads",
                newName: "DestinationAddressFinal");


            // agregar nuevas columnas
            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "PackageLoads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
            name: "ContentType",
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
                name: "IsDangerous",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresCooling",
                table: "PackageLoads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsHighValue",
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

            migrationBuilder.AddColumn<decimal>(
                name: "CargoHeight",
                table: "PackageLoads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CargoWidth",
                table: "PackageLoads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CargoLength",
                table: "PackageLoads",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            // --- Revertir los nuevos campos ---
            migrationBuilder.DropColumn(name: "Title", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "ContentType", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "Pieces", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "IsFragile", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "IsPerishable", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "IsDangerous", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "RequiresCooling", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "IsHighValue", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "Photo", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "CargoHeight", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "CargoWidth", table: "PackageLoads");
            migrationBuilder.DropColumn(name: "CargoLength", table: "PackageLoads");

            // --- Restaurar nombre original ---
            migrationBuilder.RenameColumn(
                name: "DestinationAddressFinal",
                table: "PackageLoads",
                newName: "DestinationAddress");

            
        }
    }
}
