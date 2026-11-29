using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lingo.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWeakWordsAndActiveSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "meaning_wrong_count",
                table: "review_items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "weak_due_on",
                table: "review_items",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "weak_level",
                table: "review_items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "active_sessions",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lesson_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    mode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    is_intro_summary = table.Column<bool>(type: "boolean", nullable: false),
                    current_index = table.Column<int>(type: "integer", nullable: false),
                    total_steps = table.Column<int>(type: "integer", nullable: false),
                    queue_json = table.Column<string>(type: "text", nullable: false),
                    results_json = table.Column<string>(type: "text", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_active_sessions", x => new { x.user_id, x.lesson_id });
                    table.ForeignKey(
                        name: "fk_active_sessions_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "active_sessions");

            migrationBuilder.DropColumn(
                name: "meaning_wrong_count",
                table: "review_items");

            migrationBuilder.DropColumn(
                name: "weak_due_on",
                table: "review_items");

            migrationBuilder.DropColumn(
                name: "weak_level",
                table: "review_items");
        }
    }
}
