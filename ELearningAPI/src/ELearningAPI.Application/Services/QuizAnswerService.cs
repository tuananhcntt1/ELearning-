using AutoMapper;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.Services
{
    public class QuizAnswerService : IQuizAnswerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuizAnswerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<QuizAnswerDto>> GetByIdAsync(Guid id)
        {
            var quizAnswer =
                await _unitOfWork.GetRepository<QuizAnswer, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz answer not found.");

            var quizAnswerDto = _mapper.Map<QuizAnswerDto>(quizAnswer);

            return ApiResponse<QuizAnswerDto>.SuccessResponse(quizAnswerDto);
        }

        public async Task<ApiResponse<IEnumerable<QuizAnswerDto>>> GetAllAsync(
            Guid? questionId = null
        )
        {
            var quizAnswerQuery = await _unitOfWork
                .GetRepository<QuizAnswer, Guid>()
                .GetQueryAsync();

            if (questionId.HasValue)
            {
                if (
                    await _unitOfWork
                        .GetRepository<QuizQuestion, Guid>()
                        .GetByIdAsync(questionId.Value) == null
                )
                {
                    throw new NotFoundException("Quiz question not found.");
                }
                quizAnswerQuery = quizAnswerQuery.Where(qa =>
                    qa.QuestionId.Equals(questionId.Value)
                );
            }

            var quizAnswerDtos = _mapper.Map<IEnumerable<QuizAnswerDto>>(
                quizAnswerQuery.AsEnumerable()
            );

            return ApiResponse<IEnumerable<QuizAnswerDto>>.SuccessResponse(quizAnswerDtos);
        }

        public async Task<ApiResponse<QuizAnswerDto>> CreateAsync(CreateQuizAnswerDto dto)
        {
            if (dto.IsCorrect)
            {
                var answerQuery = await _unitOfWork
                    .GetRepository<QuizAnswer, Guid>()
                    .GetQueryAsync();
                var hasCorrectAnswer = answerQuery.Any(a =>
                    a.QuestionId == dto.QuestionId && a.IsCorrect
                );

                if (hasCorrectAnswer)
                {
                    throw new BadRequestException("This question already has a correct answer.");
                }
            }

            var answerRepository = _unitOfWork.GetRepository<QuizAnswer, Guid>();
            var quizAnswer = _mapper.Map<QuizAnswer>(dto);

            await answerRepository.AddAsync(quizAnswer);
            await _unitOfWork.SaveChangesAsync();

            var quizAnswerDto = _mapper.Map<QuizAnswerDto>(quizAnswer);
            return ApiResponse<QuizAnswerDto>.SuccessResponse(
                quizAnswerDto,
                "Quiz answer created successfully"
            );
        }

        public async Task<ApiResponse<QuizAnswerDto>> UpdateAsync(Guid id, UpdateQuizAnswerDto dto)
        {
            if (id != dto.Id)
            {
                throw new BadRequestException("Id mismatch");
            }

            var existingAnswer =
                await _unitOfWork.GetRepository<QuizAnswer, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz answer not found");

            if (dto.IsCorrect.HasValue && dto.IsCorrect.Value && !existingAnswer.IsCorrect)
            {
                var answerQuery = await _unitOfWork
                    .GetRepository<QuizAnswer, Guid>()
                    .GetQueryAsync();
                var hasCorrectAnswer = answerQuery.Any(a =>
                    a.QuestionId == existingAnswer.QuestionId && a.Id != id && a.IsCorrect
                );

                if (hasCorrectAnswer)
                {
                    throw new BadRequestException("This question already has a correct answer.");
                }
            }

            _mapper.Map(dto, existingAnswer);
            await _unitOfWork.GetRepository<QuizAnswer, Guid>().UpdateAsync(existingAnswer);
            await _unitOfWork.SaveChangesAsync();

            var updatedAnswerDto = _mapper.Map<QuizAnswerDto>(existingAnswer);
            return ApiResponse<QuizAnswerDto>.SuccessResponse(
                updatedAnswerDto,
                "Quiz answer updated successfully"
            );
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var quizAnswer =
                await _unitOfWork.GetRepository<QuizAnswer, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Quiz answer not found");

            var userQuizAnswerSubmissionsQuery = await _unitOfWork
                .GetRepository<UserQuizAnswer, Guid>()
                .GetQueryAsync();

            if (userQuizAnswerSubmissionsQuery.Any(ua => ua.QuizAnswerId == quizAnswer.Id))
            {
                throw new BadRequestException("Cannot delete a quiz answer that has submissions.");
            }

            await _unitOfWork.GetRepository<QuizAnswer, Guid>().DeleteAsync(quizAnswer);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Quiz answer deleted successfully");
        }
    }
}
