namespace JobsService.API.Contracts;

public sealed class CreateJobRequest
{
    public string Symbol { get; set; } = default!;

    public ExchangeRequest BuyExchange { get; set; } = default!;

    public ExchangeRequest SellExchange { get; set; } = default!;

    public string Type { get; set; } = default!;

    public decimal SpreadPerc { get; set; }

    public decimal Size { get; set; }

    public decimal ChunkSize { get; set; }

    public string MarginType { get; set; } = default!;

    public short Leverage { get; set; }
}
