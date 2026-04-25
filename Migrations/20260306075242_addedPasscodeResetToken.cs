using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CITTADB_MVC.Migrations
{
    /// <inheritdoc />
    public partial class addedPasscodeResetToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PasscodeResetTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    CreatorId = table.Column<int>(type: "int", nullable: true),
                    Expiry = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasscodeResetTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PasscodeResetTokens_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PasscodeResetTokens_CreatorPasscodes_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "CreatorPasscodes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PasscodeResetTokens_CompanyId",
                table: "PasscodeResetTokens",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PasscodeResetTokens_CreatorId",
                table: "PasscodeResetTokens",
                column: "CreatorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PasscodeResetTokens");
        }
    }
}
