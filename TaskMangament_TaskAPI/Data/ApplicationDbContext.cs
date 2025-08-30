using Microsoft.EntityFrameworkCore;
using TaskMangament_TaskAPI.Models;

namespace TaskMangament_TaskAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<VerificationCode> VerificationCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasMany(t => t.Tasks)
                .WithOne(t => t.User)
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<UserRole>()
                .HasKey(t => new { t.RoleId, t.UserId });
            modelBuilder.Entity<User>()
                .HasMany(p => p.UserRoles)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId);
            modelBuilder.Entity<Role>()
                .HasMany(p => p.UserRoles)
                .WithOne(p => p.Role)
                .HasForeignKey(p => p.RoleId);

            modelBuilder.Entity<User>()
                .HasIndex(p => p.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasMany(p => p.VerificationCodes)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.userId);
        }
    }
}
