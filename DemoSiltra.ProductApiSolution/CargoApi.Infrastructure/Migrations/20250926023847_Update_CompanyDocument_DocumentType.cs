using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_CompanyDocument_DocumentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentStatus",
                table: "CompanyDocuments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentStatus",
                table: "CompanyDocuments");
        }
    }
}
