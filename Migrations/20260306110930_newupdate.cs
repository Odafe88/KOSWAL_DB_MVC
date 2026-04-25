using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CITTADB_MVC.Migrations
{
    /// <inheritdoc />
    public partial class newupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DateColumn",
                table: "Kpis",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDateColumnString",
                table: "Kpis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastRefresh",
                table: "CompanyModules",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateColumn",
                table: "Charts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDateColumnString",
                table: "Charts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateColumn",
                table: "Kpis");

            migrationBuilder.DropColumn(
                name: "IsDateColumnString",
                table: "Kpis");

            migrationBuilder.DropColumn(
                name: "LastRefresh",
                table: "CompanyModules");

            migrationBuilder.DropColumn(
                name: "DateColumn",
                table: "Charts");

            migrationBuilder.DropColumn(
                name: "IsDateColumnString",
                table: "Charts");
        }
    }
}
