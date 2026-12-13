using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Configrations
{
    public class EventConfigrations : IEntityTypeConfiguration<Event>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Event> builder)
        {
            builder.HasOne(E => E.Organizer)
                .WithMany(O => O.Events)
                .HasForeignKey(E => E.OrganizerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            ////builder.HasOne(E => E.Organizer)
            ////    .WithMany(O => O.Events)
            ////    .HasForeignKey(E => E.OrganizerId)
            ////    .IsRequired()
            ////    .OnDelete(DeleteBehavior.Restrict);
            //builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            //builder.Property(e => e.Description).IsRequired();
            //builder.Property(e => e.EndDate).IsRequired(false); // Optional

            //// علاقة One-to-Many مع Organizer
            //builder.HasOne(e => e.Organizer)
            //       .WithMany(o => o.Events)
            //       .HasForeignKey(e => e.OrganizerId)
            //       .IsRequired() // كل Event لازم يكون تبع Organizer (Mandatory)
            //       .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
