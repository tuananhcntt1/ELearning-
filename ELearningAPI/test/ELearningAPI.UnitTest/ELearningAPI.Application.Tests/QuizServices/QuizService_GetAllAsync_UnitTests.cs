using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_GetAllAsync_UnitTests : QuizService_Base_UnitTests
    {
        public QuizService_GetAllAsync_UnitTests() { }

        [Fact]
        public async Task GetAllAsync_NoCourseId_ReturnsAllQuizzes()
        {
            // Arrange
            var quizzes = new List<Quiz>
            {
                new Quiz { Id = Guid.NewGuid(), Title = "Quiz 1" },
                new Quiz { Id = Guid.NewGuid(), Title = "Quiz 2" }
            };

            var quizDtos = new List<QuizDto>
            {
                new QuizDto { Title = "Quiz 1" },
                new QuizDto { Title = "Quiz 2" }
            };

            _unitOfWorkMock
                .Setup(u => u.GetRepository<Quiz, Guid>().GetQueryAsync())
                .ReturnsAsync(quizzes.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(quizDtos);

            // Act
            var result = await _quizService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count());
        }

        [Fact]
        public async Task GetAllAsync_WithCourseId_ReturnsFilteredQuizzes()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            var quizzes = new List<Quiz>
            {
                new Quiz { Id = Guid.NewGuid(), Title = "Quiz 1", Section = new Section { CourseId = courseId } },
                new Quiz { Id = Guid.NewGuid(), Title = "Quiz 2", Section = new Section { CourseId = Guid.NewGuid() } }
            };

            var expectedFilteredQuizDtos = new List<QuizDto>
            {
                new QuizDto { Title = "Quiz 1" }
            };

            _unitOfWorkMock
                .Setup(u => u.GetRepository<Quiz, Guid>().GetQueryAsync())
                .ReturnsAsync(quizzes.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizDto>>(It.Is<IEnumerable<Quiz>>(q => q.Count() == 1)))
                .Returns(expectedFilteredQuizDtos);

            // Act
            var result = await _quizService.GetAllAsync(courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
            Assert.Equal("Quiz 1", result.Data.First().Title);
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
        {
            // Arrange
            var quizzes = new List<Quiz>();
            var quizDtos = new List<QuizDto>();

            _unitOfWorkMock
                .Setup(u => u.GetRepository<Quiz, Guid>().GetQueryAsync())
                .ReturnsAsync(quizzes.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(quizDtos);

            // Act
            var result = await _quizService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }

        [Fact]
        public async Task GetAllAsync_WithCourseId_NoMatchingQuizzes_ReturnsEmptyList()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            var quizzes = new List<Quiz>
            {
                new Quiz { Id = Guid.NewGuid(), Title = "Quiz A", Section = new Section { CourseId = Guid.NewGuid() } }
            };

            _unitOfWorkMock
                .Setup(u => u.GetRepository<Quiz, Guid>().GetQueryAsync())
                .ReturnsAsync(quizzes.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizDto>>(It.Is<IEnumerable<Quiz>>(q => !q.Any())))
                .Returns(new List<QuizDto>());

            // Act
            var result = await _quizService.GetAllAsync(courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }
    }
}
