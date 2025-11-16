using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizValidator
{
    public class UpdateQuizWithDetailsValidatorTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Quiz, Guid>> _mockQuizRepo;
        private readonly UpdateQuizWithDetailsValidator _validator;

        public UpdateQuizWithDetailsValidatorTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockQuizRepo = new Mock<IRepository<Quiz, Guid>>();

            _mockUow.Setup(u => u.GetRepository<Quiz, Guid>())
                    .Returns(_mockQuizRepo.Object);

            _validator = new UpdateQuizWithDetailsValidator(_mockUow.Object);
        }

        private void SetupQuizExists(Guid quizId)
        {
            _mockQuizRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Quiz> { new Quiz { Id = quizId } }.AsQueryable());
        }

        private UpdateQuizWithDetailsDto GetValidDto(Guid? id = null)
        {
            var quizId = id ?? Guid.NewGuid();
            SetupQuizExists(quizId);

            UpdateQuizAnswerWithDetailsDto updateQuizAnswerForQuestionDto1 = new UpdateQuizAnswerWithDetailsDto()
            {
                AnswerText = "4",
                IsCorrect = true
            };
            UpdateQuizAnswerWithDetailsDto updateQuizAnswerForQuestionDto2 = new UpdateQuizAnswerWithDetailsDto()
            {
                AnswerText = "4",
                IsCorrect = false
            };

            List<UpdateQuizAnswerWithDetailsDto> updateQuizAnswerForQuestionDto = new List<UpdateQuizAnswerWithDetailsDto> { updateQuizAnswerForQuestionDto1, updateQuizAnswerForQuestionDto2 };
            return new UpdateQuizWithDetailsDto
            {
                Id = quizId,
                Title = "Valid Quiz",
                TimeLimit = 30,
                PassingScore = 5,
                QuizQuestions = new List<UpdateQuizQuestionWithDetailsDto>
                {
                    new UpdateQuizQuestionWithDetailsDto
                    {
                        Question = "Sample?",
                        Points = 5,
                        QuizAnswers = updateQuizAnswerForQuestionDto
                    }
                }
            };
        }

        [Fact]
        public async Task Id_IsEmpty_ShouldHaveError()
        {
            var dto = GetValidDto(Guid.Empty);
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.Id)
                  .WithErrorMessage("Quiz ID is required.");
        }

        [Fact]
        public async Task Id_Exists_ShouldPassValidation()
        {
            var quizId = Guid.NewGuid();

            _mockQuizRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Quiz> { new Quiz { Id = quizId } }.AsQueryable());

            var dto = GetValidDto(quizId); // assumes it sets up all required fields correctly

            var result = await _validator.TestValidateAsync(dto);

            result.ShouldNotHaveValidationErrorFor(q => q.Id); // covers the async MustAsync logic
        }

        [Fact]
        public async Task Title_TooShort_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.Title = "AB";

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.Title)
                  .WithErrorMessage("Title must be at least 3 characters long.");
        }

        [Fact]
        public async Task TimeLimit_Invalid_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.TimeLimit = 0;

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.TimeLimit)
                  .WithErrorMessage("Time limit must be greater than 0.");
        }

        [Fact]
        public async Task PassingScore_Negative_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.PassingScore = -1;

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.PassingScore)
                  .WithErrorMessage("Passing score must be 0 or greater.");
        }

        [Fact]
        public async Task ValidQuiz_ShouldPass()
        {
            var dto = GetValidDto();
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
