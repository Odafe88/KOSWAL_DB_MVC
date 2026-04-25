using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CITTADB_MVC.Migrations
{
    /// <inheritdoc />
    public partial class addedemail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Email",
                table: "CreatorPasscodes",
                newName: "SmtpUsername");

            migrationBuilder.AddColumn<string>(
                name: "ReceiverEmail",
                table: "CreatorPasscodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SenderEmail",
                table: "CreatorPasscodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SmtpHost",
                table: "CreatorPasscodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SmtpPassword",
                table: "CreatorPasscodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SmtpPort",
                table: "CreatorPasscodes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceiverEmail",
                table: "CreatorPasscodes");

            migrationBuilder.DropColumn(
                name: "SenderEmail",
                table: "CreatorPasscodes");

            migrationBuilder.DropColumn(
                name: "SmtpHost",
                table: "CreatorPasscodes");

            migrationBuilder.DropColumn(
                name: "SmtpPassword",
                table: "CreatorPasscodes");

            migrationBuilder.DropColumn(
                name: "SmtpPort",
                table: "CreatorPasscodes");

            migrationBuilder.RenameColumn(
                name: "SmtpUsername",
                table: "CreatorPasscodes",
                newName: "Email");
        }
    }
}
