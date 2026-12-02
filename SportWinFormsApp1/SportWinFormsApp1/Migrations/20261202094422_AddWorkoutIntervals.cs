using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportWinFormsApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutIntervals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkoutLaps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkoutInterval",
                table: "WorkoutInterval");

            migrationBuilder.RenameTable(
                name: "WorkoutInterval",
                newName: "WorkoutIntervals");

            migrationBuilder.RenameColumn(
                name: "WorckoutId",
                table: "WorkoutIntervals",
                newName: "WorkoutId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkoutIntervals",
                table: "WorkoutIntervals",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkoutIntervals",
                table: "WorkoutIntervals");

            migrationBuilder.RenameTable(
                name: "WorkoutIntervals",
                newName: "WorkoutInterval");

            migrationBuilder.RenameColumn(
                name: "WorkoutId",
                table: "WorkoutInterval",
                newName: "WorckoutId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkoutInterval",
                table: "WorkoutInterval",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "WorkoutLaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WorkoutId = table.Column<int>(type: "INTEGER", nullable: false),
                    Avg = table.Column<double>(type: "REAL", nullable: false),
                    LapNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Max = table.Column<double>(type: "REAL", nullable: false),
                    Min = table.Column<double>(type: "REAL", nullable: false)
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
    }
}
