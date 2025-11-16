using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Repositories
{
    public class GenericRepositoryTests
    {
        private ApplicationDbContext CreateInMemoryContext(string dbName = "TestDb")
        {
            // Mock current user
            var mockCurrentUserService = new Mock<ICurrentUserService>();
            mockCurrentUserService.Setup(x => x.UserId).Returns(Guid.Parse("11111111-1111-1111-1111-111111111111"));

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var dbContext = new ApplicationDbContext(options, mockCurrentUserService.Object);
            dbContext.Database.EnsureCreated();

            return dbContext;
        }

        [Fact]
        public async Task AddAsync_WhenEntityIsValid_ShouldAddSuccessfully()
        {
            // Arrange
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var repository = new GenericRepository<Category, Guid>(context);

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = "New Category",
                Slug = "new-category"
            };

            // Act
            await repository.AddAsync(category);
            await context.SaveChangesAsync();

            // Assert
            var result = await context.Categories.FindAsync(category.Id);
            Assert.NotNull(result);
            Assert.Equal("New Category", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityExists_ShouldReturnEntity()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var category = new Category { Id = Guid.NewGuid(), Name = "Existing", Slug = "existing" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var repository = new GenericRepository<Category, Guid>(context);

            var result = await repository.GetByIdAsync(category.Id);

            Assert.NotNull(result);
            Assert.Equal(category.Id, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenEntityNotFound_ShouldReturnNull()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var repository = new GenericRepository<Category, Guid>(context);

            var result = await repository.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_WhenEntityIsTracked_UpdatesEntity()
        {
            using var context = CreateInMemoryContext(Guid.NewGuid().ToString());

            var entity = new Category { Id = Guid.NewGuid(), Name = "Old Name" , Slug = "Olde Name"};
            context.Set<Category>().Add(entity);
            await context.SaveChangesAsync();

            var repo = new GenericRepository<Category, Guid>(context);

            entity.Name = "New Name"; // modify the entity while still tracked

            await repo.UpdateAsync(entity);
            await context.SaveChangesAsync();

            var updated = await context.Set<Category>().FirstOrDefaultAsync(e => e.Id == entity.Id);
            Assert.Equal("New Name", updated!.Name);
        }

        [Fact]
        public async Task UpdateAsync_WhenEntityIsDetached_AttachesAndUpdatesEntity()
        {
            using var context = CreateInMemoryContext(Guid.NewGuid().ToString());

            var entity = new Category { Id = Guid.NewGuid(), Name = "Initial", Slug = "Olde Name" };
            context.Set<Category>().Add(entity);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var repo = new GenericRepository<Category, Guid>(context);

            // Simulate detached state: create a new instance with the same ID
            var detached = new Category { Id = entity.Id, Name = "Updated" };

            await repo.UpdateAsync(detached);
            await context.SaveChangesAsync();

            var updated = await context.Set<Category>().FirstOrDefaultAsync(e => e.Id == entity.Id);
            Assert.Equal("Updated", updated!.Name);
        }
        [Fact]
        public async Task DeleteAsync_SoftDeletable_Tracked_ShouldSetIsDeleted()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var entity = new Category { Id = Guid.NewGuid(), Name = "Soft", Slug = "soft" };
            context.Categories.Add(entity);
            await context.SaveChangesAsync();

            var repo = new GenericRepository<Category, Guid>(context);
            await repo.DeleteAsync(entity);
            await context.SaveChangesAsync();

            var result = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == entity.Id);
            Assert.True(result.IsDeleted);
            Assert.NotNull(result.DeletedAt);
        }

        [Fact]
        public async Task DeleteAsync_SoftDeletable_NotTracked_ShouldAttachAndSetIsDeleted()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var entity = new Category { Id = Guid.NewGuid(), Name = "Soft", Slug = "soft" };
            context.Categories.Add(entity);
            await context.SaveChangesAsync();

            context.Entry(entity).State = EntityState.Detached;

            var repo = new GenericRepository<Category, Guid>(context);
            await repo.DeleteAsync(entity);
            await context.SaveChangesAsync();

            var result = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == entity.Id);
            Assert.True(result.IsDeleted);
            Assert.NotNull(result.DeletedAt);
        }

        [Fact]
        public async Task DeleteAsync_NormalEntity_Tracked_ShouldRemoveEntity()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var entity = new QuizQuestion { Id = Guid.NewGuid(), QuizId = Guid.NewGuid(), Question = "Q2", Points = 3 };
            context.QuizQuestions.Add(entity);
            await context.SaveChangesAsync();

            var repo = new GenericRepository<QuizQuestion, Guid>(context);
            await repo.DeleteAsync(entity);
            await context.SaveChangesAsync();

            var result = await context.Categories.FindAsync(entity.Id);
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_NormalEntity_NotTracked_ShouldAttachAndRemoveEntity()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var entity = new QuizQuestion { Id = Guid.NewGuid(), QuizId = Guid.NewGuid(), Question = "Q2", Points = 3 };
            context.QuizQuestions.Add(entity);
            await context.SaveChangesAsync();

            context.Entry(entity).State = EntityState.Detached;

            var repo = new GenericRepository<QuizQuestion, Guid>(context);
            await repo.DeleteAsync(entity);
            await context.SaveChangesAsync();

            var result = await context.Categories.FindAsync(entity.Id);
            Assert.Null(result);
        }
        [Fact]
        public async Task GetOneAsync_ShouldReturnFirstMatching()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            context.Categories.Add(new Category { Id = Guid.NewGuid(), Name = "Match", Slug = "match" });
            context.Categories.Add(new Category { Id = Guid.NewGuid(), Name = "Other", Slug = "other" });
            await context.SaveChangesAsync();

            var repository = new GenericRepository<Category, Guid>(context);

            var result = await repository.GetOneAsync(c => c.Name == "Match");

            Assert.NotNull(result);
            Assert.Equal("Match", result.Name);
            Assert.Equal("match", result.Slug);
        }

        [Fact]
        public async Task CountAsync_WithPredicate_ShouldReturnCorrectCount()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            context.Categories.AddRange(
                new Category { Id = Guid.NewGuid(), Name = "Math", Slug = "math-1" },
                new Category { Id = Guid.NewGuid(), Name = "Math", Slug = "math-2" },
                new Category { Id = Guid.NewGuid(), Name = "Science", Slug = "science" }
            );
            await context.SaveChangesAsync();

            var repository = new GenericRepository<Category, Guid>(context);
            var count = await repository.CountAsync(c => c.Name == "Math");

            Assert.Equal(2, count);
        }

        [Fact]
        public async Task CountAsync_WithoutPredicate_ShouldReturnAll()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            context.Categories.AddRange(
                new Category { Id = Guid.NewGuid(), Name = "A", Slug = "a" },
                new Category { Id = Guid.NewGuid(), Name = "B", Slug = "b" }
            );
            await context.SaveChangesAsync();

            var repository = new GenericRepository<Category, Guid>(context);
            var count = await repository.CountAsync();

            Assert.Equal(2, count);
        }
        [Fact(Skip = "Inmemory DB Error")]
        public async Task GetByIdAsync_WithoutIncludes_ShouldReturnEntity()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());

            var quiz = new Quiz { Id = Guid.NewGuid(), Title = "Test Quiz" };
            var question = new QuizQuestion
            {
                Id = Guid.NewGuid(),
                Question = "What is 2 + 2?",
                Points = 5,
                QuizId = quiz.Id,
                Quiz = quiz
            };

            context.Add(quiz);
            context.Add(question);
            await context.SaveChangesAsync();

            var repository = new GenericRepository<QuizQuestion, Guid>(context);

            var result = await repository.GetByIdAsync(question.Id);

            Assert.NotNull(result);
            Assert.Equal("What is 2 + 2?", result.Question);
        }

        [Fact]
        public async Task GetByIdAsync_WithoutIncludes_ShouldReturnNull_WhenNotFound()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var repository = new GenericRepository<QuizQuestion, Guid>(context);

            var result = await repository.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact(Skip = "Inmemory DB Error")]
        public async Task GetByIdAsync_WithIncludes_ShouldReturnEntityWithNavigation()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());

            var quiz = new Quiz { Id = Guid.NewGuid(), Title = "Included Quiz" };
            var question = new QuizQuestion
            {
                Id = Guid.NewGuid(),
                Question = "Included?",
                Points = 10,
                QuizId = quiz.Id,
                Quiz = quiz
            };
            context.Quizzes.Add(quiz);
            context.QuizQuestions.Add(question);
            await context.SaveChangesAsync();

            var repository = new GenericRepository<QuizQuestion, Guid>(context);

            var result = await repository.GetByIdAsync(question.Id, q => q.Quiz);

            Assert.NotNull(result);
            Assert.NotNull(result.Quiz);
            Assert.Equal("Included Quiz", result.Quiz.Title);
        }

        [Fact]
        public async Task GetByIdAsync_Throws_WhenEntityTypeNotFound()
        {
            // Arrange a fake DbContext to simulate a missing model mapping
            var mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>(), Mock.Of<ICurrentUserService>());
            mockContext.Setup(m => m.Model.FindEntityType(typeof(UnmappedEntity))).Returns((Microsoft.EntityFrameworkCore.Metadata.IEntityType?)null);

            var repo = new GenericRepository<UnmappedEntity, Guid>(mockContext.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                repo.GetByIdAsync(Guid.NewGuid()));

            Assert.Contains("not found in the model", ex.Message);
        }

        [Fact(Skip = "EF Core will not allow registering entity without key at runtime")]
        public async Task GetByIdAsync_Throws_WhenPrimaryKeyMissing()
        {
            var context = CreateInMemoryContext(Guid.NewGuid().ToString());

            var repo = new GenericRepository<Category, Guid>(context);

            // EF Core will not allow registering entity without key at runtime,
            // so this case is more theoretical unless using dynamic runtime models.
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                repo.GetByIdAsync(Guid.NewGuid()));

            Assert.Contains("Primary key not found", ex.Message);
        }

        public class UnmappedEntity : BaseEntity<Guid>
        {
            public string Title { get; set; } = string.Empty;
        }
        [Fact]
        public async Task GetQueryAsync_WithoutIncludes_ShouldReturnQueryable()
        {
            var context = CreateInMemoryContext("NoIncludesTest");
            var repo = new GenericRepository<Quiz, Guid>(context);

            var query = await repo.GetQueryAsync();

            Assert.NotNull(query);
            Assert.IsAssignableFrom<IQueryable<Quiz>>(query);
        }

        [Fact(Skip = "Inmemory DB Error")]
        public async Task GetQueryAsync_WithSingleInclude_ShouldApplyInclude()
        {
            var context = CreateInMemoryContext("SingleIncludeTest");

            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                Title = "Test Quiz",
                QuizQuestions = new List<QuizQuestion>
            {
                new QuizQuestion { Id = Guid.NewGuid(), Question = "Q1", Points = 5 }
            }
            };

            await context.Quizzes.AddAsync(quiz);
            await context.SaveChangesAsync();

            var repo = new GenericRepository<Quiz, Guid>(context);

            var query = await repo.GetQueryAsync(q => q.QuizQuestions);
            var result = await query.Include(q => q.QuizQuestions).FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.NotNull(result.QuizQuestions);
            Assert.Single(result.QuizQuestions);
        }

        [Fact(Skip = "Inmemory DB Error")]
        public async Task GetQueryAsync_WithNestedInclude_ShouldApplyNestedInclude()
        {
            var context = CreateInMemoryContext("NestedIncludeTest");

            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                Title = "Nested Quiz",
                QuizQuestions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Id = Guid.NewGuid(),
                    Question = "Nested Q",
                    Points = 5
                }
            }
            };

            await context.Quizzes.AddAsync(quiz);
            await context.SaveChangesAsync();

            var repo = new GenericRepository<Quiz, Guid>(context);

            var query = await repo.GetQueryAsync(q => q.QuizQuestions.Select(qq => qq.Question));
            var list = await query.ToListAsync();

            Assert.NotEmpty(list);
            Assert.Single(list.First().QuizQuestions);
        }

        [Fact(Skip = "Inmemory DB Error")]
        public void ProcessInclude_ThrowsException_OnUnsupportedExpression()
        {
            var context = CreateInMemoryContext("UnsupportedIncludeTest");
            var repo = new GenericRepository<Quiz, Guid>(context);

            Expression<Func<Quiz, object>> include = q => q.Title.Length; // Not a member access or Select

            var ex = Assert.Throws<ArgumentException>(() =>
            {
                var query = context.Quizzes.AsQueryable();
                repo.GetType()
                    .GetMethod("ProcessInclude", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .Invoke(repo, new object[] { query, include });
            });

            Assert.Contains("Unsupported expression type", ex.Message);
        }
        [Fact]
        public async Task GetOneAsync_WhenEntityExists_ReturnsEntity()
        {
            using var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var entity = new Category { Id = Guid.NewGuid(), Name = "Test", Slug= "Test" };
            context.Set<Category>().Add(entity);
            await context.SaveChangesAsync();

            var repo = new GenericRepository<Category, Guid>(context);

            var result = await repo.GetOneAsync(x => x.Name == "Test");

            Assert.NotNull(result);
            Assert.Equal("Test", result!.Name);
        }

        [Fact]
        public async Task GetOneAsync_WhenNoMatch_ReturnsNull()
        {
            using var context = CreateInMemoryContext(Guid.NewGuid().ToString());
            var repo = new GenericRepository<Category, Guid>(context);

            var result = await repo.GetOneAsync(x => x.Name == "DoesNotExist");

            Assert.Null(result);
        }
     

    }
}
