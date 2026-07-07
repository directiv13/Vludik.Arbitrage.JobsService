using FluentValidation;
using JobsService.Domain.Enums;

namespace JobsService.Core.Commands.CreateJob;

public sealed class CreateJobCommandValidator : AbstractValidator<CreateJobCommand>
{
    public CreateJobCommandValidator()
    {
        RuleFor(x => x.Symbol).NotEmpty().MaximumLength(20);

        RuleFor(x => x.BuyExchange.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SellExchange.Name).NotEmpty().MaximumLength(50);

        RuleFor(x => x.BuyExchange.ContractType)
            .Must(BeValidEnum<ContractType>)
            .WithMessage("BuyExchange.ContractType must be a valid contract type.");
        RuleFor(x => x.SellExchange.ContractType)
            .Must(BeValidEnum<ContractType>)
            .WithMessage("SellExchange.ContractType must be a valid contract type.");

        RuleFor(x => x.Type)
            .Must(BeValidEnum<JobType>)
            .WithMessage("Type must be a valid job type.");

        RuleFor(x => x.SpreadPerc).GreaterThan(0).LessThanOrEqualTo(100);

        RuleFor(x => x.Size).GreaterThan(0);

        RuleFor(x => x.ChunkSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(x => x.Size)
            .WithMessage("ChunkSize must be less than or equal to Size.");

        RuleFor(x => x.MarginType)
            .Must(BeValidEnum<MarginType>)
            .WithMessage("MarginType must be a valid margin type.");

        RuleFor(x => x.Leverage).InclusiveBetween((short)1, (short)500);
    }

    private static bool BeValidEnum<TEnum>(string value) where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, ignoreCase: true, out _);
}
