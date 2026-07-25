using Microsoft.EntityFrameworkCore;

namespace HasanBlog.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<HasanBlog.Models.Post> Posts { get; set; }
        public DbSet<HasanBlog.Models.Category> Categories { get; set; }
        public DbSet<HasanBlog.Models.Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Models.Category>().HasData(
                new Models.Category { Id = 1, Name = "Technology", Description = "All about technology and innovation." },
                new Models.Category { Id = 2, Name = "Health", Description = "Tips and insights on health and wellness." },
                new Models.Category { Id = 3, Name = "Travel", Description = "Exploring the world and travel experiences." }
            );

            modelBuilder.Entity<Models.Post>().HasData(
                new Models.Post
                {
                    Id = 1,
                    Title = "The Future of AI: Trends and Predictions",
                    Content = "Artificial Intelligence is evolving...",
                    Author = "Hasan",
                    FeatureImagePath = "https://example.com/ai.jpg",
                    // FIXED: Using a static date instead of DateTime.Now
                    PublishedDate = new DateTime(2026, 6, 11, 0, 0, 0, DateTimeKind.Utc),
                    CategoryId = 1
                },
                new Models.Post
                {
                    Id = 2,
                    Title = "10 Tips for a Healthy Lifestyle",
                    Content = "Healthy lifestyle tips...",
                    Author = "Hasan",
                    FeatureImagePath = "https://example.com/health.jpg",
                    // FIXED: Using a static date instead of DateTime.Now
                    PublishedDate = new DateTime(2026, 6, 11, 0, 0, 0, DateTimeKind.Utc),
                    CategoryId = 2
                },
                new Models.Post
                {
                    Id = 3,
                    Title = "Top Travel Destinations for 2024",
                    Content = "Best places to visit...",
                    Author = "Hasan",
                    FeatureImagePath = "https://example.com/travel.jpg",
                    // FIXED: Using a static date instead of DateTime.Now
                    PublishedDate = new DateTime(2026, 6, 11, 0, 0, 0, DateTimeKind.Utc),
                    CategoryId = 3
                }
            );
        }
    }
}