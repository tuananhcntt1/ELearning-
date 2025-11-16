using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizValidator
{
    public class UpdateQuizValidatorTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Quiz, Guid>> _mockQuizRepo;
        private readonly UpdateQuizValidator _validator;

        public UpdateQuizValidatorTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockQuizRepo = new Mock<IRepository<Quiz, Guid>>();

            _mockUow.Setup(u => u.GetRepository<Quiz, Guid>())
                    .Returns(_mockQuizRepo.Object);

            _validator = new UpdateQuizValidator(_mockUow.Object);
        }

        private void SetupQuizExists(Guid quizId)
        {
            _mockQuizRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Quiz>
                {
                new Quiz { Id = quizId }
                }.AsQueryable());
        }

        [Fact]
        public async Task Id_IsEmpty_ShouldHaveError()
        {
            _validator.CascadeMode = CascadeMode.Stop;
            var dto = new UpdateQuizDto
            {
                Id = Guid.Empty
            };

            var result = await _validator.TestValidateAsync(dto);

            result.ShouldHaveValidationErrorFor(q => q.Id)
                  .WithErrorMessage("Quiz ID is required.");
        }

        [Fact]
        public async Task AllFields_NullExceptValidId_ShouldPassValidation()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            SetupQuizExists(quizId); // mock repository returns a quiz with this ID

            var dto = new UpdateQuizDto
            {
                Id = quizId,
                Title = null,
                TimeLimit = null,
                PassingScore = null
            };

            // Act
            var result = await _validator.TestValidateAsync(dto);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Title_IsTooShort_ShouldHaveError()
        {
            var quizId = Guid.NewGuid();
            SetupQuizExists(quizId);

            var dto = new UpdateQuizDto
            {
                Id = quizId,
                Title = "Hi"
            };

            var result = await _validator.TestValidateAsync(dto);

            result.ShouldHaveValidationErrorFor(q => q.Title)
                  .WithErrorMessage("Title must be at least 3 characters long.");
        }

        [Fact]
        public async Task TimeLimit_Zero_ShouldHaveError()
        {
            var quizId = Guid.NewGuid();
            SetupQuizExists(quizId);

            var dto = new UpdateQuizDto
            {
                Id = quizId,
                TimeLimit = 0
            };

            var result = await _validator.TestValidateAsync(dto);

            result.ShouldHaveValidationErrorFor(q => q.TimeLimit)
                  .WithErrorMessage("Time limit must be greater than 0.");
        }

        [Fact]
        public async Task PassingScore_Negative_ShouldHaveError()
        {
            var quizId = Guid.NewGuid();
            SetupQuizExists(quizId);

            var dto = new UpdateQuizDto
            {
                Id = quizId,
                PassingScore = -1
            };

            var result = await _validator.TestValidateAsync(dto);

            result.ShouldHaveValidationErrorFor(q => q.PassingScore)
                  .WithErrorMessage("Passing score must be 0 or greater.");
        }

        [Fact]
        public async Task All_Valid_ShouldPass()
        {
            var quizId = Guid.NewGuid();
            SetupQuizExists(quizId);

            var dto = new UpdateQuizDto
            {
                Id = quizId,
                Title = "Updated Quiz",
                TimeLimit = 30,
                PassingScore = 15
            };

            var result = await _validator.TestValidateAsync(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
