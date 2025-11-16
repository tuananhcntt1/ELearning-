using AutoMapper;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ELearningAPI.Application.Services
{
    public class LessonMaterialService : ILessonMaterialService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly string MATERIALS_SUBDIRECTORY;

        public LessonMaterialService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICloudinaryService cloudinaryService,
            IConfiguration configuration
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cloudinaryService = cloudinaryService;
            MATERIALS_SUBDIRECTORY = configuration["FileUpload:LessonMaterialDirectory"]
                ?? throw new ArgumentException("LessonMaterialDirectory was not configured in appsettings.json");
        }

        public async Task<ApiResponse<LessonMaterialDto>> GetByIdAsync(Guid id)
        {
            var material =
                await _unitOfWork.GetRepository<LessonMaterial, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Lesson material not found.");
            var materialDto = _mapper.Map<LessonMaterialDto>(material);
            return ApiResponse<LessonMaterialDto>.SuccessResponse(materialDto, "Lesson material retrieved successfully.");
        }

        public async Task<ApiResponse<LessonMaterialDto>> CreateAsync(CreateLessonMaterialDto dto)
        {
            var uploadDirectory = $"{MATERIALS_SUBDIRECTORY}/{dto.LessonId}";
            var cloudinaryResult = await _cloudinaryService.SaveFileAsync(dto.File, uploadDirectory, dto.File.FileName);

            if (cloudinaryResult.SecureUrl == null)
            {
                throw new CloudinaryException("File upload failed. The file may not have been uploaded. Check file type, size, and account limits.");
            }

            var material = _mapper.Map<LessonMaterial>(dto);
            material.Title = dto.File.FileName;

            material.FileUrl = cloudinaryResult.SecureUrl.ToString();
            material.FileType = Path.GetExtension(dto.File.FileName).ToLowerInvariant();
            material.Description = cloudinaryResult.PublicId;

            await _unitOfWork.GetRepository<LessonMaterial, Guid>().AddAsync(material);
            await _unitOfWork.SaveChangesAsync();

            var materialDto = _mapper.Map<LessonMaterialDto>(material);
            return ApiResponse<LessonMaterialDto>.SuccessResponse(materialDto, "Lesson material created successfully.");
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var material =
                await _unitOfWork.GetRepository<LessonMaterial, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Lesson material not found.");

            await _cloudinaryService.DeleteFileAsync(material.Description!, "Raw");
            await _unitOfWork.GetRepository<LessonMaterial, Guid>().DeleteAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse.SuccessResponse
                ("Lesson material deleted successfully.",
                System.Net.HttpStatusCode.OK
            );
        }

        public async Task<ApiResponse<IEnumerable<LessonMaterialDto>>> GetAllAsync()
        {
            var materialQuery = await _unitOfWork.GetRepository<LessonMaterial, Guid>().GetQueryAsync();
            var materialDtos = _mapper.Map<IEnumerable<LessonMaterialDto>>(materialQuery.AsEnumerable());
            return ApiResponse<IEnumerable<LessonMaterialDto>>.SuccessResponse(materialDtos);
        }

        public async Task<ApiResponse<IEnumerable<LessonMaterialDto>>> GetByLessonIdAsync(Guid lessonId)
        {
            if (await _unitOfWork.GetRepository<Lesson, Guid>().GetByIdAsync(lessonId) == null)
                throw new NotFoundException("Lesson not found.");

            var materialQuery = await _unitOfWork.GetRepository<LessonMaterial, Guid>().GetQueryAsync();
            var materials = materialQuery
                .Where(m => m.LessonId == lessonId)
                .AsEnumerable();
            var materialDtos = _mapper.Map<IEnumerable<LessonMaterialDto>>(materials);
            return ApiResponse<IEnumerable<LessonMaterialDto>>.SuccessResponse(materialDtos, "Materials retrieved successfully.");
        }
    }
}