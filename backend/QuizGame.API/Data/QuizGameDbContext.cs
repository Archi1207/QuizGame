using Microsoft.EntityFrameworkCore;
using QuizGame.API.Models;

namespace QuizGame.API.Data
{
    public class QuizGameDbContext : DbContext
    {
        public QuizGameDbContext(DbContextOptions<QuizGameDbContext> options) : base(options)
        {
        }

        public DbSet<Question> Questions { get; set; }
        public DbSet<QuizResult> QuizResults { get; set; }
        public DbSet<UserPerformance> UserPerformances { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Questions Table Configuration
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text).IsRequired().HasMaxLength(500);
                entity.Property(e => e.OptionA).IsRequired().HasMaxLength(200);
                entity.Property(e => e.OptionB).IsRequired().HasMaxLength(200);
                entity.Property(e => e.OptionC).IsRequired().HasMaxLength(200);
                entity.Property(e => e.OptionD).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CorrectAnswer).IsRequired().HasMaxLength(1);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.DifficultyLevel).IsRequired();

                // Index for faster queries
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.DifficultyLevel);
                entity.HasIndex(e => new { e.Category, e.DifficultyLevel });
            });

            // QuizResults Table Configuration
            modelBuilder.Entity<QuizResult>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PlayerName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CompletedAt).IsRequired();

                // Index for leaderboard queries
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => new { e.Category, e.Score }).IsDescending(false, true);
            });

            // UserPerformance Table Configuration
            modelBuilder.Entity<UserPerformance>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CompletedAt).IsRequired();

                // Indexes for efficient queries
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => new { e.UserId, e.CompletedAt }).IsDescending(false, true);
                entity.HasIndex(e => new { e.UserId, e.Score }).IsDescending(false, true);
            });

            // User Table Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.LastActivityAt).IsRequired();

                // Index for lookups
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasIndex(e => e.Email);
            });
        }
    }
}
