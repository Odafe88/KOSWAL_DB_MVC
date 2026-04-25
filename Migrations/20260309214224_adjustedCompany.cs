using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CITTADB_MVC.Migrations
{
    /// <inheritdoc />
    public partial class adjustedCompany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsSetupComplete",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "PasscodeHash",
                table: "Companies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSetupComplete",
                table: "Companies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PasscodeHash",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
