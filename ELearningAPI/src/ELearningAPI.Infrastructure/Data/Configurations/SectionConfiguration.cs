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
    public class SectionConfiguration : IEntityTypeConfiguration<Section>
    {
        public void Configure(EntityTypeBuilder<Section> builder)
        {
            builder.ToTable("Sections");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.CourseId)
                .IsRequired();

            builder.Property(s => s.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(s => s.PreviousId)
                .IsRequired(false);
            
            builder.Property(s => s.NextId)
                .IsRequired(false);

            builder.HasOne(l => l.Course)
                .WithMany(s => s.Sections)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Quiz) 
               .WithOne(q => q.Section) 
               .HasForeignKey<Quiz>(q => q.SectionId)
               .OnDelete(DeleteBehavior.Cascade)
               .IsRequired();

            builder.HasQueryFilter(s => !s.IsDeleted && !s.Course.IsDeleted);
        }
    }
}
