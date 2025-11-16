using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Moq;
using Xunit;
using ELearningAPI.Domain.Common;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.Infrastructure.Repositories;
using ELearningAPI.Application.Services.Interfaces;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AdminRepository
{
    public class AdminRepositoryTests
    {
        private TestApplicationDbContext CreateInMemoryContext(string dbName = "TestDb")
        {
            var mockCurrentUserService = new Mock<ICurrentUserService>();
            mockCurrentUserService.Setup(x => x.UserId)
                .Returns(Guid.Parse("11111111-1111-1111-1111-111111111111"));

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var context = new TestApplicationDbContext(options, mockCurrentUserService.Object);
            context.Database.EnsureCreated();

            return context;
        }

        [Fact]
        public async Task GetQueryAsync_ReturnsAllEntities()
        {
            using var context = CreateInMemoryContext();
            context.Set<TestEntity>().AddRange(
                new TestEntity { Id = 1, Name = "Alice" },
                new TestEntity { Id = 2, Name = "Bob" }
            );
            await context.SaveChangesAsync();

            var repo = new AdminRepository<TestEntity, int>(context);
            var result = await repo.GetQueryAsync();

            var list = result.ToList();
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsEntity_WhenExists()
        {
            using var context = CreateInMemoryContext();
            var entity = new TestEntity { Id = 5, Name = "Found" };
            context.Set<TestEntity>().Add(entity);
            await context.SaveChangesAsync();

            var repo = new AdminRepository<TestEntity, int>(context);
            var result = await repo.GetByIdAsync(5);

            Assert.NotNull(result);
            Assert.Equal("Found", result!.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
        {
            using var context = CreateInMemoryContext();
            var repo = new AdminRepository<TestEntity, int>(context);

            var result = await repo.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetQueryAsync_WithInclude_ReturnsEntitiesWithRelatedData()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var context = CreateInMemoryContext(dbName);

            var category = new Category { Id = 1, Name = "Science" };
            var entity = new TestEntity { Id = 1, Name = "Physics", CategoryId = 1, Category = category };

            context.Categories.Add(category);
            context.TestEntities.Add(entity);
            await context.SaveChangesAsync();

            var repo = new AdminRepository<TestEntity, int>(context);

            // Act
            var result = await repo.GetQueryAsync(x => x.Category);
            var list = result.ToList();

            // Assert
            Assert.Single(list);
            Assert.NotNull(list[0].Category);
            Assert.Equal("Science", list[0].Category.Name);
        }

        [Fact]
        public async Task GetByIdAsync_Throws_WhenEntityTypeNotFound_WithMockedDbSet()
        {
            // Arrange
            var testData = new List<TestEntity>
            {
                new TestEntity { Id = 1, Name = "Test" }
            }.AsQueryable();

            var mockDbSet = new Mock<DbSet<TestEntity>>();
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.Provider).Returns(testData.Provider);
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.Expression).Returns(testData.Expression);
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.ElementType).Returns(testData.ElementType);
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.GetEnumerator()).Returns(testData.GetEnumerator());

            var mockModel = new Mock<IModel>();
            // Return null entity type to trigger exception
            mockModel.Setup(m => m.FindEntityType(typeof(TestEntity))).Returns((IEntityType?)null);

            var mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>(), Mock.Of<ICurrentUserService>());
            mockContext.Setup(c => c.Set<TestEntity>()).Returns(mockDbSet.Object);
            mockContext.Setup(c => c.Model).Returns(mockModel.Object);

            var repo = new AdminRepository<TestEntity, int>(mockContext.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => repo.GetByIdAsync(1));
            Assert.Equal($"Entity type {typeof(TestEntity).Name} not found in the model.", ex.Message);
        }

        [Fact]
        public async Task GetByIdAsync_Throws_WhenPrimaryKeyIsNullOrEmpty_WithMockedDbSet()
        {
            // Arrange
            var testData = new List<TestEntity>
            {
                new TestEntity { Id = 1, Name = "Test" }
            }.AsQueryable();

            var mockDbSet = new Mock<DbSet<TestEntity>>();
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.Provider).Returns(testData.Provider);
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.Expression).Returns(testData.Expression);
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.ElementType).Returns(testData.ElementType);
            mockDbSet.As<IQueryable<TestEntity>>().Setup(m => m.GetEnumerator()).Returns(testData.GetEnumerator());

            var mockKey = new Mock<IKey>();
            // Return empty Properties collection to trigger exception
            mockKey.Setup(k => k.Properties).Returns(Array.Empty<IProperty>());

            var mockEntityType = new Mock<IEntityType>();
            mockEntityType.Setup(e => e.FindPrimaryKey()).Returns(mockKey.Object);

            var mockModel = new Mock<IModel>();
            mockModel.Setup(m => m.FindEntityType(typeof(TestEntity))).Returns(mockEntityType.Object);

            var mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>(), Mock.Of<ICurrentUserService>());
            mockContext.Setup(c => c.Set<TestEntity>()).Returns(mockDbSet.Object);
            mockContext.Setup(c => c.Model).Returns(mockModel.Object);

            var repo = new AdminRepository<TestEntity, int>(mockContext.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => repo.GetByIdAsync(1));
            Assert.Equal($"Primary key not found for entity type {typeof(TestEntity).Name}.", ex.Message);
        }
    }

    public class TestEntity : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;
    }

    public class TestApplicationDbContext : ApplicationDbContext
    {
        public TestApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService user)
       : base(options, user) { }

        public DbSet<TestEntity> TestEntities => Set<TestEntity>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TestEntity>();
            modelBuilder.Entity<Category>();
        }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
