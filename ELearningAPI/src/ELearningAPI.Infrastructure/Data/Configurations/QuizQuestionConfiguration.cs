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
    public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
    {
        public void Configure(EntityTypeBuilder<QuizQuestion> builder)
        {
            builder.ToTable("QuizQuestions");

            builder.HasKey(qq => qq.Id);

            builder.Property(qq => qq.QuizId)
                .IsRequired();

            builder.Property(qq => qq.Question)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            builder.Property(qq => qq.Points)
                .HasDefaultValue(1)
                .IsRequired();

            builder.HasOne(q => q.Quiz)
                .WithMany(qq => qq.QuizQuestions)
                .HasForeignKey(qq => qq.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(q => 
                q.Quiz != null &&
                q.Quiz.Section != null && !q.Quiz.Section.IsDeleted &&
                !q.Quiz.Section.Course.IsDeleted);
        }
    }
}
