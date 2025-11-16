using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_CreateAsync_UnitTests : QuizService_Base_UnitTests
    {
        public QuizService_CreateAsync_UnitTests() { }

        [Fact]
        public async Task CreateAsync_ValidInput_ReturnsCreatedQuiz()
        {
            // Arrange
            var createDto = new CreateQuizDto { Title = "New Quiz" };
            var quizEntity = new Quiz { Id = Guid.NewGuid(), Title = "New Quiz" };
            var quizDto = new QuizDto { Id = quizEntity.Id, Title = "New Quiz" };

            _mapperMock.Setup(m => m.Map<Quiz>(createDto)).Returns(quizEntity);
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().AddAsync(quizEntity)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mapperMock.Setup(m => m.Map<QuizDto>(quizEntity)).Returns(quizDto);

            // Act
            var result = await _quizService.CreateAsync(createDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("New Quiz", result.Data.Title);
            Assert.Equal("Quiz created successfully", result.Message);
        }
    }
}
