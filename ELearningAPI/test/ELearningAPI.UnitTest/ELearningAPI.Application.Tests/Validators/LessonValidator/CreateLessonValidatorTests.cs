using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;
using static ELearningAPI.Application.Validators.LessonValidator;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.LessonValidator;

public class CreateLessonValidatorTests
{
    private readonly CreateLessonValidator _validator;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Section, Guid>> _sectionRepo;
    private readonly Mock<IRepository<Lesson, Guid>> _lessonRepo;

    public CreateLessonValidatorTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _sectionRepo = new Mock<IRepository<Section, Guid>>();
        _lessonRepo = new Mock<IRepository<Lesson, Guid>>();

        _mockUow
            .Setup(u => u.GetRepository<Section, Guid>())
            .Returns(_sectionRepo.Object);
        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_lessonRepo.Object);

        _validator = new CreateLessonValidator(_mockUow.Object);
    }

    [Fact]
    public async Task SectionId_IsEmpty_ShouldHaveError()
    {
        var dto = new CreateLessonDto
        {
            SectionId = Guid.Empty,
            Title = "Valid Title"
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.SectionId)
              .WithErrorMessage("SectionId is required.");
    }

    [Fact]
    public async Task SectionId_NotFound_ShouldHaveError()
    {
        var sectionId = Guid.NewGuid();
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Section>().AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid Title"
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.SectionId)
              .WithErrorMessage("SectionId is invalid or does not exist.");
    }

    [Fact]
    public async Task Title_IsEmpty_ShouldHaveError()
    {
        // Arrange valid section so Title is the only failing rule
        var sectionId = Guid.NewGuid();
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = ""
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.Title)
              .WithErrorMessage("Title is required.");
    }

    [Fact]
    public async Task Title_TooLong_ShouldHaveError()
    {
        var sectionId = Guid.NewGuid();
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = new string('A', 201)
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.Title)
              .WithErrorMessage("Title cannot exceed 200 characters.");
    }

    [Fact]
    public async Task PreviousAndNextEqual_ShouldHaveError()
    {
        var sectionId = Guid.NewGuid();
        var sameId = Guid.NewGuid();

        // Stub section exist
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        // Stub lesson existence check
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] {
                    new Lesson { Id = sameId, SectionId = sectionId },
            }.AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = sameId,
            NextId = sameId
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.PreviousId)
              .WithErrorMessage("PreviousId and NextId cannot be the same.");
    }

    [Fact]
    public async Task NextId_NotFound_ShouldHaveError()
    {
        var sectionId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        // No lessons returned → invalid NextId
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            NextId = nextId
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.NextId)
              .WithErrorMessage("NextId is invalid or does not exist.");
    }

    [Fact]
    public async Task BothPointersNotAdjacent_ShouldHaveError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }
                 .AsQueryable());

        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] {
            new Lesson { Id = prevId, SectionId = sectionId, NextId     = Guid.NewGuid() },
            new Lesson { Id = nextId, SectionId = sectionId, PreviousId = Guid.NewGuid() }
            }.AsQueryable());

        // **Re-create validator now that mocks are ready**
        var validator = new CreateLessonValidator(_mockUow.Object);

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = nextId
        };

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("Previous and Next pointers must reference two lessons that are already adjacent.");
    }

    [Fact]
    public async Task Valid_FirstLesson_ShouldNotHaveAnyErrors()
    {
        var sectionId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        // No existing lessons → first in list is allowed
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = null,
            NextId = null,
            DurationInMinutes = 5
        };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task DurationInMinutes_ZeroOrNegative_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable()); // no existing lessons

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid Title",
            DurationInMinutes = 0,
            PreviousId = null,
            NextId = null
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DurationInMinutes)
              .WithErrorMessage("DurationInMinutes must be greater than 0.");
    }

    [Fact]
    public async Task VideoUrl_TooLong_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            VideoUrl = new string('A', 1001),
            DurationInMinutes = 5
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.VideoUrl)
              .WithErrorMessage("Video URL cannot exceed 1000 characters.");
    }

    [Fact]
    public async Task BothPointersSet_ValidAdjacent_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson { Id = prevId, SectionId = sectionId, NextId     = nextId },
            new Lesson { Id = nextId, SectionId = sectionId, PreviousId = prevId }
            }.AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid Title",
            PreviousId = prevId,
            NextId = nextId,
            DurationInMinutes = 10
        };

        var validator = new CreateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }


    [Fact]
    public async Task OnlyPreviousSet_ButPreviousNotTail_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson { Id = prevId, SectionId = sectionId, NextId = Guid.NewGuid() }
            }.AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = null,
            DurationInMinutes = 5
        };

        var validator = new CreateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail lesson respectively.");
    }
    [Fact]
    public async Task OnlyNextSet_ButNextNotHead_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson
            {
                Id = nextId,
                SectionId = sectionId,
                PreviousId = Guid.NewGuid() // ❌ not head
            }
            }.AsQueryable());

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = null,
            NextId = nextId,
            DurationInMinutes = 5
        };

        var validator = new CreateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail lesson respectively.");
    }

}
