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
    public class UserQuizAnswerConfiguration : IEntityTypeConfiguration<UserQuizAnswer>
    {
        public void Configure(EntityTypeBuilder<UserQuizAnswer> builder)
        {
            builder.ToTable("UserQuizAnswers");

            builder.HasKey(uqa => uqa.Id);

            builder.Property(uqa => uqa.UserQuizId)
                .IsRequired();

            builder.Property(uqa => uqa.QuizAnswerId)
                .IsRequired();

            builder.Property(uqa => uqa.IsCorrect)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(uqa => uqa.AnsweredAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            builder.HasOne(qq => qq.UserQuiz)
                .WithMany(uqa => uqa.UserQuizAnswers)
                .HasForeignKey(uqa => uqa.UserQuizId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);

            builder.HasOne(qa => qa.QuizAnswer)
                .WithMany(uqa => uqa.UserQuizAnswers)
                .HasForeignKey(uqa => uqa.QuizAnswerId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            builder.HasQueryFilter(uqa =>
                uqa.UserQuiz != null &&
                uqa.UserQuiz.Quiz.Section != null && !uqa.UserQuiz.Quiz.Section.IsDeleted &&
                !uqa.UserQuiz.Quiz.Section.Course.IsDeleted &&
                uqa.UserQuiz.User != null && !uqa.UserQuiz.User.IsDeleted);
        }
    }

}
