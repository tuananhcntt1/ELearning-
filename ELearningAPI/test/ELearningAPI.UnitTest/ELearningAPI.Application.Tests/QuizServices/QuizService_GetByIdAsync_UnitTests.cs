using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_GetByIdAsync_UnitTests : QuizService_Base_UnitTests
    {
        public QuizService_GetByIdAsync_UnitTests()
        {
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsQuiz()
        {
            var quizId = Guid.NewGuid();
            var quiz = new Quiz { Id = quizId, Title = "EF CORE" };
            var quizDto = new QuizDto { Title = "EF CORE" };

            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId)).ReturnsAsync(quiz);
            _mapperMock.Setup(m => m.Map<QuizDto>(quiz)).Returns(quizDto);

            var result = await _quizService.GetByIdAsync(quizId);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("EF CORE", result.Data.Title);
        }

        [Fact]
        public async Task GetByIdAsync_NotFound_ThrowsNotFoundException()
        {
            var quizId = Guid.NewGuid();
            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId)).ReturnsAsync((Quiz)null);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _quizService.GetByIdAsync(quizId));
            Assert.Equal("Quiz not found", exception.Message);
        }
    }
}
