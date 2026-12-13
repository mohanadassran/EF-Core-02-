using EF_Core_02.Configrations;
using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=EventHub;Trusted_Connection=true;TrustServerCertificate=true;");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EventConfigrations());
            modelBuilder.ApplyConfiguration(new BadgeConfigrations());
            modelBuilder.Entity<OrganizerProfile>(builder =>
            {
                builder.HasKey(p => p.Id); 
                builder.Property(p => p.Bio).HasMaxLength(500);
                builder.Property(p => p.Website).HasMaxLength(200);
                builder.Property(p => p.LogoUrl).HasMaxLength(300);

               
                builder.HasOne(p => p.Organizer)
                       .WithOne(o => o.Profile)
                       .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                       .IsRequired()
                       .OnDelete(DeleteBehavior.Restrict);
            });
        }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }

    }
}
