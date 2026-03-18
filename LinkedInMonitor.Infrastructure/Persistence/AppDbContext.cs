using Microsoft.EntityFrameworkCore;
using LinkedInMonitor.Domain.Entities;

namespace LinkedInMonitor.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<JobPost> JobPosts { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobPost>().HasKey(p => p.Id);
    }
}