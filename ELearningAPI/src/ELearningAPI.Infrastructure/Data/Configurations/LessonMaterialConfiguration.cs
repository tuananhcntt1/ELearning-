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
    public  class LessonMaterialConfiguration : IEntityTypeConfiguration<LessonMaterial>
    {
        public void Configure(EntityTypeBuilder<LessonMaterial> builder)
        {
            builder.ToTable("LessonMaterials");

            builder.HasKey(lm => lm.Id);

            builder.Property(lm => lm.LessonId)
                .IsRequired();

            builder.Property(lm => lm.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(lm => lm.Description)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(lm => lm.FileUrl)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(lm => lm.FileType)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.HasOne(lm => lm.Lesson)
                .WithMany(l => l.LessonMaterials)
                .HasForeignKey(lm => lm.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(lm => 
                lm.Lesson != null && !lm.Lesson.IsDeleted &&
                lm.Lesson.Section != null && !lm.Lesson.Section.IsDeleted &&
                !lm.Lesson.Section.Course.IsDeleted);
        }
    }
}
