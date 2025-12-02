using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.Interfaces;
using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Application.UseCases;
using Bede.LotteryGame.Domain.Interfaces;
using Bede.LotteryGame.Infrastructure.Random;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bede.LotteryGame.ConsoleApp.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));
        if (configuration == null) throw new ArgumentNullException(nameof(configuration));

        services.Configure<LotteryConfig>(configuration.GetSection("Lottery"));

        services.AddTransient<PlayerGenerationService>();
        services.AddTransient<RunLotteryGameUseCase>();
        services.AddScoped<LotteryGameSession>();

        services.AddSingleton<IPrizeAllocator, PrizeAllocator>();

        return services;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        services.AddSingleton<IRandomProvider, RandomProvider>();

        return services;
    }
}