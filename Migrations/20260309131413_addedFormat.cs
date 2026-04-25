using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CITTADB_MVC.Migrations
{
    /// <inheritdoc />
    public partial class addedFormat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Format",
                table: "Kpis",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Format",
                table: "Kpis");
        }
    }
}
