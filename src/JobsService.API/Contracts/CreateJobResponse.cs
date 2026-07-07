namespace JobsService.API.Contracts;

public sealed record CreateJobResponse(Guid JobId, string State);
