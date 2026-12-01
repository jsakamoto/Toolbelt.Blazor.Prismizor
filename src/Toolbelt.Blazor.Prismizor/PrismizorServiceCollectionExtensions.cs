using Microsoft.Extensions.DependencyInjection;
using Toolbelt.Blazor.Prismizor;

namespace Toolbelt.Blazor.Extensions.DependencyInjection;

/// <summary>
/// Extension methods to add the services of Prismizor to an <see cref="IServiceCollection"/>.
/// </summary>
public static class PrismizorServiceCollectionExtensions
{
    /// <summary>
    /// Adds an <see cref="IPrismizorLanguageRegistry"/> as a singleton service. The <c>CodeBlock</c> component uses it to
    /// highlight the code blocks of Markdown.
    /// </summary>
    /// <param name="services">The service collection to add the registry to.</param>
    /// <param name="configure">A delegate that registers the languages, such as <c>registry.Register(PrismizorLanguages.CSharp, "cs")</c>.</param>
    /// <returns>The same service collection, so that you can chain the calls.</returns>
    public static IServiceCollection AddPrismizorLanguageRegistry(this IServiceCollection services, Action<PrismizorLanguageRegistryBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var builder = new PrismizorLanguageRegistryBuilder();
        configure(builder);
        services.AddSingleton(builder.Build());
        return services;
    }
}
