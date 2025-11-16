using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ELearningAPI.Infrastructure.Data.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                .HasMaxLength(200)
                .IsRequired();
            builder.Property(c => c.Description)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);
            builder.Property(c => c.ShortDescription)
                .HasMaxLength(200)
                .IsRequired(false);
            builder.Property(c => c.Slug)
                .HasMaxLength(220)
                .IsRequired();
            builder.HasIndex(c => c.Slug)
                .IsUnique();
            builder.Property(c => c.ImageUrl)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);
            builder.Property(c => c.InstructorId)
                .IsRequired();
            builder.Property(c => c.CategoryId)
                .IsRequired();
            builder.Property(c => c.DurationInHours)
                .HasDefaultValue(0)
                .IsRequired();
            builder.Property(l => l.TotalLesson)
                .HasDefaultValue(0)
                .IsRequired();
            builder.Property(c => c.Level)
                .HasConversion<string>()
                .HasDefaultValue(CourseLevel.Beginner)
                .IsRequired();

            builder.HasMany(c => c.Tags)
                .WithMany(t => t.Courses)
                .UsingEntity(ct => ct.ToTable("CourseTags"));

            builder.HasOne(c=>c.Instructor)
                .WithMany(u=>u.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Category)
                .WithMany(c => c.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}
