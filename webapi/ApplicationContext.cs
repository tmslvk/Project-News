using Microsoft.EntityFrameworkCore;
using webapi.Model;
using WebApp.Models;

namespace webapi
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Post> Posts { get; set; } = null!;
        public DbSet<Like> Likes { get; set; } = null!;
        public DbSet<DeletedPost> DeletedPosts { get; set; } = null!;

        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Post -> User
            modelBuilder.Entity<User>()
            .HasMany(u => u.Posts)
            .WithOne(uo => uo.Author)
            .HasForeignKey(uo => uo.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

            // Like -> User
            modelBuilder.Entity<Like>()
                .HasKey(l => l.Id);

            // DeletedPost -> Post
            modelBuilder.Entity<Post>()
                .HasMany(p => p.DeletedPosts)
                .WithOne(d => d.Post)
                .HasForeignKey(d => d.PostId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
