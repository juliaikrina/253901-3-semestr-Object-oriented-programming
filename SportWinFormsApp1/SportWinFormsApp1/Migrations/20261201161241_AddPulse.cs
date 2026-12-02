using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportWinFormsApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddPulse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Avg",
                table: "Workouts",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Max",
                table: "Workouts",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Min",
                table: "Workouts",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avg",
                table: "Workouts");

            migrationBuilder.DropColumn(
                name: "Max",
                table: "Workouts");

            migrationBuilder.DropColumn(
                name: "Min",
                table: "Workouts");
        }
    }
}
