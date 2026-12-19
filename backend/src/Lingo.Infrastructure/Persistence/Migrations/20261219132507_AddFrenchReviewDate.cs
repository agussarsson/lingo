using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lingo.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFrenchReviewDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "last_french_review_date",
                table: "learner_stats",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "last_french_review_date",
                table: "learner_stats");
        }
    }
}
