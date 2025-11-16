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
    public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            builder.ToTable("Quizzes");

            builder.HasKey(q => q.Id);

            builder.Property(q => q.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(q => q.Description)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(q => q.TimeLimit)
                .HasDefaultValue(30)
                .IsRequired();

            builder.Property(q => q.TotalQuestion)
                .HasDefaultValue(0)
                .IsRequired();

            builder.Property(q => q.PassingScore)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(q => q.SectionId)
                .IsUnique();

            builder.HasOne(q => q.Section)
               .WithOne(s => s.Quiz)
               .HasForeignKey<Quiz>(q => q.SectionId)
               .IsRequired();

            builder.HasQueryFilter(q => 
                q.Section != null && !q.Section.IsDeleted && 
                !q.Section.Course.IsDeleted);
        }
    }
}
