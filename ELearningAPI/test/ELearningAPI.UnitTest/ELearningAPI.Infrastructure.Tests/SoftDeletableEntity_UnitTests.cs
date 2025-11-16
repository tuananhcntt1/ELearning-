using ELearningAPI.Domain.Common;
using MimeKit.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.UnitTest.ELearningAPI.Infrastructure.Tests;

public class TestEntity : SoftDeletableEntity<Guid> { }

public class SoftDeletableEntity_UnitTests
{
    [Fact] public void Delete_WhenNotDeleted_SetIsDeletedAndDeletedAt()
    {
        // Arrange
        var entity = new TestEntity
        {
            IsDeleted = false,
            DeletedAt = null
        };
        // Act
        entity.Delete();

        // Assert
        Assert.True(entity.IsDeleted);
        Assert.NotNull(entity.DeletedAt);
        Assert.True((DateTime.UtcNow - entity.DeletedAt.Value).TotalSeconds < 1);
    }

    [Fact] public void Delete_AlreadyDeleted_DoNothing()
    {
        // Arrange
        var deletedTime = DateTime.UtcNow.AddDays(-1);
        var entity = new TestEntity
        {
            IsDeleted = true,
            DeletedAt = deletedTime
        };

        // Act
        entity.Delete();

        // Assert
        Assert.True(entity.IsDeleted);
        Assert.Equal(deletedTime, entity.DeletedAt);
    }

    [Fact] public void Resotor_NotDeleted_DoNothing()
    {
        // Arrange
        var entity = new TestEntity
        {
            IsDeleted = false,
            DeletedAt = null
        };

        // Act
        entity.Restore();

        //  Assert
        Assert.False(entity.IsDeleted);
        Assert.Null(entity.DeletedAt);
    }

    [Fact] public void Restore_Deleted_ResetIsDeleted()
    {
        // Arrange
        var entity = new TestEntity
        {
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow
        };

        // Act
        entity.Restore();

        // Assert
        Assert.False(entity.IsDeleted);
        Assert.NotNull(entity.DeletedAt);
    }
}
