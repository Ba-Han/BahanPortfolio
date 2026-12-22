using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BahanPortfolio.API.Migrations
{
    /// <inheritdoc />
    public partial class AddChallengeAndSolutionToProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Challenge",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Solution",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Challenge",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Solution",
                table: "Projects");
        }
    }
}
