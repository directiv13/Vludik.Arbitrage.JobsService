using MediatR;

namespace JobsService.Core.Commands.DeleteJob;

public sealed record DeleteJobCommand(Guid JobId) : IRequest<Unit>;
