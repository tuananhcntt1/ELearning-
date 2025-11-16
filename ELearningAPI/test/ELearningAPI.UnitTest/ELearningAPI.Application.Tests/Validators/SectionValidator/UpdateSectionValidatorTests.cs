using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.SectionValidator
{
    public class UpdateSectionValidatorTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IRepository<Section, Guid>> _sectionRepo;
        private readonly Mock<IRepository<Course, Guid>> _courseRepo;
        private readonly CreateSectionValidator _validator;

        public UpdateSectionValidatorTests()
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

        private UpdateSectionValidator CreateValidator(List<Section> sections, List<Course> courses)
        {
            var mockUow = new Mock<IUnitOfWork>();

            var mockSectionRepo = new Mock<IRepository<Section, Guid>>();
            mockSectionRepo.Setup(r => r.GetQueryAsync())
                           .ReturnsAsync(sections.AsQueryable());

            var mockCourseRepo = new Mock<IRepository<Course, Guid>>();
            mockCourseRepo.Setup(r => r.GetQueryAsync())
                          .ReturnsAsync(courses.AsQueryable());

            mockUow.Setup(u => u.GetRepository<Section, Guid>())
                   .Returns(mockSectionRepo.Object);

            mockUow.Setup(u => u.GetRepository<Course, Guid>())
                   .Returns(mockCourseRepo.Object);

            return new UpdateSectionValidator(mockUow.Object);
        }

        [Fact]
        public async Task Missing_Id_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>(),
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = Guid.Empty,
                CourseId = courseId,
                Name = "Section"
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Id)
                  .WithErrorMessage("Id is required.");
        }

        [Fact]
        public async Task Invalid_CourseId_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>(),
                courses: new List<Course>() // no courses
            );

            var dto = new UpdateSectionDto
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = "Section"
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.CourseId)
                  .WithErrorMessage("CourseId is invalid or does not exist.");
        }

        [Fact]
        public async Task Name_IsEmpty_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var validator = CreateValidator(new List<Section>(), new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = ""
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Name is required.");
        }

        [Fact]
        public async Task Name_TooLong_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var validator = CreateValidator(new List<Section>(), new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = new string('a', 201)
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Name cannot exceed 200 characters.");
        }

        [Fact]
        public async Task PreviousId_Equals_NextId_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var sharedId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>
                {
            new Section { Id = sectionId, CourseId = courseId }
                },
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Updated",
                PreviousId = sharedId,
                NextId = sharedId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.PreviousId)
                  .WithErrorMessage("PreviousId and NextId cannot be the same.");
        }

        [Fact]
        public async Task Invalid_PreviousId_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var invalidPreviousId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>
                {
            new Section { Id = sectionId, CourseId = courseId }
                },
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Updated",
                PreviousId = invalidPreviousId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.PreviousId)
                  .WithErrorMessage("PreviousId is invalid or does not exist.");
        }

        [Fact]
        public async Task Invalid_NextId_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var invalidNextId = Guid.NewGuid();

            var validator = CreateValidator(
                new List<Section> { new Section { Id = sectionId, CourseId = courseId } },
                new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Name",
                NextId = invalidNextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.NextId)
                  .WithErrorMessage("NextId is invalid or does not exist.");
        }

        [Fact]
        public async Task Valid_Previous_And_Next_ShouldPass()
        {
            var courseId = Guid.NewGuid();
            var previousId = Guid.NewGuid();
            var nextId = Guid.NewGuid();
            var currentId = Guid.NewGuid();

            var validator = CreateValidator(
                sections: new List<Section>
                {
            new Section { Id = previousId, CourseId = courseId, NextId = nextId },
            new Section { Id = nextId, CourseId = courseId, PreviousId = previousId },
            new Section { Id = currentId, CourseId = courseId }
                },
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = currentId,
                CourseId = courseId,
                Name = "Updated",
                PreviousId = previousId,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task AlreadyAdjacentSections_ShouldPass()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var prevId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var sections = new List<Section>
        {
            new Section
            {
                Id = sectionId,
                CourseId = courseId,
                PreviousId = prevId,
                NextId = nextId
            }
        };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Updated",
                PreviousId = prevId,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task PreviousId_And_NextId_Null_ShouldPass_HeadOrTailSection()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();

            var validator = CreateValidator(new List<Section>(), new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "New Section",
                PreviousId = null,
                NextId = null
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldNotHaveValidationErrorFor(x => x);
        }

        [Fact]
        public async Task Only_PreviousId_Set_Points_To_Tail_ShouldPass()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var prevId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = prevId, CourseId = courseId, NextId = null }
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Tail insert",
                PreviousId = prevId,
                NextId = null
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldNotHaveValidationErrorFor(x => x);
        }

        [Fact]
        public async Task Only_NextId_Set_Points_To_Head_ShouldPass()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = nextId, CourseId = courseId, PreviousId = null }
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Head insert",
                PreviousId = null,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldNotHaveValidationErrorFor(x => x);
        }

        [Fact]
        public async Task Only_NextId_Set_Not_Pointing_To_Head_ShouldFail()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = nextId, CourseId = courseId, PreviousId = Guid.NewGuid() } // not a head
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Invalid head insert",
                PreviousId = null,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x)
                  .WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail section respectively.");
        }

        [Fact]
        public async Task Only_PreviousId_Set_Not_Pointing_To_Tail_ShouldFail()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var prevId = Guid.NewGuid();

            var sections = new List<Section>
            {
                new Section { Id = prevId, CourseId = courseId, NextId = Guid.NewGuid() } // not a tail
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Invalid tail insert",
                PreviousId = prevId,
                NextId = null
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x)
                  .WithErrorMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail section respectively.");
        }

        [Fact]
        public async Task AlreadyAdjacent_ShouldReturnTrue()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var prevId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var existingSections = new List<Section>
            {
                new Section
                {
                    Id = sectionId,
                    CourseId = courseId,
                    Name = "Existing",
                    PreviousId = prevId,
                    NextId = nextId
                }
            };

            var validator = CreateValidator(
                sections: existingSections,
                courses: new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Updated",
                PreviousId = prevId,
                NextId = nextId
            };

            // Act
            var result = await validator.TestValidateAsync(dto);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x);
        }

        [Fact]
        public async Task NextId_Equals_Id_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();

            var validator = CreateValidator(
                new List<Section> { new Section { Id = sectionId, CourseId = courseId } },
                new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Invalid",
                NextId = sectionId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.NextId)
                  .WithErrorMessage("NextId cannot be the same as Id.");
        }

        [Fact]
        public async Task PreviousAndNextId_NotAdjacent_ShouldHaveError()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var prevId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            // Not adjacent to each other
            var sections = new List<Section>
            {
                new Section { Id = prevId, CourseId = courseId, NextId = Guid.NewGuid() },
                new Section { Id = nextId, CourseId = courseId, PreviousId = Guid.NewGuid() },
                new Section { Id = sectionId, CourseId = courseId }
            };

            var validator = CreateValidator(sections, new List<Course> { new Course { Id = courseId } });

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Moved",
                PreviousId = prevId,
                NextId = nextId
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x)
                  .WithErrorMessage("Previous and Next pointers must reference two sections that are already adjacent.");
        }

        [Fact]
        public async Task SectionNotFound_ShouldTriggerPositionValidationRules()
        {
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var prevId = Guid.NewGuid();

            var validator = CreateValidator(
                new List<Section> { /* no section with sectionId */ },
                new List<Course> { new Course { Id = courseId } }
            );

            var dto = new UpdateSectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "New",
                PreviousId = prevId, // not found
                NextId = null
            };

            var result = await validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(x => x.PreviousId)
                  .WithErrorMessage("PreviousId is invalid or does not exist.");
        }

    }
}
