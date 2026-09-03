using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Shane32.RealPageClient.Internal;

namespace Shane32.RealPageClient;

/// <summary>
/// Extension methods for registering the RealPage client.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the RealPage client services and options validation.
    /// </summary>
    /// <param name="services">The application service collection.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddRealPageClient(this IServiceCollection services)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));

        services.AddOptions<RealPageClientOptions>().ValidateOnStart();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<RealPageClientOptions>, RealPageClientOptionsValidator>());
        services.TryAddSingleton<RealPageClient>();

        return services;
    }

    /// <summary>
    /// Adds and configures the RealPage client services.
    /// </summary>
    /// <param name="services">The application service collection.</param>
    /// <param name="configureOptions">A delegate that configures the RealPage client.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddRealPageClient(
        this IServiceCollection services,
        Action<RealPageClientOptions> configureOptions)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));
        if (configureOptions == null)
            throw new ArgumentNullException(nameof(configureOptions));

        return services
            .AddRealPageClient()
            .Configure(configureOptions);
    }

    /// <summary>
    /// Adds and configures the RealPage client services from a configuration section.
    /// </summary>
    /// <param name="services">The application service collection.</param>
    /// <param name="configuration">The configuration section to bind to <see cref="RealPageClientOptions"/>.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddRealPageClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));
        if (configuration == null)
            throw new ArgumentNullException(nameof(configuration));

        services.AddRealPageClient();
        services.Configure<RealPageClientOptions>(configuration);

        return services;
    }
}
