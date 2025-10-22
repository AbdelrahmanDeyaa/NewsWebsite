using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsWebsite.Models;

namespace NewsWebsite.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<News>(entity =>
            {
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Title).IsRequired().HasMaxLength(200);
                entity.Property(n => n.Summary).HasMaxLength(500);
                entity.Property(n => n.ImageUrl).HasMaxLength(500);

                entity.HasOne(n => n.Category)
                      .WithMany(c => c.News)
                      .HasForeignKey(n => n.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(n => n.Author)
                      .WithMany(u => u.AuthoredNews)
                      .HasForeignKey(n => n.AuthorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.Color).HasMaxLength(7);
            });

            builder.Entity<TeamMember>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Role).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Email).HasMaxLength(100);
                entity.Property(t => t.PhotoUrl).HasMaxLength(500);
                entity.Property(t => t.Bio).HasMaxLength(1000);
            });

            builder.Entity<ContactMessage>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Subject).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Message).IsRequired().HasMaxLength(5000);
            });
        }
    }
}
