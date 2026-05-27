using Microsoft.EntityFrameworkCore;

namespace mostafa.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<SiteProfile> Profiles { get; set; }
        public DbSet<Skill> Skills { get; set; }
    }
}