using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizValidator
{
    public class CreateQuizValidatorTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Section, Guid>> _mockSectionRepo;
        private readonly CreateQuizValidator _validator;

        public CreateQuizValidatorTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockSectionRepo = new Mock<IRepository<Section, Guid>>();

            _mockUow.Setup(u => u.GetRepository<Section, Guid>())
                .Returns(_mockSectionRepo.Object);

            _validator = new CreateQuizValidator(_mockUow.Object);
        }

        private void SetupSectionExists(Guid sectionId)
        {
            _mockSectionRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Section>
                {
                new Section { Id = sectionId }
                }.AsQueryable());
        }

        [Fact]
        public async Task Title_IsEmpty_ShouldHaveError()
        {
            var dto = new CreateQuizDto
            {
                Title = "",
                TimeLimit = 10,
                TotalQuestion = 5,
                PassingScore = 3,
                SectionId = Guid.NewGuid()
            };

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.Title)
                  .WithErrorMessage("Title is required.");
        }

        [Fact]
        public async Task Title_IsTooShort_ShouldHaveError()
        {
            var dto = new CreateQuizDto
            {
                Title = "Hi",
                TimeLimit = 10,
                TotalQuestion = 5,
                PassingScore = 3,
                SectionId = Guid.NewGuid()
            };

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.Title)
                  .WithErrorMessage("Title must be at least 3 characters long.");
        }

        [Fact]
        public async Task TimeLimit_LessThanOrEqualToZero_ShouldHaveError()
        {
            var dto = new CreateQuizDto
            {
                Title = "Quiz Title",
                TimeLimit = 0,
                TotalQuestion = 5,
                PassingScore = 3,
                SectionId = Guid.NewGuid()
            };

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.TimeLimit)
                  .WithErrorMessage("Time limit must be greater than 0.");
        }

        [Fact]
        public async Task TotalQuestion_LessThanOrEqualToZero_ShouldHaveError()
        {
            var dto = new CreateQuizDto
            {
                Title = "Quiz Title",
                TimeLimit = 10,
                TotalQuestion = 0,
                PassingScore = 3,
                SectionId = Guid.NewGuid()
            };

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.TotalQuestion)
                  .WithErrorMessage("Total questions must be greater than 0.");
        }

        [Fact]
        public async Task PassingScore_LessThanZero_ShouldHaveError()
        {
            var dto = new CreateQuizDto
            {
                Title = "Quiz Title",
                TimeLimit = 10,
                TotalQuestion = 5,
                PassingScore = -1,
                SectionId = Guid.NewGuid()
            };

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.PassingScore)
                  .WithErrorMessage("Passing score must be 0 or greater.");
        }

        [Fact]
        public async Task SectionId_IsEmpty_ShouldHaveError()
        {
            _validator.CascadeMode = CascadeMode.Stop;

            var dto = new CreateQuizDto
            {
                Title = "Quiz Title",
                TimeLimit = 10,
                TotalQuestion = 5,
                PassingScore = 2,
                SectionId = Guid.Empty
            };

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(q => q.SectionId)
                  .WithErrorMessage("Section ID is required.");
        }

        [Fact]
        public async Task AllFields_Valid_ShouldPass()
        {
            var sectionId = Guid.NewGuid();
            var dto = new CreateQuizDto
            {
                Title = "Valid Quiz",
                TimeLimit = 30,
                TotalQuestion = 10,
                PassingScore = 7,
                SectionId = sectionId
            };

            SetupSectionExists(sectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
