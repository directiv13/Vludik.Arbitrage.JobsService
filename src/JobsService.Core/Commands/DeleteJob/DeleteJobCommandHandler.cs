using JobsService.Core.Interfaces;
using MassTransit;
using MediatR;
using Vludik.Arbitrage.Events;
using Vludik.Arbitrage.Events.Entities;

namespace JobsService.Core.Commands.DeleteJob;

public sealed class DeleteJobCommandHandler : IRequestHandler<DeleteJobCommand, Unit>
{
    private readonly IJobRepository _jobRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public DeleteJobCommandHandler(IJobRepository jobRepository, IPublishEndpoint publishEndpoint)
    {
        _jobRepository = jobRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Unit> Handle(DeleteJobCommand request, CancellationToken cancellationToken)
    {
        var job = await _jobRepository.GetByIdAsync(request.JobId, cancellationToken);

        await _jobRepository.DeleteAsync(request.JobId, cancellationToken);

        var @event = new JobStoppedEvent(
            job.Id,
            job.Symbol,
            new ExchangeRef(job.BuyExchange, ParseEventsContractType(job.BuyContract)),
            new ExchangeRef(job.SellExchange, ParseEventsContractType(job.SellContract)),
            DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());

        await _publishEndpoint.Publish(@event, cancellationToken);

        return Unit.Value;
    }

    private static ContractType ParseEventsContractType(string value) =>
        Enum.Parse<ContractType>(value, ignoreCase: true);
}
