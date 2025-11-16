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
    public class UserQuizConfiguration : IEntityTypeConfiguration<UserQuiz>
    {
        public void Configure(EntityTypeBuilder<UserQuiz> builder)
        {
            builder.ToTable("UserQuizzes");

            builder.HasKey(uq => uq.Id);

            builder.Property(uq => uq.UserId)
                .IsRequired();

            builder.Property(uq => uq.QuizId)
                .IsRequired();

            builder.Property(uq => uq.Score)
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(uq => uq.CorrectAnswers)
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(uq => uq.IsPassed)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(uq => uq.StartedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            builder.Property(uq => uq.CompletedAt)
                .IsRequired(false);

            builder.Property(uq => uq.TimeSpentInSeconds)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasOne(uq=>uq.User)
                .WithMany(u=>u.UserQuizzes)
                .HasForeignKey(uq => uq.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(uq => uq.Quiz)
                .WithMany(q => q.UserQuizzes)
                .HasForeignKey(uq => uq.QuizId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasQueryFilter(uq => 
                uq.Quiz != null &&
                uq.Quiz.Section != null && !uq.Quiz.Section.IsDeleted &&
                !uq.Quiz.Section.Course.IsDeleted &&
                uq.User != null && !uq.User.IsDeleted);
        }
    }
}
