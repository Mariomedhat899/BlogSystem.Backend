using BlogSystem.Backend.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Fixed namespace
using Microsoft.EntityFrameworkCore;


namespace BlogSystem.Backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            base.OnModelCreating(builder);
            builder.Entity<BlogPost>().HasQueryFilter(P => !P.IsDeleted);
            builder.Entity<BlogPost>()
                .HasMany(P => P.Tags)
                .WithMany(T => T.Blogposts);
            builder.Entity<BlogPost>()
                .HasOne(P => P.Category)
                .WithMany(C => C.Blogposts)
                .HasForeignKey(P => P.CategoryId);
            builder.Entity<Comment>()
                    .HasOne(C => C.Post)
                    .WithMany(P => P.Comments)
                    .HasForeignKey(C => C.PostId)
                    .OnDelete(DeleteBehavior.Restrict);

        }

        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<Tag> Tags { get; set; }

        public DbSet<Comment> Comments { get; set; }


    }
}
