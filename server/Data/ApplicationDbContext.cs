using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using server.Models;

namespace server.Data
{
    public class ApplicationDbContext : IdentityDbContext<User,IdentityRole<Guid>,Guid>
    {
        public DbSet<Blog> Blogs {get;set;}
        public DbSet<Comment> Comments {get;set;}
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Comment>()
                .HasOne(x=>x.Blog)
                .WithMany(x=>x.Comments)
                .HasForeignKey(c=>c.BlogId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Blog>()
                .HasOne(b => b.user)
                .WithMany(u => u.Blogs)
                .HasForeignKey(b => b.userId)
                .OnDelete(DeleteBehavior.Cascade);

            List<IdentityRole<Guid>> roles = new List<IdentityRole<Guid>>
            {
                new IdentityRole<Guid>
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "User",
                    NormalizedName = "USER"
                }
            };
            
            modelBuilder.Entity<IdentityRole<Guid>>().HasData(roles);
        }
    }
}