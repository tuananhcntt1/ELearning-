using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELearningAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixOrderIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PreviousSectionId",
                table: "Sections",
                newName: "PreviousId");

            migrationBuilder.RenameColumn(
                name: "NextSectionId",
                table: "Sections",
                newName: "NextId");

            migrationBuilder.RenameColumn(
                name: "PreviousLessonId",
                table: "Lessons",
                newName: "PreviousId");

            migrationBuilder.RenameColumn(
                name: "NextLessonId",
                table: "Lessons",
                newName: "NextId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PreviousId",
                table: "Sections",
                newName: "PreviousSectionId");

            migrationBuilder.RenameColumn(
                name: "NextId",
                table: "Sections",
                newName: "NextSectionId");

            migrationBuilder.RenameColumn(
                name: "PreviousId",
                table: "Lessons",
                newName: "PreviousLessonId");

            migrationBuilder.RenameColumn(
                name: "NextId",
                table: "Lessons",
                newName: "NextLessonId");
        }
    }
}
