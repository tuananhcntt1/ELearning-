using AutoMapper;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.Services
{
    public class QuizQuestionService : IQuizQuestionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuizQuestionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<QuizQuestionDto>> GetByIdAsync(Guid id)
        {
            var quizQuestion =
                await _unitOfWork.GetRepository<QuizQuestion, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz question not found.");

            var quizQuestionDto = _mapper.Map<QuizQuestionDto>(quizQuestion);
            return ApiResponse<QuizQuestionDto>.SuccessResponse(quizQuestionDto);
        }

        public async Task<ApiResponse<QuizQuestionDto>> GetByIdWithDetailsAsync(Guid id)
        {
            var quizQuestion =
                await _unitOfWork
                    .GetRepository<QuizQuestion, Guid>()
                    .GetByIdAsync(id, qq => qq.QuizAnswers)
                ?? throw new NotFoundException("Quiz question not found.");

            var quizQuestionDto = _mapper.Map<QuizQuestionDto>(quizQuestion);
            return ApiResponse<QuizQuestionDto>.SuccessResponse(quizQuestionDto);
        }

        public async Task<ApiResponse<IEnumerable<QuizQuestionDto>>> GetAllAsync(
            Guid? quizId = null
        )
        {
            var quizQuestionQuery = await _unitOfWork
                .GetRepository<QuizQuestion, Guid>()
                .GetQueryAsync();

            if (quizId.HasValue)
            {
                quizQuestionQuery = quizQuestionQuery.Where(qq => qq.QuizId.Equals(quizId.Value));
            }

            var quizQuestionDtos = _mapper.Map<IEnumerable<QuizQuestionDto>>(
                quizQuestionQuery.AsEnumerable()
            );

            return ApiResponse<IEnumerable<QuizQuestionDto>>.SuccessResponse(quizQuestionDtos);
        }

        public async Task<ApiResponse<IEnumerable<QuizQuestionDto>>> GetAllWithDetailsAsync(
            Guid? quizId = null
        )
        {
            var quizQuestionQuery = await _unitOfWork
                .GetRepository<QuizQuestion, Guid>()
                .GetQueryAsync(qq => qq.QuizAnswers);

            if (quizId.HasValue)
            {
                quizQuestionQuery = quizQuestionQuery.Where(qq => qq.QuizId.Equals(quizId.Value));
                var quiz =
                    await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(quizId.Value)
                    ?? throw new NotFoundException("Quiz not found.");
            }

            var quizQuestionDtos = _mapper.Map<IEnumerable<QuizQuestionDto>>(
                quizQuestionQuery.AsEnumerable()
            );

            return ApiResponse<IEnumerable<QuizQuestionDto>>.SuccessResponse(quizQuestionDtos);
        }

        public async Task<ApiResponse<QuizQuestionDto>> CreateAsync(CreateQuizQuestionDto dto)
        {
            var quizRepository = _unitOfWork.GetRepository<Quiz, Guid>();
            var quiz =
                await quizRepository.GetByIdAsync(dto.QuizId)
                ?? throw new NotFoundException("Quiz not found.");
            var questionRepository = _unitOfWork.GetRepository<QuizQuestion, Guid>();
            var quizQuestion = _mapper.Map<QuizQuestion>(dto);
            await questionRepository.AddAsync(quizQuestion);

            // Update TotalQuestion count in the quiz
            quiz.TotalQuestion++;
            await quizRepository.UpdateAsync(quiz);

            await _unitOfWork.SaveChangesAsync();

            // Get the created question with details
            var createdQuestion = await GetByIdWithDetailsAsync(quizQuestion.Id);
            return ApiResponse<QuizQuestionDto>.SuccessResponse(
                createdQuestion.Data!,
                "Quiz question created successfully"
            );
        }

        public async Task<ApiResponse<QuizQuestionDto>> UpdateAsync(
            Guid id,
            UpdateQuizQuestionDto dto
        )
        {
            if (id != dto.Id)
            {
                throw new BadRequestException("Id mismatch");
            }

            var existingQuestion =
                await _unitOfWork.GetRepository<QuizQuestion, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz question not found");

            _mapper.Map(dto, existingQuestion);
            await _unitOfWork.GetRepository<QuizQuestion, Guid>().UpdateAsync(existingQuestion);
            await _unitOfWork.SaveChangesAsync();

            // Get the updated question with details
            var updatedQuestion = await GetByIdWithDetailsAsync(id);
            return ApiResponse<QuizQuestionDto>.SuccessResponse(
                updatedQuestion.Data!,
                "Quiz question updated successfully"
            );
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var quizQuestion =
                await _unitOfWork.GetRepository<QuizQuestion, Guid>().GetByIdAsync(id, q => q.QuizAnswers)
                ?? throw new NotFoundException("Quiz question not found");

            var quiz =
                await _unitOfWork.GetRepository<Quiz, Guid>().GetByIdAsync(quizQuestion.QuizId)
                ?? throw new NotFoundException("Quiz not found");

            if (quiz.TotalQuestion == 1)
            {
                throw new BadRequestException(
                    "Cannot delete the last question of a quiz. Please delete the quiz instead."
                );
            }

            var userQuizAnswerSubmissionsQuery = await _unitOfWork
                .GetRepository<UserQuizAnswer, Guid>()
                .GetQueryAsync();

            if (userQuizAnswerSubmissionsQuery.Any(ua => quizQuestion.QuizAnswers.Contains(ua.QuizAnswer) ))
            {
                throw new BadRequestException("Cannot delete a quiz question that has submissions.");
            }

            quiz.TotalQuestion--;
            await _unitOfWork.GetRepository<Quiz, Guid>().UpdateAsync(quiz);

            await _unitOfWork.GetRepository<QuizQuestion, Guid>().DeleteAsync(quizQuestion);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Quiz question deleted successfully");
        }
    }
}
