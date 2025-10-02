using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Url_Shortener_App.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ShortUrl>()
                .HasIndex(x => x.Code)
                .IsUnique(); 
        }
    }




    public class ShortUrl
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public string OriginalUrl { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedByUserId { get; set; } // anonim için null
        public long Clicks { get; set; }
        public DateTime? LastAccessedAt { get; set; }
    }
}
