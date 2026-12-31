using JobTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Infrastructure;

public class JobContext(DbContextOptions<JobContext> options) : DbContext(options)
{
    public DbSet<JobApplication> Applications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var job = modelBuilder.Entity<JobApplication>();
        job.Property(x => x.Company).HasMaxLength(200);
        job.Property(x => x.Position).HasMaxLength(200);
        job.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);

    }
}

