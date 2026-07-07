using JobsService.Core.Interfaces;
using JobsService.Domain.Entities;
using JobsService.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace JobsService.Infrastructure.Persistence;

public class JobRepository : IJobRepository
{
    private readonly JobsDbContext _dbContext;

    public JobRepository(JobsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<JobEntity> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var job = await _dbContext.Jobs.FirstOrDefaultAsync(j => j.Id == id, ct);
        return job ?? throw new JobNotFoundException(id);
    }

    public async Task<JobEntity> CreateAsync(JobEntity entity, CancellationToken ct)
    {
        _dbContext.Jobs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var job = await _dbContext.Jobs.FirstOrDefaultAsync(j => j.Id == id, ct);
        if (job is null)
        {
            throw new JobNotFoundException(id);
        }

        job.State = "stopped";
        job.UpdatedAt = DateTimeOffset.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
    }
}
