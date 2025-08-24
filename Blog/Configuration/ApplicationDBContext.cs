using Blog.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Blog.Configuration
{
    public class ApplicationDBContext: IdentityDbContext<UserEntity>
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CommentEntity>().HasQueryFilter(comment => comment.Exists);
            builder.Entity<EntryEntity>().HasQueryFilter(entry => entry.Exists);
        }

        public DbSet<EntryEntity> Entries { get; set; }
        public DbSet<CommentEntity> Comments { get; set; }
        public DbSet<BatchEntity> Batches { get; set; }
    }
}
