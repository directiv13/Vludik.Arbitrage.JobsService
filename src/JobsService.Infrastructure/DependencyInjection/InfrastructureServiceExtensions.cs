using System.Text.Json.Serialization;
using JobsService.Core.Interfaces;
using JobsService.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using Vludik.Arbitrage.Events;

namespace JobsService.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    private const string EventsExchange = "arbitrage.events";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<JobsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("JobsDb")));

        services.AddScoped<IJobRepository, JobRepository>();

        services.AddMassTransit(x =>
        {
            x.SetEndpointNameFormatter(KebabCaseEndpointNameFormatter.Instance);

            x.UsingRabbitMq((_, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"], h =>
                {
                    h.Username(configuration["RabbitMq:Username"] ?? "guest");
                    h.Password(configuration["RabbitMq:Password"] ?? "guest");
                });

                cfg.ConfigureJsonSerializerOptions(opts =>
                {
                    opts.Converters.Add(new JsonStringEnumConverter());
                    return opts;
                });

                ConfigureTopicPublish<JobCreatedEvent>(cfg, "job.created");
                ConfigureTopicPublish<JobStoppedEvent>(cfg, "job.stopped");
            });
        });

        return services;
    }

    private static void ConfigureTopicPublish<T>(IRabbitMqBusFactoryConfigurator cfg, string routingKey)
        where T : class
    {
        cfg.Message<T>(m => m.SetEntityName(EventsExchange));
        cfg.Publish<T>(p => p.ExchangeType = ExchangeType.Topic);
        cfg.Send<T>(s => s.UseRoutingKeyFormatter(_ => routingKey));
    }
}
