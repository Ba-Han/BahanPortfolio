using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BahanPortfolio.API.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectYearRange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EndYear",
                table: "Projects",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartYear",
                table: "Projects",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYear",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "StartYear",
                table: "Projects");
        }
    }
}
