namespace JobsService.API.Contracts;

public sealed class ExchangeRequest
{
    public string Name { get; set; } = default!;

    public string ContractType { get; set; } = default!;
}
