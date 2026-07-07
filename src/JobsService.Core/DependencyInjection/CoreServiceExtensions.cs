using FluentValidation;
using JobsService.Core.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace JobsService.Core.DependencyInjection;

public static class CoreServiceExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CoreServiceExtensions).Assembly));
        services.AddValidatorsFromAssembly(typeof(CoreServiceExtensions).Assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
