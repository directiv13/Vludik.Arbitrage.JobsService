using MediatR;

namespace JobsService.Core.Commands.CreateJob;

public sealed record CreateJobCommand(
    string Symbol,
    ExchangeSelection BuyExchange,
    ExchangeSelection SellExchange,
    string Type,
    decimal SpreadPerc,
    decimal Size,
    decimal ChunkSize,
    string MarginType,
    short Leverage
) : IRequest<CreateJobResult>;
