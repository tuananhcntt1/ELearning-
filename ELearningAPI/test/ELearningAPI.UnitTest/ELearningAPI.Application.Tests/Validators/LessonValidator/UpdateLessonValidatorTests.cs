using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;
using System.Linq.Expressions;
using static ELearningAPI.Application.Validators.LessonValidator;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.LessonValidator;

public class UpdateLessonValidatorTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Section, Guid>> _sectionRepo;
    private readonly Mock<IRepository<Lesson, Guid>> _lessonRepo;

    public UpdateLessonValidatorTests()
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
    }

    [Fact]
    public async Task Id_IsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateLessonDto { Id = Guid.Empty };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Section>().AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Id)
              .WithErrorMessage("Id is required.");
    }

    [Fact]
    public async Task SectionId_IsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateLessonDto { Id = Guid.NewGuid(), SectionId = Guid.Empty };
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.SectionId)
              .WithErrorMessage("SectionId is required.");
    }

    [Fact]
    public async Task SectionId_NotFound_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var dto = new UpdateLessonDto { Id = Guid.NewGuid(), SectionId = sectionId };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Section>().AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id, SectionId = sectionId } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.SectionId)
              .WithErrorMessage("SectionId is invalid or does not exist.");
    }

    [Fact]
    public async Task Title_IsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var dto = new UpdateLessonDto { Id = Guid.NewGuid(), SectionId = sectionId, Title = "" };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id, SectionId = sectionId } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title)
              .WithErrorMessage("Title is required.");
    }

    [Fact]
    public async Task Title_TooLong_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var longTitle = new string('A', 201);
        var dto = new UpdateLessonDto { Id = Guid.NewGuid(), SectionId = sectionId, Title = longTitle };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id, SectionId = sectionId } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title)
              .WithErrorMessage("Title cannot exceed 200 characters.");
    }

    [Fact]
    public async Task PreviousId_EqualsId_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var id = Guid.NewGuid();
        var nextId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = id,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = id,
            NextId = nextId
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
                    new Lesson { Id = id,        SectionId = sectionId },
                    new Lesson { Id = nextId,    SectionId = sectionId }
            }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PreviousId)
              .WithErrorMessage("PreviousId cannot be the same as Id.");
    }

    [Fact]
    public async Task NextId_EqualsId_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var id = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = id,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = id
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
                    new Lesson { Id = prevId, SectionId = sectionId },
                    new Lesson { Id = id,     SectionId = sectionId }
            }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NextId)
              .WithErrorMessage("NextId cannot be the same as Id.");
    }

    [Fact]
    public async Task PreviousAndNextEqual_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var sameId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = sameId,
            NextId = sameId
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id, SectionId = sectionId } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PreviousId)
              .WithErrorMessage("PreviousId and NextId cannot be the same.");
    }

    [Fact]
    public async Task PreviousId_NotFound_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id, SectionId = sectionId } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PreviousId)
              .WithErrorMessage("PreviousId is invalid or does not exist.");
    }

    [Fact]
    public async Task NextId_NotFound_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Title = "Valid",
            NextId = Guid.NewGuid()
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = dto.Id, SectionId = sectionId } }.AsQueryable());
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NextId)
              .WithErrorMessage("NextId is invalid or does not exist.");
    }

    [Fact]
    public async Task BothPointersSet_ButNotAdjacent_ShouldHaveError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }
                 .AsQueryable());

        // 1) Return BOTH lessons so existence checks pass
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            // prev lesson has NextId pointing somewhere else
            new Lesson { Id = prevId, SectionId = sectionId, NextId     = Guid.NewGuid() },
            // next lesson has PreviousId pointing somewhere else
            new Lesson { Id = nextId, SectionId = sectionId, PreviousId = Guid.NewGuid() }
            }.AsQueryable());

        // 2) Reinstantiate validator now that mocks are warm
        var validator = new CreateLessonValidator(_mockUow.Object);

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = nextId,
            DurationInMinutes = 5
        };

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert: now only the adjacency rule fires on the object itself
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("Previous and Next pointers must reference two lessons that are already adjacent.");
    }

    [Fact]
    public async Task WhenPreviousAndNextValid_Adjacent_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();

        var dto = new UpdateLessonDto
        {
            Id = lessonId,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = nextId
        };

        // Section exists
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }
                 .AsQueryable());

        // Return the DTO.Id, prevId and nextId so all existence checks pass
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson { Id = lessonId, SectionId = sectionId },
            new Lesson { Id = prevId,    SectionId = sectionId, NextId     = nextId    },
            new Lesson { Id = nextId,    SectionId = sectionId, PreviousId = prevId    }
            }.AsQueryable());

        // Recreate validator so it picks up these mocks
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task OnlyPreviousSet_AndPreviousIsTail_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = null
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
                    new Lesson { Id = dto.Id, SectionId = sectionId },
                    new Lesson { Id = prevId, SectionId = sectionId, NextId = null }
            }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetByIdAsync(prevId, It.IsAny<Expression<Func<Lesson, object>>[]>()))
            .ReturnsAsync(new Lesson { Id = prevId, SectionId = sectionId, NextId = null });
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task OnlyNextSet_AndNextIsHead_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var nextId = Guid.NewGuid();
        var dto = new UpdateLessonDto
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = null,
            NextId = nextId
        };
        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
                    new Lesson { Id = dto.Id, SectionId = sectionId },
                    new Lesson { Id = nextId, SectionId = sectionId, PreviousId = null }
            }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetByIdAsync(nextId, It.IsAny<Expression<Func<Lesson, object>>[]>()))
            .ReturnsAsync(new Lesson { Id = nextId, SectionId = sectionId, PreviousId = null });
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task BothPointersNull_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Lesson { Id = lessonId, SectionId = sectionId } }.AsQueryable());
        _lessonRepo
            .Setup(r => r.GetByIdAsync(lessonId, It.IsAny<Expression<Func<Lesson, object>>[]>()))
            .ReturnsAsync(new Lesson { Id = lessonId, SectionId = sectionId });

        var dto = new UpdateLessonDto
        {
            Id = lessonId,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = null,
            NextId = null
        };
        var validator = new UpdateLessonValidator(_mockUow.Object);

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
        var lessonId = Guid.NewGuid();
        var prevId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson { Id = lessonId, SectionId = sectionId, PreviousId = null, NextId = prevId },
            new Lesson { Id = prevId, SectionId = sectionId, NextId = Guid.NewGuid() } // prevId có NextId → không phải tail
            }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetByIdAsync(lessonId, It.IsAny<Expression<Func<Lesson, object>>[]>()))
            .ReturnsAsync(new Lesson { Id = lessonId, SectionId = sectionId });

        var dto = new UpdateLessonDto
        {
            Id = lessonId,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = null
        };
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail lesson respectively.");
    }


    [Fact]
    public async Task OnlyNextSet_ButNextNotHead_ShouldHaveValidationError()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson { Id = lessonId, SectionId = sectionId, PreviousId = nextId, NextId = null },
            new Lesson { Id = nextId, SectionId = sectionId, PreviousId = Guid.NewGuid() } // nextId có PreviousId → không phải head
            }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetByIdAsync(lessonId, It.IsAny<Expression<Func<Lesson, object>>[]>()))
            .ReturnsAsync(new Lesson { Id = lessonId, SectionId = sectionId });

        var dto = new UpdateLessonDto
        {
            Id = lessonId,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = null,
            NextId = nextId
        };
        var validator = new UpdateLessonValidator(_mockUow.Object);

        // Act
        var result = await validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail lesson respectively.");
    }

    [Fact]
    public async Task WhenPreviousAndNextSameAsCurrentLesson_ShouldReturnTrue()
    {
        var sectionId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        var dto = new UpdateLessonDto
        {
            Id = lessonId,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = prevId,
            NextId = nextId
        };

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson
            {
                Id = lessonId,
                SectionId = sectionId,
                PreviousId = prevId,
                NextId = nextId
            },
            new Lesson { Id = prevId, SectionId = sectionId },
            new Lesson { Id = nextId, SectionId = sectionId }
            }.AsQueryable());

        var validator = new UpdateLessonValidator(_mockUow.Object);

        var result = await validator.TestValidateAsync(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task BothPointersNull_ShouldReturnTrue_InUpdateValidator()
    {
        var sectionId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();

        _sectionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Section { Id = sectionId } }.AsQueryable());

        _lessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new Lesson { Id = lessonId, SectionId = sectionId }
            }.AsQueryable());

        var dto = new UpdateLessonDto
        {
            Id = lessonId,
            SectionId = sectionId,
            Title = "Valid",
            PreviousId = null,
            NextId = null
        };

        var validator = new UpdateLessonValidator(_mockUow.Object);

        var result = await validator.TestValidateAsync(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

}
