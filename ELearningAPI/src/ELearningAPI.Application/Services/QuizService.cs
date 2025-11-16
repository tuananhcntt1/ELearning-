using AutoMapper;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.Services
{
    public class QuizService : IQuizService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuizService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<QuizDto>> GetByIdAsync(Guid id)
        {
            var quiz =
                await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz not found");
            var quizDto = _mapper.Map<QuizDto>(quiz);
            return ApiResponse<QuizDto>.SuccessResponse(quizDto);
        }

        public async Task<ApiResponse<QuizDto>> GetByIdWithDetailsAsync(Guid id)
        {
            var quizWithQuestions = await _unitOfWork
                .GetRepository<Quiz, Guid>()
                .GetQueryAsync(
                    q => q.QuizQuestions,
                    q => q.QuizQuestions.Select(qq => qq.QuizAnswers)
                );

            var quiz =
                quizWithQuestions.FirstOrDefault(q => q.Id == id)
                ?? throw new NotFoundException("Quiz not found");

            var quizDto = _mapper.Map<QuizDto>(quiz);

            quizDto.TotalPoints = quiz.QuizQuestions.Sum(q => q.Points);

            return ApiResponse<QuizDto>.SuccessResponse(quizDto);
        }

        public async Task<ApiResponse<IEnumerable<QuizDto>>> GetAllAsync(Guid? courseId = null)
        {
            var quizQuery = await _unitOfWork.GetRepository<Quiz, Guid>().GetQueryAsync();

            if (courseId.HasValue)
            {
                quizQuery = quizQuery.Where(q =>
                    q.Section != null && q.Section.CourseId.Equals(courseId.Value)
                );
            }

            var quizDtos = _mapper.Map<IEnumerable<QuizDto>>(quizQuery.AsEnumerable());

            return ApiResponse<IEnumerable<QuizDto>>.SuccessResponse(quizDtos);
        }

        public async Task<ApiResponse<IEnumerable<QuizDto>>> GetAllWithDetailsAsync(
            Guid? courseId = null
        )
        {
            var quizQuery = await _unitOfWork
                .GetRepository<Quiz, Guid>()
                .GetQueryAsync(
                    q => q.QuizQuestions,
                    q => q.QuizQuestions.Select(qq => qq.QuizAnswers)
                );

            if (courseId.HasValue)
            {
                quizQuery = quizQuery.Where(q =>
                    q.Section != null && q.Section.CourseId.Equals(courseId.Value)
                );
            }

            var quizDtos = _mapper
                .Map<List<QuizDto>>(quizQuery.AsEnumerable())
                .Select(q =>
                {
                    q.TotalPoints = q.QuizQuestions.Sum(qq => qq.Points);
                    return q;
                })
                .ToList();

            return ApiResponse<IEnumerable<QuizDto>>.SuccessResponse(quizDtos);
        }

        public async Task<ApiResponse<QuizDto>> CreateAsync(CreateQuizDto dto)
        {
            var quiz = _mapper.Map<Quiz>(dto);

            await _unitOfWork.GetRepository<Quiz, Guid>().AddAsync(quiz);
            await _unitOfWork.SaveChangesAsync();

            var quizDto = _mapper.Map<QuizDto>(quiz);
            return ApiResponse<QuizDto>.SuccessResponse(quizDto, "Quiz created successfully");
        }

        public async Task<ApiResponse<QuizDto>> CreateWithDetailsAsync(CreateQuizWithDetailsDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Validate that the section exists
                var sectionExists = await _unitOfWork
                    .GetRepository<Section, Guid>()
                    .GetByIdAsync(dto.SectionId);
                if (sectionExists == null)
                {
                    throw new NotFoundException("Section not found.");
                }

                if (sectionExists.Quiz != null)
                {
                    throw new BadRequestException("Section already has a quiz.");
                }

                foreach (var questionDto in dto.QuizQuestions)
                {
                    var correctAnswersCount = questionDto.QuizAnswers.Count(a => a.IsCorrect);
                    if (correctAnswersCount != 1)
                    {
                        throw new BadRequestException(
                            $"Question must have exactly one correct answer. Question has {correctAnswersCount} correct answers."
                        );
                    }
                }

                // Create the quiz
                var quiz = _mapper.Map<Quiz>(dto);
                await _unitOfWork.GetRepository<Quiz, Guid>().AddAsync(quiz);
                await _unitOfWork.SaveChangesAsync();

                // Create quiz questions and answers
                var quizQuestionRepository = _unitOfWork.GetRepository<QuizQuestion, Guid>();
                var quizAnswerRepository = _unitOfWork.GetRepository<QuizAnswer, Guid>();

                foreach (var questionDto in dto.QuizQuestions)
                {
                    // Create quiz question
                    var quizQuestion = _mapper.Map<QuizQuestion>(questionDto);
                    quizQuestion.QuizId = quiz.Id;

                    await quizQuestionRepository.AddAsync(quizQuestion);
                    await _unitOfWork.SaveChangesAsync();

                    // Create quiz answers for this question
                    foreach (var answerDto in questionDto.QuizAnswers)
                    {
                        var quizAnswer = _mapper.Map<QuizAnswer>(answerDto);
                        quizAnswer.QuestionId = quizQuestion.Id;

                        await quizAnswerRepository.AddAsync(quizAnswer);
                    }
                }

                // Update TotalQuestion based on the actual number of questions created
                quiz.TotalQuestion = dto.QuizQuestions.Count;
                await _unitOfWork.GetRepository<Quiz, Guid>().UpdateAsync(quiz);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Get the created quiz with all details
                var createdQuiz =
                    await _unitOfWork
                        .GetRepository<Quiz, Guid>()
                        .GetByIdAsync(quiz.Id, q => q.QuizQuestions)
                    ?? throw new NotFoundException("Created quiz not found");

                var quizDto = _mapper.Map<QuizDto>(createdQuiz);

                if (quizDto.QuizQuestions.Any())
                {
                    var questionIds = quizDto.QuizQuestions.Select(q => q.Id).ToList();
                    var answersQuery = await _unitOfWork
                        .GetRepository<QuizAnswer, Guid>()
                        .GetQueryAsync();

                    var answers = answersQuery
                        .Where(qa => questionIds.Contains(qa.QuestionId))
                        .AsEnumerable();

                    var answerDtos = _mapper.Map<List<QuizAnswerDto>>(answers);

                    var answersByQuestion = answerDtos
                        .GroupBy(a => a.QuestionId)
                        .ToDictionary(g => g.Key, g => g.ToList());

                    foreach (var question in quizDto.QuizQuestions)
                    {
                        if (answersByQuestion.TryGetValue(question.Id, out var questionAnswers))
                        {
                            question.QuizAnswers = questionAnswers;
                        }
                    }
                }

                return ApiResponse<QuizDto>.SuccessResponse(
                    quizDto,
                    "Quiz created successfully with details"
                );
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                {
                    // If there's an error, roll back the transaction
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }
                throw;
            }
        }

        public async Task<ApiResponse<QuizDto>> UpdateAsync(Guid id, UpdateQuizDto dto)
        {
            if (id != dto.Id)
            {
                throw new BadRequestException("Id mismatch");
            }

            var existingQuiz =
                await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz not found");

            _mapper.Map(dto, existingQuiz);
            await _unitOfWork.GetRepository<Quiz, Guid>().UpdateAsync(existingQuiz);
            await _unitOfWork.SaveChangesAsync();

            var updatedQuizDto = _mapper.Map<QuizDto>(existingQuiz);
            return ApiResponse<QuizDto>.SuccessResponse(
                updatedQuizDto,
                "Quiz updated successfully"
            );
        }

        public async Task<ApiResponse<QuizDto>> UpdateWithDetailsAsync(
            Guid id,
            UpdateQuizWithDetailsDto dto
        )
        {
            if (id != dto.Id)
            {
                throw new BadRequestException("Id mismatch");
            }

            try
            {
                // Start transaction
                await _unitOfWork.BeginTransactionAsync();

                // Get existing quiz with questions and answers
                var existingQuizQuery = await _unitOfWork
                    .GetRepository<Quiz, Guid>()
                    .GetQueryAsync(
                        q => q.QuizQuestions,
                        q => q.QuizQuestions.Select(qq => qq.QuizAnswers)
                    );

                var existingQuiz =
                    existingQuizQuery.FirstOrDefault(q => q.Id == id)
                    ?? throw new NotFoundException("Quiz not found");

                // Update quiz basic properties
                if (dto.Title != null)
                    existingQuiz.Title = dto.Title;
                if (dto.Description != null)
                    existingQuiz.Description = dto.Description;
                if (dto.TimeLimit.HasValue)
                    existingQuiz.TimeLimit = dto.TimeLimit.Value;
                if (dto.PassingScore.HasValue)
                    existingQuiz.PassingScore = dto.PassingScore.Value;

                await _unitOfWork.GetRepository<Quiz, Guid>().UpdateAsync(existingQuiz);

                var quizQuestionRepository = _unitOfWork.GetRepository<QuizQuestion, Guid>();
                var quizAnswerRepository = _unitOfWork.GetRepository<QuizAnswer, Guid>();

                // Get existing question IDs from the database
                var existingQuestionIds = existingQuiz.QuizQuestions.Select(q => q.Id).ToList(); // Get question IDs from the DTO that have values
                var dtoQuestionIds = dto
                    .QuizQuestions.Where(q =>
                        !string.IsNullOrEmpty(q.Id) && Guid.TryParse(q.Id, out _)
                    )
                    .Select(q => Guid.Parse(q.Id!))
                    .ToList();

                // Find questions to delete (exist in DB but not in DTO)
                var questionsToDelete = existingQuiz
                    .QuizQuestions.Where(q => !dtoQuestionIds.Contains(q.Id))
                    .ToList();

                // Delete questions that are not in the DTO
                foreach (var questionToDelete in questionsToDelete)
                {
                    await quizQuestionRepository.DeleteAsync(questionToDelete);
                }

                foreach (var questionDto in dto.QuizQuestions)
                {
                    if (
                        !string.IsNullOrEmpty(questionDto.Id)
                        && Guid.TryParse(questionDto.Id, out var questionId)
                    )
                    {
                        // Update existing question
                        var questionToUpdate = existingQuiz.QuizQuestions.FirstOrDefault(q =>
                            q.Id == questionId
                        );

                        if (questionToUpdate != null)
                        {
                            if (questionDto.Question != null)
                                questionToUpdate.Question = questionDto.Question;
                            if (questionDto.Points.HasValue)
                                questionToUpdate.Points = questionDto.Points.Value;

                            await quizQuestionRepository.UpdateAsync(questionToUpdate);

                            // Get existing answer IDs for this question
                            var existingAnswerIds = questionToUpdate
                                .QuizAnswers.Select(a => a.Id)
                                .ToList(); // Get answer IDs from the DTO that have values
                            var dtoAnswerIds = questionDto
                                .QuizAnswers.Where(a => a.Id.HasValue)
                                .Select(a => a.Id!.Value)
                                .ToList();

                            // Find answers to delete (exist in DB but not in DTO)
                            var answersToDelete = questionToUpdate
                                .QuizAnswers.Where(a => !dtoAnswerIds.Contains(a.Id))
                                .ToList();

                            // Delete answers that are not in the DTO
                            foreach (var answerToDelete in answersToDelete)
                            {
                                await quizAnswerRepository.DeleteAsync(answerToDelete);
                            }

                            // Process answers for this question
                            foreach (var answerDto in questionDto.QuizAnswers)
                            {
                                if (answerDto.Id.HasValue)
                                {
                                    // Update existing answer
                                    var answerToUpdate =
                                        questionToUpdate.QuizAnswers.FirstOrDefault(a =>
                                            a.Id == answerDto.Id.Value
                                        );
                                    if (answerToUpdate != null)
                                    {
                                        if (answerDto.AnswerText != null)
                                            answerToUpdate.AnswerText = answerDto.AnswerText;
                                        if (answerDto.IsCorrect.HasValue)
                                            answerToUpdate.IsCorrect = answerDto.IsCorrect.Value;

                                        await quizAnswerRepository.UpdateAsync(answerToUpdate);
                                    }
                                }
                                else
                                {
                                    // Add new answer
                                    var newAnswer = new QuizAnswer
                                    {
                                        QuestionId = questionToUpdate.Id,
                                        AnswerText =
                                            answerDto.AnswerText ?? "New answer requires text",
                                        IsCorrect = answerDto.IsCorrect ?? false,
                                    };

                                    await quizAnswerRepository.AddAsync(newAnswer);
                                }
                            }
                        }
                    }
                    else
                    {
                        // Add new question
                        var newQuestion = new QuizQuestion
                        {
                            QuizId = existingQuiz.Id,
                            Question = questionDto.Question ?? "New question requires text",
                            Points = questionDto.Points ?? 1,
                        };

                        await quizQuestionRepository.AddAsync(newQuestion);
                        await _unitOfWork.SaveChangesAsync();

                        // Add answers for the new question
                        foreach (var answerDto in questionDto.QuizAnswers)
                        {
                            var newAnswer = new QuizAnswer
                            {
                                QuestionId = newQuestion.Id,
                                AnswerText = answerDto.AnswerText ?? "New answer requires text",
                                IsCorrect = answerDto.IsCorrect ?? false,
                            };

                            await quizAnswerRepository.AddAsync(newAnswer);
                        }
                    }
                }

                await _unitOfWork.SaveChangesAsync();

                // Update TotalQuestion based on current questions count
                await UpdateQuizTotalQuestionAsync(existingQuiz.Id);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Return the updated quiz with all details
                return await GetByIdWithDetailsAsync(id);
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

        /// <summary>
        /// Updates the TotalQuestion field of a quiz based on the actual count of questions
        /// </summary>
        /// <param name="quizId">The ID of the quiz to update</param>
        private async Task UpdateQuizTotalQuestionAsync(Guid quizId)
        {
            var quiz = await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(quizId);
            if (quiz != null)
            {
                var questionsQuery = await _unitOfWork
                    .GetRepository<QuizQuestion, Guid>()
                    .GetQueryAsync();
                var actualQuestionCount = questionsQuery.Count(q => q.QuizId == quizId);

                quiz.TotalQuestion = actualQuestionCount;
                await _unitOfWork.GetRepository<Quiz, Guid>().UpdateAsync(quiz);
            }
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var quiz = await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(id);
            if (quiz == null)
            {
                throw new NotFoundException("Quiz not found");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var quizQuestionRepository = _unitOfWork.GetRepository<QuizQuestion, Guid>();
                var quizAnswerRepository = _unitOfWork.GetRepository<QuizAnswer, Guid>();
                var userQuizRepository = _unitOfWork.GetRepository<UserQuiz, Guid>();
                var userQuizAnswerRepository = _unitOfWork.GetRepository<UserQuizAnswer, Guid>();

                // First check and delete all related user quiz attempts
                var userQuizzes = (await userQuizRepository.GetQueryAsync())
                    .Where(uq => uq.QuizId == id)
                    .ToList();

                foreach (var userQuiz in userQuizzes)
                {
                    // Delete user quiz answers first
                    var userQuizAnswers = (await userQuizAnswerRepository.GetQueryAsync())
                        .Where(uqa => uqa.UserQuizId == userQuiz.Id)
                        .ToList();

                    foreach (var userQuizAnswer in userQuizAnswers)
                    {
                        await userQuizAnswerRepository.DeleteAsync(userQuizAnswer);
                    }

                    // Then delete user quiz
                    await userQuizRepository.DeleteAsync(userQuiz);
                }

                // Get all questions for this quiz
                var questions = await quizQuestionRepository.GetQueryAsync();
                var quizQuestions = questions.Where(q => q.QuizId == id).ToList();

                foreach (var question in quizQuestions)
                {
                    // For each question, get and delete its answers first
                    var answers = await quizAnswerRepository.GetQueryAsync();
                    var questionAnswers = answers.Where(a => a.QuestionId == question.Id).ToList();

                    foreach (var answer in questionAnswers)
                    {
                        // Also check if there are any user quiz answers referring to this answer
                        var userAnswers = (await userQuizAnswerRepository.GetQueryAsync())
                            .Where(ua => ua.QuizAnswerId == answer.Id)
                            .ToList();

                        foreach (var userAnswer in userAnswers)
                        {
                            await userQuizAnswerRepository.DeleteAsync(userAnswer);
                        }

                        await quizAnswerRepository.DeleteAsync(answer);
                    }

                    // Then delete the question
                    await quizQuestionRepository.DeleteAsync(question);
                }

                // Finally delete the quiz
                await _unitOfWork.GetRepository<Quiz, Guid>().DeleteAsync(quiz);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return ApiResponse.SuccessResponse(
                    "Quiz and all related records deleted successfully."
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
    }
}
