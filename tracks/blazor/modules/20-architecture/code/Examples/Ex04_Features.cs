// Example: features register themselves; the shell does not know them in advance.
// Module: blazor/20-architecture (expert)
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed record Feature(string Title, Type Widget);

public static class FeatureRegistration
{
    public static IServiceCollection AddFeature<TWidget>(this IServiceCollection services, string title)
        where TWidget : Microsoft.AspNetCore.Components.IComponent =>
        services.AddSingleton(new Feature(title, typeof(TWidget)));
}
