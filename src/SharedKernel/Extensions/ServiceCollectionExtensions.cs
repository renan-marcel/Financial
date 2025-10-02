using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Abstractions.Clock;

namespace SharedKernel.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddShared(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        return services;
    }
}
