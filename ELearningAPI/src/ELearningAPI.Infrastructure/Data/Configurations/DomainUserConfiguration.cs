using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ELearningAPI.Infrastructure.Data.Configurations
{
    public class DomainUserConfiguration : IEntityTypeConfiguration<DomainUser>
    {
        public void Configure(EntityTypeBuilder<DomainUser> builder)
        {
            builder.ToTable("DomainUsers");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(u => u.Address)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(u => u.DateOfBirth)
                .IsRequired(false);

            builder
                .HasOne<ApplicationUser>()
                .WithOne(a => a.User)
                .HasForeignKey<DomainUser>(u => u.Id)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
