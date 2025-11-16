using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using Castle.Core.Logging;
using Microsoft.Extensions.Logging;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.SectionServices
{
    public class SectionServices_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        protected readonly Mock<IMapper> _mapperMock = new();
        protected readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        protected readonly Mock<IRepository<Section, Guid>> _sectionRepositoryMock = new();
        protected readonly SectionService _sectionService;
        protected readonly Mock<ILinkedListService> _linkedListService = new();
        protected readonly Mock<ILogger<SectionService>> _loggerMock = new();
        protected readonly Mock<ICacheService> _cacheServiceMock = new();
        public SectionServices_Base_UnitTests()
        { 
            _unitOfWorkMock.Setup(u => u.GetRepository<Section, Guid>())
                .Returns(_sectionRepositoryMock.Object);
            _sectionService = new SectionService(_loggerMock.Object, _unitOfWorkMock.Object, _mapperMock.Object, _linkedListService.Object,_cacheServiceMock.Object);
        }
    }
}
