using Microsoft.EntityFrameworkCore;
using PSHP_Membership_Portal.Models.Payment;
using System.Configuration;


namespace PSHP_Membership_Portal.Models
{
    public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext

    {
      
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
        {
          

        }
        public DbSet<Member> Members { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<Payments> Payments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>()
                    .HasOne(m => m.Payment)
                    .WithOne(p => p.Application)
                    .HasForeignKey<Payments>(p => p.UserId)  // Points to Member.UserId
                    .HasPrincipalKey<Member>(m => m.UserId);
            modelBuilder.Entity<Member>(entity =>
            {
                // Ensure required fields are properly configured
                entity.Property(m => m.UserId)
                      .IsRequired() // Database column will be NOT NULL
                      .HasMaxLength(50);

                entity.Property(m => m.Password)
                      .IsRequired();

                // Add index for better performance
                entity.HasIndex(m => m.UserId)
                      .IsUnique();
            });
        }

    }
}
