using AutoMapper;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizAnswerServices
{
    public class QuizAnswerService_GetAllAsync_UnitTests : QuizAnswerService_Base_UnitTests
    {
        [Fact]
        public async Task GetAllAsync_NoFilter_ReturnsAllQuizAnswers()
        {
            // Arrange
            var quizAnswers = new List<QuizAnswer>
            {
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = Guid.NewGuid(),
                    AnswerText = "Answer 1",
                    IsCorrect = true
                },
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = Guid.NewGuid(),
                    AnswerText = "Answer 2",
                    IsCorrect = false
                },
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = Guid.NewGuid(),
                    AnswerText = "Answer 3",
                    IsCorrect = false
                }
            };

            var expectedDtos = quizAnswers.Select(qa => new QuizAnswerDto
            {
                Id = qa.Id,
                QuestionId = qa.QuestionId,
                AnswerText = qa.AnswerText,
                IsCorrect = qa.IsCorrect
            }).ToList();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(quizAnswers.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()))
                .Returns(expectedDtos);

            // Act
            var result = await _quizAnswerService.GetAllAsync(null);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal(3, result.Data.Count());

            var resultList = result.Data.ToList();
            for (int i = 0; i < quizAnswers.Count; i++)
            {
                Assert.Equal(quizAnswers[i].Id, resultList[i].Id);
                Assert.Equal(quizAnswers[i].QuestionId, resultList[i].QuestionId);
                Assert.Equal(quizAnswers[i].AnswerText, resultList[i].AnswerText);
                Assert.Equal(quizAnswers[i].IsCorrect, resultList[i].IsCorrect);
            }

            // Verify repository and mapper were called correctly
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_EmptyRepository_ReturnsEmptyCollection()
        {
            // Arrange
            var emptyQuizAnswers = new List<QuizAnswer>();
            var emptyDtos = new List<QuizAnswerDto>();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(emptyQuizAnswers.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()))
                .Returns(emptyDtos);

            // Act
            var result = await _quizAnswerService.GetAllAsync(null);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);

            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithValidQuestionIdFilter_ReturnsFilteredQuizAnswers()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var otherQuestionId = Guid.NewGuid();

            var quizQuestion = new QuizQuestion
            {
                Id = questionId,
                Question = "Test Question",
                QuizId = Guid.NewGuid()
            };

            var allQuizAnswers = new List<QuizAnswer>
            {
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = questionId,
                    AnswerText = "Answer 1 for question",
                    IsCorrect = true
                },
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = questionId,
                    AnswerText = "Answer 2 for question",
                    IsCorrect = false
                },
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = otherQuestionId,
                    AnswerText = "Answer for other question",
                    IsCorrect = true
                }
            };

            var filteredAnswers = allQuizAnswers.Where(qa => qa.QuestionId == questionId).ToList();
            var expectedDtos = filteredAnswers.Select(qa => new QuizAnswerDto
            {
                Id = qa.Id,
                QuestionId = qa.QuestionId,
                AnswerText = qa.AnswerText,
                IsCorrect = qa.IsCorrect
            }).ToList();

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(questionId))
                .ReturnsAsync(quizQuestion);

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(allQuizAnswers.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()))
                .Returns(expectedDtos);

            // Act
            var result = await _quizAnswerService.GetAllAsync(questionId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count());
            Assert.All(result.Data, dto => Assert.Equal(questionId, dto.QuestionId));

            // Verify the correct methods were called
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(questionId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithInvalidQuestionIdFilter_ThrowsNotFoundException()
        {
            // Arrange
            var nonExistentQuestionId = Guid.NewGuid();

            // The service DOES call GetQueryAsync() first before checking if question exists
            // So we need to set up the mock for GetQueryAsync
            var someQuizAnswers = new List<QuizAnswer>
            {
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = Guid.NewGuid(), IsCorrect = false }
            };

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(someQuizAnswers.AsQueryable());

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(nonExistentQuestionId))
                .ReturnsAsync((QuizQuestion)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _quizAnswerService.GetAllAsync(nonExistentQuestionId)
            );

            Assert.Equal("Quiz question not found.", exception.Message);

            // Verify the actual service behavior: GetQueryAsync IS called before question validation
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(nonExistentQuestionId), Times.Once);
            _mapperMock.Verify(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_WithQuestionIdHavingNoAnswers_ReturnsEmptyCollection()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var quizQuestion = new QuizQuestion
            {
                Id = questionId,
                Question = "Test Question",
                QuizId = Guid.NewGuid()
            };

            var allQuizAnswers = new List<QuizAnswer>
            {
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = Guid.NewGuid(), // Different question ID
                    AnswerText = "Answer for other question",
                    IsCorrect = true
                }
            };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(questionId))
                .ReturnsAsync(quizQuestion);

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(allQuizAnswers.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()))
                .Returns(new List<QuizAnswerDto>());

            // Act
            var result = await _quizAnswerService.GetAllAsync(questionId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);

            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(questionId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<IEnumerable<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()), Times.Once);
        }
    }
}