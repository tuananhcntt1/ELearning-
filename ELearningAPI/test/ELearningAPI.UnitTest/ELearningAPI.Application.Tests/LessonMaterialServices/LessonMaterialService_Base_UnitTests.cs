using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Interfaces;
using Moq;
using Microsoft.Extensions.Configuration;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonMaterialServices
{
    public class LessonMaterialService_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        protected readonly Mock<IMapper> _mapperMock = new();
        protected readonly Mock<ICloudinaryService> _cloudinaryServiceMock = new();
        protected readonly Mock<IConfiguration> _configurationMock = new();
        protected readonly Mock<IRepository<LessonMaterial, Guid>> _materialRepoMock = new();
        protected readonly LessonMaterialService _service;

        public LessonMaterialService_Base_UnitTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _cloudinaryServiceMock = new Mock<ICloudinaryService>();
            _configurationMock = new Mock<IConfiguration>();

            // Setup configuration mock to return a valid path
            _configurationMock.Setup(c => c["FileUpload:LessonMaterialDirectory"])
                              .Returns("uploads/lesson-materials");

            _unitOfWorkMock
              .Setup(u => u.GetRepository<LessonMaterial, Guid>())
              .Returns(_materialRepoMock.Object);

            _service = new LessonMaterialService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _cloudinaryServiceMock.Object,
                _configurationMock.Object
            );
        }
    }
}
