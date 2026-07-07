using JobsService.Core.Interfaces;
using JobsService.Domain.Entities;
using JobsService.Domain.Enums;
using MassTransit;
using MediatR;
using Vludik.Arbitrage.Events;
using Vludik.Arbitrage.Events.Entities;
using EventsContractType = Vludik.Arbitrage.Events.Entities.ContractType;

namespace JobsService.Core.Commands.CreateJob;

public sealed class CreateJobCommandHandler : IRequestHandler<CreateJobCommand, CreateJobResult>
{
    private readonly IJobRepository _jobRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateJobCommandHandler(IJobRepository jobRepository, IPublishEndpoint publishEndpoint)
    {
        _jobRepository = jobRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<CreateJobResult> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        var entity = new JobEntity
        {
            Id = Guid.NewGuid(),
            Symbol = request.Symbol,
            BuyExchange = request.BuyExchange.Name,
            BuyContract = request.BuyExchange.ContractType.ToLowerInvariant(),
            SellExchange = request.SellExchange.Name,
            SellContract = request.SellExchange.ContractType.ToLowerInvariant(),
            Type = request.Type.ToLowerInvariant(),
            State = nameof(JobState.Created).ToLowerInvariant(),
            SpreadPerc = request.SpreadPerc,
            Size = request.Size,
            ChunkSize = request.ChunkSize,
            MarginType = request.MarginType.ToLowerInvariant(),
            Leverage = request.Leverage,
            CreatedAt = now,
            UpdatedAt = now
        };

        var created = await _jobRepository.CreateAsync(entity, cancellationToken);

        var @event = new JobCreatedEvent(
            created.Id,
            created.Symbol,
            new ExchangeRef(created.BuyExchange, ParseEventsContractType(created.BuyContract)),
            new ExchangeRef(created.SellExchange, ParseEventsContractType(created.SellContract)),
            now.ToUnixTimeMilliseconds());

        await _publishEndpoint.Publish(@event, cancellationToken);

        return new CreateJobResult(created.Id, created.State);
    }

    private static EventsContractType ParseEventsContractType(string value) =>
        Enum.Parse<EventsContractType>(value, ignoreCase: true);
}
