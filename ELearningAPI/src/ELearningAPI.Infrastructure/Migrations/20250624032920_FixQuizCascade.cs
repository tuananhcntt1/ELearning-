using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELearningAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixQuizCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserQuizAnswers_QuizAnswers_QuizAnswerId",
                table: "UserQuizAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserQuizzes_Quizzes_QuizId",
                table: "UserQuizzes");

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuizAnswers_QuizAnswers_QuizAnswerId",
                table: "UserQuizAnswers",
                column: "QuizAnswerId",
                principalTable: "QuizAnswers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuizzes_Quizzes_QuizId",
                table: "UserQuizzes",
                column: "QuizId",
                principalTable: "Quizzes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserQuizAnswers_QuizAnswers_QuizAnswerId",
                table: "UserQuizAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserQuizzes_Quizzes_QuizId",
                table: "UserQuizzes");

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuizAnswers_QuizAnswers_QuizAnswerId",
                table: "UserQuizAnswers",
                column: "QuizAnswerId",
                principalTable: "QuizAnswers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserQuizzes_Quizzes_QuizId",
                table: "UserQuizzes",
                column: "QuizId",
                principalTable: "Quizzes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
