using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lingo.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ResetExistingCompletionsToPartOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "parts_completed",
                table: "lesson_completions",
                type: "integer",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 3);

            migrationBuilder.Sql("UPDATE lesson_completions SET parts_completed = 1 WHERE parts_completed > 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "parts_completed",
                table: "lesson_completions",
                type: "integer",
                nullable: false,
                defaultValue: 3,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 1);
        }
    }
}
