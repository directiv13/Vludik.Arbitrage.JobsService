namespace JobsService.Domain.Exceptions;

public class JobNotFoundException : Exception
{
    public JobNotFoundException(Guid jobId)
        : base($"Job {jobId} was not found.")
    {
    }
}
