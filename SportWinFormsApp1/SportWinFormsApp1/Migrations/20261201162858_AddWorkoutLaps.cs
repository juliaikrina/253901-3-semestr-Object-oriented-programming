using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportWinFormsApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutLaps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "WorkoutLaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LapNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Avg = table.Column<double>(type: "REAL", nullable: false),
                    Max = table.Column<double>(type: "REAL", nullable: false),
                    Min = table.Column<double>(type: "REAL", nullable: false),
                    WorkoutId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutLaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkoutLaps_Workouts_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutLaps_WorkoutId",
                table: "WorkoutLaps",
                column: "WorkoutId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkoutLaps");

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
    }
}
