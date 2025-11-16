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
    public class QuizAnswerConfiguration : IEntityTypeConfiguration<QuizAnswer>
    {
        public void Configure(EntityTypeBuilder<QuizAnswer> builder)
        {
            builder.ToTable("QuizAnswers");

            builder.HasKey(qa => qa.Id);

            builder.Property(qa => qa.QuestionId)
                .IsRequired();

            builder.Property(qa => qa.AnswerText)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            builder.Property(qa => qa.IsCorrect)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasOne(qa => qa.QuizQuestion)
                .WithMany(qq => qq.QuizAnswers)
                .HasForeignKey(qa => qa.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(q => 
                 q.QuizQuestion.Quiz.Section != null && !q.QuizQuestion.Quiz.Section.IsDeleted &&
                !q.QuizQuestion.Quiz.Section.Course.IsDeleted);
        }
    }

}
