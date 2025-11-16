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
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.ToTable("Contacts");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.UserId)
                .IsRequired();

            builder.Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.Email)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(c => c.Subject)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(c => c.Message)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            builder.Property(c => c.Status)
                .HasDefaultValue(ContactStatus.InProgress)
                .IsRequired();

            builder.HasOne(c => c.User)
               .WithMany(u => u.Contacts)
               .HasForeignKey(c => c.UserId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(c => !c.User.IsDeleted);
        }
    }

}
