using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;
using static ELearningAPI.Application.Validators.LessonValidator;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.SectionValidator
{
    public class CreateSectionValidatorTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Section, Guid>> _sectionRepo;
        private readonly Mock<IRepository<Course, Guid>> _courseRepo;
        private readonly CreateSectionValidator _validator;

        public CreateSectionValidatorTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _sectionRepo = new Mock<IRepository<Section, Guid>>();
            _courseRepo = new Mock<IRepository<Course, Guid>>();

            _mockUow
                .Setup(u => u.GetRepository<Section, Guid>())
                .Returns(_sectionRepo.Object);
            _mockUow
                .Setup(u => u.GetRepository<Course, Guid>())
                .Returns(_courseRepo.Object);
        }

        private CreateSectionValidator CreateValidator(List<Section> sections, List<Course> courses)
        {
            _sectionRepo.Setup(r => r.GetQueryAsync()).ReturnsAsync(sections.AsQueryable());
            _courseRepo.Setup(r => r.GetQueryAsync()).ReturnsAsync(courses.AsQueryable());

            return new CreateSectionValidator(_mockUow.Object);
        }

        [Fact]
        public async Task CourseId_IsEmpty_ShouldHaveError()
        {
            var validator = CreateValidator(new(), new());
            var dto = new CreateSectionDto { CourseId = Guid.NewGuid(), Name = "Valid Name" };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.CourseId)
                  .WithErrorMessage("CourseId is invalid or does not exist.");
        }

        [Fact]
        public async Task CourseId_NotFound_ShouldHaveError()
        {
            var validator = CreateValidator(new(), new());
            var dto = new CreateSectionDto { CourseId = Guid.NewGuid(), Name = "Valid Name" };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.CourseId)
                  .WithErrorMessage("CourseId is invalid or does not exist.");
        }

        [Fact]
        public async Task Name_Empty_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var validator = CreateValidator(new(), new List<Course> { new Course { Id = courseId } });
                
            var dto = new CreateSectionDto { CourseId = courseId, Name = "" };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Name).WithErrorMessage("Name is required.");
        }

        [Fact]
        public async Task Name_TooLong_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var validator = CreateValidator(new(), new List<Course> { new Course { Id = courseId } });

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = new string('A', 201)
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Name).WithErrorMessage("Name cannot exceed 200 characters.");
        }

        [Fact]
        public async Task PreviousId_Equals_NextId_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var id = Guid.NewGuid();

            var validator = CreateValidator(new(), new List<Course> { new Course { Id = courseId } });

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Test",
                PreviousId = id,
                NextId = id
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.PreviousId)
                  .WithErrorMessage("PreviousId and NextId cannot be the same.");
        }

        [Fact]
        public async Task Invalid_PreviousId_ShouldHaveError_Valid_NextId_ShouldPass()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var invalidPreviousId = Guid.NewGuid();
            var validNextId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = validNextId, CourseId = courseId }
            };

            var validator = CreateValidator(
                sections: sections,
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Test",
                PreviousId = invalidPreviousId,
                NextId = validNextId
            };

            // Act
            var result = await validator.TestValidateAsync(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PreviousId)
                  .WithErrorMessage("PreviousId is invalid or does not exist.");

            result.ShouldNotHaveValidationErrorFor(x => x.NextId);
        }

        [Fact]
        public async Task Invalid_NextId_ShouldHaveError_Valid_PreviousId_ShouldPass()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var validPreviousId = Guid.NewGuid();
            var invalidNextId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = validPreviousId, CourseId = courseId }
            };

            var validator = CreateValidator(
                sections: sections,
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Test",
                PreviousId = validPreviousId,
                NextId = invalidNextId
            };

            // Act
            var result = await validator.TestValidateAsync(dto);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.PreviousId);

            result.ShouldHaveValidationErrorFor(x => x.NextId)
                  .WithErrorMessage("NextId is invalid or does not exist.");
        }

        [Fact]
        public async Task Not_Adjacent_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var prevId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = prevId, CourseId = courseId, NextId = Guid.NewGuid() },
                new Section { Id = nextId, CourseId = courseId }
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Test",
                PreviousId = prevId,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x).WithErrorMessage("Previous and Next pointers must reference two sections that are already adjacent.");
        }

        [Fact]
        public async Task Not_HeadOrTail_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var prevId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = prevId, CourseId = courseId, NextId = Guid.NewGuid() }
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Test",
                PreviousId = prevId,
                NextId = null
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x).WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail section respectively.");
        }

        [Fact]
        public async Task Valid_Input_ShouldPass()
        {
            var courseId = Guid.NewGuid();
            var prevId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = prevId, CourseId = courseId, NextId = nextId },
                new Section { Id = nextId, CourseId = courseId }
            };

            var courses = new List<Course> { new Course { Id = courseId } };

            var validator = CreateValidator(sections, courses);

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Valid Section",
                PreviousId = prevId,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task PreviousId_And_NextId_Null_ShouldPass_HeadOrTailValidation()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>(), // no sections needed
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "New Tail Section",
                PreviousId = null,
                NextId = null
            };

            // Act
            var result = await validator.TestValidateAsync(dto);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x);
        }

        [Fact]
        public async Task Only_NextId_Set_And_Points_To_Head_ShouldPass()
        {
            var courseId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>
                {
            new Section { Id = nextId, CourseId = courseId, PreviousId = null }
                },
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "New Head Section",
                PreviousId = null,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);

            result.ShouldNotHaveValidationErrorFor(x => x);
        }
    }
}
