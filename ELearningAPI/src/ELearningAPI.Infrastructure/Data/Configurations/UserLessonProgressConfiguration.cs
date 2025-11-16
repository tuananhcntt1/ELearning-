using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace ELearningAPI.Infrastructure.Data.Configurations
{
    public class UserLessonProgressConfiguration : IEntityTypeConfiguration<UserLessonProgress>
    {
        public void Configure(EntityTypeBuilder<UserLessonProgress> builder)
        {
            builder.ToTable("UserLessonProgresses");

            builder.HasKey(ulp => ulp.Id);

            builder.Property(ulp => ulp.UserId)
                .IsRequired();

            builder.Property(ulp => ulp.LessonId)
                .IsRequired();

            builder.Property(ulp => ulp.IsCompleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(ulp => ulp.CompletedAt)
                .IsRequired(false);

            builder.Property(ulp => ulp.WatchTimeInSeconds)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(ulp => new { ulp.UserId, ulp.LessonId })
                .IsUnique();

            builder.HasOne(u => u.User)
                .WithMany(ulp => ulp.UserLessonProgresses)
                .HasForeignKey(ulp => ulp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(l => l.Lesson)
                .WithMany(ulp => ulp.UserLessonProgresses)
                .HasForeignKey(ulp => ulp.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(ulp => 
                ulp.Lesson != null && !ulp.Lesson.IsDeleted &&
                ulp.Lesson.Section != null && !ulp.Lesson.Section.IsDeleted &&
                !ulp.Lesson.Section.Course.IsDeleted &&
                !ulp.User.IsDeleted);
        }
    }
}
