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
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizValidator
{
    public class CreateQuizWithDetailsValidatorTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<Section, Guid>> _mockSectionRepo;
        private readonly CreateQuizWithDetailsValidator _validator;

        public CreateQuizWithDetailsValidatorTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockSectionRepo = new Mock<IRepository<Section, Guid>>();

            _mockUnitOfWork.Setup(u => u.GetRepository<Section, Guid>())
                .Returns(_mockSectionRepo.Object);

            _validator = new CreateQuizWithDetailsValidator(_mockUnitOfWork.Object);
        }

        private void SetupSectionExists(Guid sectionId)
        {
            _mockSectionRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Section> { new Section { Id = sectionId } }.AsQueryable());
        }

        [Fact]
        public async Task Title_IsEmpty_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.Title = "";

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Title)
                .WithErrorMessage("Title is required.");
        }

        [Fact]
        public async Task Title_TooShort_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.Title = "Hi";

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Title)
                .WithErrorMessage("Title must be at least 3 characters long.");
        }

        [Fact]
        public async Task TimeLimit_Zero_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.TimeLimit = 0;

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.TimeLimit)
                .WithErrorMessage("Time limit must be greater than 0.");
        }

        [Fact]
        public async Task PassingScore_Negative_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.PassingScore = -1;

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.PassingScore)
                .WithErrorMessage("Passing score must be 0 or greater.");
        }

        [Fact]
        public async Task SectionId_Empty_ShouldHaveError()
        {
            _validator.CascadeMode = CascadeMode.Stop;

            var dto = GetValidDto();
            dto.SectionId = Guid.Empty;

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.SectionId)
                .WithErrorMessage("Section ID is required.");
        }

        [Fact]
        public async Task SectionId_Exists_ShouldValidation()
        {
            var dto = GetValidDto();
            var sectionId = dto.SectionId;

            _mockSectionRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Section>
                {
            new Section { Id = sectionId }
                }.AsQueryable());

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldNotHaveValidationErrorFor(x => x.SectionId); // triggers the line, doesn't fail
        }

        [Fact]
        public async Task QuizQuestions_Empty_ShouldHaveError()
        {
            var dto = GetValidDto();
            dto.QuizQuestions = new List<CreateQuizQuestionForQuizDto>();

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.QuizQuestions)
                .WithErrorMessage("At least one question is required.");
        }

        [Fact]
        public async Task ValidDto_ShouldPass()
        {
            var dto = GetValidDto();

            SetupSectionExists(dto.SectionId);

            var result = await _validator.TestValidateAsync(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }

        private CreateQuizWithDetailsDto GetValidDto()
        {
            CreateQuizAnswerForQuestionDto createQuizAnswerForQuestionDto1 = new CreateQuizAnswerForQuestionDto()
            {
                AnswerText = "4",
                IsCorrect = true
            };
            CreateQuizAnswerForQuestionDto createQuizAnswerForQuestionDto2 = new CreateQuizAnswerForQuestionDto()
            {
                AnswerText = "4",
                IsCorrect = false
            };

            List<CreateQuizAnswerForQuestionDto> createQuizAnswerForQuestionDtoList = new List<CreateQuizAnswerForQuestionDto> { createQuizAnswerForQuestionDto1, createQuizAnswerForQuestionDto2 };

            return new CreateQuizWithDetailsDto
            {
                Title = "Valid Title",
                TimeLimit = 15,
                PassingScore = 5,
                SectionId = Guid.NewGuid(),
                QuizQuestions = new List<CreateQuizQuestionForQuizDto>
                {
                    new CreateQuizQuestionForQuizDto
                    {
                        Question = "What is 2 + 2?",
                        Points = 15,
                        QuizAnswers = createQuizAnswerForQuestionDtoList
                    }
                }
            };
        }
    }
}
