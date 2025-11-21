using Microsoft.EntityFrameworkCore;
using CMCS.Models;

namespace CMCS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Claim> Claims { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.Lecturer)
                .WithMany(l => l.Claims)
                .HasForeignKey(c => c.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Claim)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            modelBuilder.Entity<Lecturer>().HasData(
                new Lecturer
                {
                    Id = "LEC001",
                    FirstName = "Henry",
                    LastName = "Smith",
                    Email = "henry.smith@iie.ac.za",
                    PhoneNumber = "0111234567",
                    Department = "Computer Science"
                },
                new Lecturer
                {
                    Id = "LEC002",
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Email = "sarah.johnson@iie.ac.za",
                    PhoneNumber = "0111234568",
                    Department = "Information Technology"
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = "COORD001",
                    Username = "coordinator",
                    Password = "coord123",
                    Role = UserRole.Coordinator,
                    Email = "coordinator@iie.ac.za"
                },
                new User
                {
                    Id = "MANAGER001",
                    Username = "manager",
                    Password = "manager123",
                    Role = UserRole.Manager,
                    Email = "manager@iie.ac.za"
                }
            );
        }
    }
}