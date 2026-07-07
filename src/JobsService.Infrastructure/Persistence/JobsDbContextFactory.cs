using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace JobsService.Infrastructure.Persistence;

public class JobsDbContextFactory : IDesignTimeDbContextFactory<JobsDbContext>
{
    public JobsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<JobsDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=jobs;Username=postgres;Password=secret")
            .Options;

        return new JobsDbContext(options);
    }
}
