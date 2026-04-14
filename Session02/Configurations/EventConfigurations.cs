using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Session02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Configurations
{
    public class EventConfig : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title).IsRequired();

            builder.HasOne(e => e.Organizer)
                   .WithMany(o => o.Events)
                   .HasForeignKey(e => e.OrganizerId);

            // Self Relationship (Sessions)
            builder .HasForeignKey(e => e.ParentEventId)
                    .OnDelete(DeleteBehavior.Restrict);

            // Shadow Properties
            builder.Property<DateTime>("CreatedAt");
            builder.Property<DateTime>("LastModified");
        }
    }
}
