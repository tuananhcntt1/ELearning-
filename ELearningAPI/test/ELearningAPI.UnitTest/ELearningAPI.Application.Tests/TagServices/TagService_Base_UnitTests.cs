using AutoMapper;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        protected readonly Mock<IMapper> _mapperMock = new();
        protected readonly Mock<ICacheService> _mockCacheService = new();
        protected readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        protected readonly Mock<IRepository<Tag, Guid>> _tagRepositoryMock = new();
        protected readonly Mock<ILogger<TagService>> _loggerMock = new();
        protected readonly TagService _tagService;
        public TagService_Base_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<Tag, Guid>())
                .Returns(_tagRepositoryMock.Object);
            _tagService = new TagService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _mockCacheService.Object,
                _currentUserServiceMock.Object,
                _loggerMock.Object
             );
        }
    }
}
