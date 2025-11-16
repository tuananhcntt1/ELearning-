using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Common
{
    public static class CourseHelper
    {
        public static int GetUserCourseProgressAsync(
            Course course,
            ICurrentUserService _currentUserService)
        {
            var currentUserId = _currentUserService.UserId
                ?? throw new UnauthorizedException("User is not authenticated");

            // Get all lessons in the course sections
            var lessons = course.Sections
                .SelectMany(s => s.Lessons)
                .ToList();
            int totalLessons = lessons.Count;

            // Get all quizzes in the course sections
            var quizzes = course.Sections
                .Select(s => s.Quiz)
                .Where(q => q != null)
                .ToList();
            int totalQuizzes = quizzes.Count;

            int totalItems = totalLessons + totalQuizzes;

            // If there are no lessons or quizzes, return 0% progress
            if (totalItems == 0)
            {
                return 0;
            }

            // Calculate completed lessons and passed quizzes for the current user
            var userCourses = course.UserCourses;
            int completedLessons = userCourses
                .Where(uc => uc.UserId.Equals(currentUserId) && uc.CourseId.Equals(course.Id))
                .Select(uc => uc.CompletedLesson)
                .FirstOrDefault();

            var userQuizzes = course.Sections
                .Where(s => s.Quiz != null)
                .SelectMany(s => s.Quiz!.UserQuizzes)
                .ToList();

            int passedQuizzes = userQuizzes
                .Where(uq => uq.UserId.Equals(currentUserId) &&
                             quizzes.Any(q => q.Id.Equals(uq.QuizId)))
                .GroupBy(uq => uq.QuizId)
                .Count(g => g.Any(uq => uq.IsPassed));

            int completedItems = completedLessons + passedQuizzes;

            int progress = (int)Math.Floor((double)completedItems / totalItems * 100.0);

            return progress;
        }
    }
}
