// Dosya: Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using QAPortal.Models.Entities;

namespace QAPortal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<IdentityRole> Roles => Set<IdentityRole>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Answer> Answers => Set<Answer>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<QuestionTag> QuestionTags => Set<QuestionTag>();
        public DbSet<Vote> Votes => Set<Vote>();
        public DbSet<Report> Reports => Set<Report>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // AppUser Konfigürasyonu
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.UserName).HasColumnName("Username").HasMaxLength(50).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
                entity.Property(u => u.NormalizedUserName).HasMaxLength(50);
                entity.Property(u => u.NormalizedEmail).HasMaxLength(150);
                entity.Property(u => u.ConcurrencyStamp).IsConcurrencyToken();
                entity.HasIndex(u => u.UserName).IsUnique();
                entity.HasIndex(u => u.NormalizedUserName).IsUnique();
                entity.HasIndex(u => u.NormalizedEmail).IsUnique();
                entity.HasOne<IdentityRole>().WithMany().HasForeignKey(u => u.Role).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<IdentityRole>(entity =>
            {
                entity.Property(x => x.Id).HasMaxLength(30);
                entity.Property(x => x.NormalizedName).HasMaxLength(30);
                entity.HasIndex(x => x.NormalizedName).IsUnique();
                entity.HasData(
                    new IdentityRole { Id = "Admin", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "admin-v1" },
                    new IdentityRole { Id = "User", Name = "User", NormalizedName = "USER", ConcurrencyStamp = "user-v1" });
            });

            // Category Konfigürasyonu
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            // Tag Konfigürasyonu
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasIndex(t => t.Slug).IsUnique();
            });

            // Question Konfigürasyonu
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasIndex(q => q.Slug).IsUnique();

                entity.HasOne(q => q.User)
                    .WithMany(u => u.Questions)
                    .HasForeignKey(q => q.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(q => q.Category)
                    .WithMany(c => c.Questions)
                    .HasForeignKey(q => q.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Answer Konfigürasyonu
            modelBuilder.Entity<Answer>(entity =>
            {
                entity.HasIndex(a => a.QuestionId).IsUnique().HasFilter("[IsAccepted] = 1");
                entity.HasOne(a => a.Question)
                    .WithMany(q => q.Answers)
                    .HasForeignKey(a => a.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.User)
                    .WithMany(u => u.Answers)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // QuestionTag (Çoka-Çok İlişki) Konfigürasyonu
            modelBuilder.Entity<QuestionTag>(entity =>
            {
                entity.HasKey(qt => new { qt.QuestionId, qt.TagId });

                entity.HasOne(qt => qt.Question)
                    .WithMany(q => q.QuestionTags)
                    .HasForeignKey(qt => qt.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(qt => qt.Tag)
                    .WithMany(t => t.QuestionTags)
                    .HasForeignKey(qt => qt.TagId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Vote Konfigürasyonu (Multiple Cascade Paths engellendi)
            modelBuilder.Entity<Vote>(entity =>
            {
                entity.HasOne(v => v.User)
                    .WithMany(u => u.Votes)
                    .HasForeignKey(v => v.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Question)
                    .WithMany(q => q.Votes)
                    .HasForeignKey(v => v.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Answer)
                    .WithMany(a => a.Votes)
                    .HasForeignKey(v => v.AnswerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Bir kullanıcı aynı soruya veya aynı cevaba yalnızca 1 kez oy verebilir
                entity.HasIndex(v => new { v.UserId, v.QuestionId })
                    .IsUnique()
                    .HasFilter("[QuestionId] IS NOT NULL");

                entity.HasIndex(v => new { v.UserId, v.AnswerId })
                    .IsUnique()
                    .HasFilter("[AnswerId] IS NOT NULL");
            });

            // Report (Şikayet/Moderasyon) Konfigürasyonu
            modelBuilder.Entity<Report>(entity =>
            {
                entity.HasIndex(r => new { r.ReporterUserId, r.QuestionId }).IsUnique().HasFilter("[QuestionId] IS NOT NULL AND [Status] = N'Pending'");
                entity.HasIndex(r => new { r.ReporterUserId, r.AnswerId }).IsUnique().HasFilter("[AnswerId] IS NOT NULL AND [Status] = N'Pending'");
                entity.HasOne(r => r.ReporterUser)
                    .WithMany(u => u.Reports)
                    .HasForeignKey(r => r.ReporterUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Question)
                    .WithMany(q => q.Reports)
                    .HasForeignKey(r => r.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Answer)
                    .WithMany(a => a.Reports)
                    .HasForeignKey(r => r.AnswerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
