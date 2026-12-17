using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lingo.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLessonPartsCompleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "parts_completed",
                table: "lesson_completions",
                type: "integer",
                nullable: false,
                defaultValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "parts_completed",
                table: "lesson_completions");
        }
    }
}
