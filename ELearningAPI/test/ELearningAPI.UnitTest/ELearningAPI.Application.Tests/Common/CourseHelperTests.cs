using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Common
{
    public class CourseHelperTests
    {
        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _courseId = Guid.NewGuid();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;

        public CourseHelperTests()
        {
            _currentUserServiceMock = new Mock<ICurrentUserService>();
        }

        [Fact]
        public void Throws_Unauthorized_When_User_Not_Authenticated()
        {
            // Arrange
            _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);

            // Act & Assert
            Assert.Throws<UnauthorizedException>(() =>
                CourseHelper.GetUserCourseProgressAsync(new Course(), _currentUserServiceMock.Object));
        }

        [Fact]
        public void Returns_Zero_When_No_Lessons_Or_Quizzes()
        {
            // Arrange
            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);
            var course = new Course
            {
                Sections = new List<Section>(),
                UserCourses = new List<UserCourse>()
            };

            // Act
            var result = CourseHelper.GetUserCourseProgressAsync(course, _currentUserServiceMock.Object);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void Returns_Progress_When_Only_Completed_Lessons()
        {
            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);
            var course = new Course
            {
                Id = _courseId,
                Sections = new List<Section>
            {
                new Section { Lessons = new List<Lesson> { new Lesson(), new Lesson() } }
            },
                UserCourses = new List<UserCourse>
            {
                new UserCourse { UserId = _userId, CourseId = _courseId, CompletedLesson = 1 }
            }
            };

            var result = CourseHelper.GetUserCourseProgressAsync(course, _currentUserServiceMock.Object);
            Assert.Equal(50, result); // 1 of 2 items
        }

        [Fact]
        public void Returns_Progress_When_Only_Passed_Quizzes()
        {
            var quizId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);
            var course = new Course
            {
                Id = _courseId,
                Sections = new List<Section>
            {
                new Section
                {
                    Quiz = new Quiz
                    {
                        Id = quizId,
                        UserQuizzes = new List<UserQuiz>
                        {
                            new UserQuiz { UserId = _userId, QuizId = quizId, IsPassed = true }
                        }
                    }
                }
            },
                UserCourses = new List<UserCourse>
            {
                new UserCourse { UserId = _userId, CourseId = _courseId, CompletedLesson = 0 }
            }
            };

            var result = CourseHelper.GetUserCourseProgressAsync(course, _currentUserServiceMock.Object);
            Assert.Equal(100, result); // 1 of 1 item
        }

        [Fact]
        public void Returns_Progress_When_Lessons_And_Quizzes_Are_Completed()
        {
            var quizId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);
            var course = new Course
            {
                Id = _courseId,
                Sections = new List<Section>
            {
                new Section
                {
                    Lessons = new List<Lesson> { new Lesson() },
                    Quiz = new Quiz
                    {
                        Id = quizId,
                        UserQuizzes = new List<UserQuiz>
                        {
                            new UserQuiz { UserId = _userId, QuizId = quizId, IsPassed = true }
                        }
                    }
                }
            },
                UserCourses = new List<UserCourse>
            {
                new UserCourse { UserId = _userId, CourseId = _courseId, CompletedLesson = 1 }
            }
            };

            var result = CourseHelper.GetUserCourseProgressAsync(course, _currentUserServiceMock.Object);
            Assert.Equal(100, result); // 2 of 2 items
        }

        [Fact]
        public void Returns_Progress_When_Only_One_Quiz_Attempt_Failed()
        {
            var quizId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);
            var course = new Course
            {
                Id = _courseId,
                Sections = new List<Section>
            {
                new Section
                {
                    Lessons = new List<Lesson> { },
                    Quiz = new Quiz
                    {
                        Id = quizId,
                        UserQuizzes = new List<UserQuiz>
                        {
                            new UserQuiz { UserId = _userId, QuizId = quizId, IsPassed = false }
                        }
                    }
                }
            },
                UserCourses = new List<UserCourse>
            {
                new UserCourse { UserId = _userId, CourseId = _courseId, CompletedLesson = 0 }
            }
            };

            var result = CourseHelper.GetUserCourseProgressAsync(course, _currentUserServiceMock.Object);
            Assert.Equal(0, result); // 0 of 1 item
        }
    }
}
