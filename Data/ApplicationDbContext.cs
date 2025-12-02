using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BeFit.Models;

namespace BeFit.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutSession> WorkoutSessions { get; set; }
        public DbSet<WorkoutSessionDetail> WorkoutSessionDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure WorkoutSession
            builder.Entity<WorkoutSession>(entity =>
            {
                entity.HasOne(w => w.User)
                    .WithMany()
                    .HasForeignKey(w => w.UserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false); // Allow null UserId
            });

            // Configure WorkoutSessionDetail
            builder.Entity<WorkoutSessionDetail>(entity =>
            {
                entity.HasOne(d => d.WorkoutSession)
                    .WithMany(w => w.WorkoutSessionDetails)
                    .HasForeignKey(d => d.WorkoutSessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Exercise)
                    .WithMany(e => e.WorkoutSessionDetails)
                    .HasForeignKey(d => d.ExerciseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false); // Allow null UserId
            });
        }
    }
}

