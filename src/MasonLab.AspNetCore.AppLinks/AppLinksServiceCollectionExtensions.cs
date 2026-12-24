using MasonLab.AspNetCore.AppLinks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers the app-link files.</summary>
public static class AppLinksServiceCollectionExtensions
{
    /// <summary>
    /// Registers the app-link files, bound from <paramref name="configuration"/> (usually the <c>AppLinks</c> section)
    /// and checked at startup. Map them with <c>MapAppLinks</c>.
    /// </summary>
    public static IServiceCollection AddAppLinks(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return services.AddAppLinks(options => configuration.Bind(options));
    }

    /// <summary>Registers the app-link files set in code, checked at startup. Map them with <c>MapAppLinks</c>.</summary>
    public static IServiceCollection AddAppLinks(this IServiceCollection services, Action<AppLinksOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        services.AddOptions<AppLinksOptions>().Configure(configure).ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<AppLinksOptions>, AppLinksOptionsValidator>());
        services.TryAddSingleton(provider => new AppLinkDocuments(provider.GetRequiredService<IOptions<AppLinksOptions>>().Value));
        return services;
    }
}
