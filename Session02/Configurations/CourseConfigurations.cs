using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Session02.Models;

namespace Session02.Configurations
{
    internal class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");
            builder.HasKey(C => C.Id);
            builder.Property(C => C.Title)
               .HasColumnType("varchar").HasMaxLength(100);

            builder.Property(C => C.Description)
               .HasMaxLength(1000);

            builder.Property(C => C.Credits)
               .HasDefaultValue(3);

        }
    }
}
