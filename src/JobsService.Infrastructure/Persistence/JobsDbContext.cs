using JobsService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobsService.Infrastructure.Persistence;

public class JobsDbContext : DbContext
{
    public JobsDbContext(DbContextOptions<JobsDbContext> options) : base(options)
    {
    }

    public DbSet<JobEntity> Jobs => Set<JobEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobEntity>(builder =>
        {
            builder.Property(j => j.SpreadPerc).HasPrecision(5, 2);
            builder.Property(j => j.Size).HasPrecision(18, 8);
            builder.Property(j => j.ChunkSize).HasPrecision(18, 8);

            builder.HasIndex(j => j.State).HasDatabaseName("ix_jobs_state");
            builder.HasIndex(j => j.Symbol).HasDatabaseName("ix_jobs_symbol");
        });

        base.OnModelCreating(modelBuilder);
    }
}
