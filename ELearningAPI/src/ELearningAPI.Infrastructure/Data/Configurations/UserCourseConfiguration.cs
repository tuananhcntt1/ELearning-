using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Infrastructure.Data.Configurations
{
    public class UserCourseConfiguration : IEntityTypeConfiguration<UserCourse>
    {
        public void Configure(EntityTypeBuilder<UserCourse> builder)
        {
            builder.ToTable("UserCourses");

            builder.HasKey(uc => uc.Id);

            builder.Property(uc => uc.UserId)
                .IsRequired();

            builder.Property(uc => uc.CourseId)
                .IsRequired();

            builder.Property(uc => uc.EnrolledAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            builder.Property(uc => uc.CompletedAt)
                .IsRequired(false);

            builder.Property(uc => uc.CompletedLesson)
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(uc => uc.Status)
                .HasDefaultValue(UserCourseStatus.InProgress)
                .IsRequired();

            builder.HasIndex(uc => new { uc.UserId, uc.CourseId })
                .IsUnique();

            builder.HasOne(c => c.User)
                .WithMany(uc => uc.UserCourses)
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Course)
                .WithMany(uc => uc.UserCourses)
                .HasForeignKey(uc => uc.CourseId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            builder.HasQueryFilter(uc =>
                uc.Course != null && !uc.Course.IsDeleted &&
                uc.User != null && !uc.User.IsDeleted);
        }
    }
}
