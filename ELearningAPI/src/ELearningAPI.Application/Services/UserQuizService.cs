using AutoMapper;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.Services
{
    public class UserQuizService : IUserQuizService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public UserQuizService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICurrentUserService currentUserService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<ApiResponse<UserQuizResultDto>> GetByIdAsync(Guid id)
        {
            var userQuiz =
                await _unitOfWork.GetRepository<UserQuiz, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("User quiz not found");

            var quiz =
                await _unitOfWork
                    .GetRepository<Quiz, Guid>()
                    .GetByIdAsync(userQuiz.QuizId, q => q.QuizQuestions)
                ?? throw new NotFoundException("Quiz not found");

            // Get all answers for the quiz
            var questionIds = quiz.QuizQuestions.Select(q => q.Id).ToList();
            var allQuizAnswers = await _unitOfWork
                .GetRepository<QuizAnswer, Guid>()
                .GetQueryAsync();
            var quizAnswers = allQuizAnswers
                .Where(qa => questionIds.Contains(qa.QuestionId))
                .ToList();

            // Get user quiz answers
            var userQuizAnswersQuery = await _unitOfWork
                .GetRepository<UserQuizAnswer, Guid>()
                .GetQueryAsync();
            var userQuizAnswers = userQuizAnswersQuery
                .Where(uqa => uqa.UserQuizId == userQuiz.Id)
                .ToList();

            // Create question results
            var quizQuestionResults = new List<QuizQuestionResultDto>();

            foreach (var question in quiz.QuizQuestions)
            {
                var questionAnswers = quizAnswers
                    .Where(qa => qa.QuestionId == question.Id)
                    .ToList();

                var quizAnswerResults = new List<QuizAnswerResultDto>();
                bool isQuestionCorrect = false;
                int earnedPoints = 0;

                // Find user's selected answer for this question (if any)
                var selectedAnswerIds = userQuizAnswers
                    .Where(uqa => questionAnswers.Select(qa => qa.Id).Contains(uqa.QuizAnswerId))
                    .Select(uqa => uqa.QuizAnswerId)
                    .ToList();

                // Create QuizAnswerResultDto for each answer option
                foreach (var answer in questionAnswers)
                {
                    bool isSelected = selectedAnswerIds.Contains(answer.Id);

                    var answerResult = new QuizAnswerResultDto
                    {
                        AnswerId = answer.Id,
                        QuestionId = answer.QuestionId,
                        AnswerText = answer.AnswerText,
                        IsCorrect = answer.IsCorrect,
                        IsSelected = isSelected,
                    };
                    quizAnswerResults.Add(answerResult);

                    if (isSelected && answer.IsCorrect)
                    {
                        isQuestionCorrect = true;
                        earnedPoints = question.Points;
                    }
                }

                // Create QuizQuestionResultDto
                var questionResult = new QuizQuestionResultDto
                {
                    QuestionId = question.Id,
                    QuizId = question.QuizId,
                    Question = question.Question,
                    Points = question.Points,
                    IsCorrect = isQuestionCorrect,
                    EarnedPoints = earnedPoints,
                    QuizAnswers = quizAnswerResults,
                };
                quizQuestionResults.Add(questionResult);
            }

            var result = new UserQuizResultDto
            {
                UserQuizId = userQuiz.Id,
                UserId = userQuiz.UserId,
                QuizId = userQuiz.QuizId,
                Score = userQuiz.Score,
                CorrectAnswers = userQuiz.CorrectAnswers,
                TotalQuestions = quiz.TotalQuestion,
                IsPassed = userQuiz.IsPassed,
                StartedAt = userQuiz.StartedAt,
                CompletedAt = userQuiz.CompletedAt ?? DateTime.MinValue,
                TimeSpentInSeconds = userQuiz.TimeSpentInSeconds,
                QuizQuestionResults = quizQuestionResults,
            };

            return ApiResponse<UserQuizResultDto>.SuccessResponse(result);
        }

        public async Task<ApiResponse<IEnumerable<UserQuizDto>>> GetAllAsync(
            Guid? quizId = null,
            Boolean? isCompleted = null,
            Boolean? isPassed = null,
            Boolean? latestAttempt = null
        )
        {
            var userQuizQuery = await _unitOfWork.GetRepository<UserQuiz, Guid>().GetQueryAsync();
            var currentUserId =
                _currentUserService.UserId
                ?? throw new UnauthorizedException("User is not authenticated");

            // Check if the current user is an admin
            bool isAdmin = _currentUserService.Roles.Contains("Admin");

            // If not admin, restrict to only user's own quizzes
            if (!isAdmin)
            {
                userQuizQuery = userQuizQuery.Where(uq => uq.UserId == currentUserId);
            }

            if (quizId.HasValue)
            {
                var quiz =
                    await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(quizId.Value)
                    ?? throw new NotFoundException("Quiz not found");
                userQuizQuery = userQuizQuery.Where(uq => uq.QuizId == quizId.Value);
            }

            if (isCompleted.HasValue)
            {
                userQuizQuery = userQuizQuery.Where(uq =>
                    isCompleted.Value ? uq.CompletedAt.HasValue : !uq.CompletedAt.HasValue
                );
            }

            if (isPassed.HasValue)
            {
                userQuizQuery = userQuizQuery.Where(uq => uq.IsPassed == isPassed.Value);
            }

            var userQuizzes = userQuizQuery.ToList();

            if (latestAttempt.HasValue && latestAttempt.Value)
            {
                userQuizzes = userQuizzes
                    .GroupBy(uq => uq.QuizId)
                    .Select(g => g.OrderByDescending(uq => uq.StartedAt).FirstOrDefault())
                    .Where(uq => uq != null)
                    .ToList();
            }

            var userQuizDtos = _mapper.Map<IEnumerable<UserQuizDto>>(userQuizzes);
            return ApiResponse<IEnumerable<UserQuizDto>>.SuccessResponse(userQuizDtos);
        }

        public async Task<ApiResponse<UserQuizStartDto>> StartQuizAsync(CreateUserQuizDto dto)
        {
            var currentUserId =
                _currentUserService.UserId
                ?? throw new UnauthorizedException("User is not authenticated");

            var includePath = new[] { "Section.Course.UserCourses" };

            var quiz =
                await _unitOfWork
                    .GetRepository<Quiz, Guid>()
                    .GetOneAsync(q => q.Id == dto.QuizId, includePath)
                ?? throw new NotFoundException("Quiz not found");

            var userCourse =
                quiz.Section!.Course.UserCourses.FirstOrDefault(uc => uc.UserId == currentUserId)
                ?? throw new BadRequestException("You are not enrolled in this course.");

            // Check if user already has an incomplete quiz attempt
            var existingUserQuiz = await _unitOfWork
                .GetRepository<UserQuiz, Guid>()
                .GetQueryAsync();

            var incompleteQuiz = existingUserQuiz.FirstOrDefault(uq =>
                uq.UserId == currentUserId && uq.QuizId == dto.QuizId && !uq.CompletedAt.HasValue
            );

            if (incompleteQuiz != null)
            {
                throw new BadRequestException(
                    "You already have an incomplete quiz attempt. Please complete it first."
                );
            }

            var userQuiz = new UserQuiz
            {
                UserId = currentUserId,
                QuizId = dto.QuizId,
                StartedAt = DateTime.UtcNow,
            };

            await _unitOfWork.GetRepository<UserQuiz, Guid>().AddAsync(userQuiz);
            await _unitOfWork.SaveChangesAsync();

            var result = new UserQuizStartDto
            {
                UserQuizId = userQuiz.Id,
                QuizId = quiz.Id,
                StartedAt = userQuiz.StartedAt,
            };

            return ApiResponse<UserQuizStartDto>.SuccessResponse(
                result,
                "Quiz started successfully"
            );
        }

        public async Task<ApiResponse<UserQuizResultWithProgressDto>> SubmitQuizAsync(
            UserQuizSubmissionDto dto
        )
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var currentUserId =
                    _currentUserService.UserId
                    ?? throw new UnauthorizedException("User is not authenticated");

                var userQuiz =
                    await _unitOfWork.GetRepository<UserQuiz, Guid>().GetByIdAsync(dto.UserQuizId)
                    ?? throw new NotFoundException("User quiz not found");

                if (userQuiz.UserId != currentUserId)
                {
                    throw new ForbiddenException("You can only submit your own quiz");
                }

                if (userQuiz.CompletedAt.HasValue)
                {
                    throw new BadRequestException("This quiz has already been completed.");
                }

                var includePath = new[]
                {
                    "QuizQuestions",
                    "Section.Course.Sections.Lessons",
                    "Section.Course.Sections.Quiz.UserQuizzes",
                    "Section.Course.UserCourses",
                };

                var quiz =
                    await _unitOfWork
                        .GetRepository<Quiz, Guid>()
                        .GetOneAsync(q => q.Id == userQuiz.QuizId, includePath)
                    ?? throw new NotFoundException("Quiz not found");

                var userCourse =
                    quiz.Section!.Course.UserCourses.FirstOrDefault(uc =>
                        uc.UserId == currentUserId
                    ) ?? throw new BadRequestException("You are not enrolled in this course.");

                var questionIds = quiz.QuizQuestions.Select(q => q.Id).ToList();
                var allQuizAnswers = await _unitOfWork
                    .GetRepository<QuizAnswer, Guid>()
                    .GetQueryAsync();
                var quizAnswers = allQuizAnswers
                    .Where(qa => questionIds.Contains(qa.QuestionId))
                    .ToList();

                var (userQuizAnswers, quizQuestionResults, totalScore, correctAnswers) =
                    ProcessQuizSubmission(dto, quiz, quizAnswers);

                // Update user quiz with results
                userQuiz.CompletedAt = DateTime.UtcNow;
                userQuiz.TimeSpentInSeconds = dto.TimeSpentInSeconds;
                userQuiz.Score = totalScore;
                userQuiz.CorrectAnswers = correctAnswers;
                userQuiz.IsPassed = totalScore >= quiz.PassingScore;
                userQuiz.UserQuizAnswers = userQuizAnswers;

                await _unitOfWork.GetRepository<UserQuiz, Guid>().UpdateAsync(userQuiz);

                var course = quiz.Section!.Course;

                int learningPogress = CourseHelper.GetUserCourseProgressAsync(
                    course,
                    _currentUserService
                );

                if (learningPogress == 100)
                {
                    userCourse!.Status = UserCourseStatus.Completed;
                    userCourse.CompletedAt = DateTime.Now;
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                var result = new UserQuizResultWithProgressDto
                {
                    UserQuizId = userQuiz.Id,
                    UserId = userQuiz.UserId,
                    QuizId = userQuiz.QuizId,
                    Score = totalScore,
                    CorrectAnswers = correctAnswers,
                    TotalQuestions = quiz.TotalQuestion,
                    IsPassed = userQuiz.IsPassed,
                    StartedAt = userQuiz.StartedAt,
                    CompletedAt = userQuiz.CompletedAt.Value,
                    TimeSpentInSeconds = dto.TimeSpentInSeconds,
                    QuizQuestionResults = quizQuestionResults,
                    LearningProgress = learningPogress,
                };

                return ApiResponse<UserQuizResultWithProgressDto>.SuccessResponse(
                    result,
                    "Quiz submitted successfully"
                );
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                }
                throw;
            }
        }

        private (
            List<UserQuizAnswer> userQuizAnswers,
            List<QuizQuestionResultDto> quizQuestionResults,
            int totalScore,
            int correctAnswers
        ) ProcessQuizSubmission(UserQuizSubmissionDto dto, Quiz quiz, List<QuizAnswer> quizAnswers)
        {
            var userQuizAnswers = new List<UserQuizAnswer>();
            var quizQuestionResults = new List<QuizQuestionResultDto>();
            int totalScore = 0;
            int correctAnswers = 0;

            foreach (var question in quiz.QuizQuestions)
            {
                var submission = dto.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
                var questionAnswers = quizAnswers
                    .Where(qa => qa.QuestionId == question.Id)
                    .ToList();

                var quizAnswerResults = new List<QuizAnswerResultDto>();
                bool isQuestionCorrect = false;
                int earnedPoints = 0;

                if (submission != null)
                {
                    var selectedAnswer = questionAnswers.FirstOrDefault(qa =>
                        qa.Id == submission.SelectedAnswerId
                    );

                    if (selectedAnswer != null)
                    {
                        isQuestionCorrect = selectedAnswer.IsCorrect;

                        // Create UserQuizAnswer
                        var userQuizAnswer = new UserQuizAnswer
                        {
                            UserQuizId = dto.UserQuizId,
                            QuizAnswerId = submission.SelectedAnswerId ?? Guid.Empty,
                            IsCorrect = isQuestionCorrect,
                            AnsweredAt = DateTime.UtcNow,
                        };
                        userQuizAnswers.Add(userQuizAnswer);

                        if (isQuestionCorrect)
                        {
                            correctAnswers++;
                            earnedPoints = question.Points;
                            totalScore += question.Points;
                        }
                    }
                }

                // Create QuizAnswerResultDto for each answer option
                foreach (var answer in questionAnswers)
                {
                    var answerResult = new QuizAnswerResultDto
                    {
                        AnswerId = answer.Id,
                        QuestionId = answer.QuestionId,
                        AnswerText = answer.AnswerText,
                        IsCorrect = answer.IsCorrect,
                        IsSelected = submission?.SelectedAnswerId == answer.Id,
                    };
                    quizAnswerResults.Add(answerResult);
                }

                // Create QuizQuestionResultDto
                var questionResult = new QuizQuestionResultDto
                {
                    QuestionId = question.Id,
                    QuizId = question.QuizId,
                    Question = question.Question,
                    Points = question.Points,
                    IsCorrect = isQuestionCorrect,
                    EarnedPoints = earnedPoints,
                    QuizAnswers = quizAnswerResults,
                };
                quizQuestionResults.Add(questionResult);
            }

            return (userQuizAnswers, quizQuestionResults, totalScore, correctAnswers);
        }
    }
}
