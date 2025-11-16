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
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.ToTable("Lessons");

            builder.HasKey(l => l.Id);

            builder.Property(l => l.SectionId)
                .IsRequired();

            builder.Property(l => l.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(l => l.Description)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(l => l.Slug)
                .HasMaxLength(220)
                .IsRequired();

            builder.Property(l => l.VideoUrl)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(l => l.Content)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(l => l.PreviousId)
                .IsRequired(false);

            builder.Property(l => l.NextId)
                .IsRequired(false);

            builder.Property(l => l.DurationInMinutes)
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasOne(l => l.Section)
                .WithMany(s => s.Lessons)
                .HasForeignKey(l => l.SectionId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            builder.HasQueryFilter(l => 
                !l.IsDeleted &&
                l.Section != null && !l.Section.IsDeleted &&
                !l.Section.Course.IsDeleted);
        }
    }
}
