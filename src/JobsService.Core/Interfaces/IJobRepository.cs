using JobsService.Domain.Entities;

namespace JobsService.Core.Interfaces;

public interface IJobRepository
{
    Task<JobEntity> GetByIdAsync(Guid id, CancellationToken ct);

    Task<JobEntity> CreateAsync(JobEntity entity, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);
}
