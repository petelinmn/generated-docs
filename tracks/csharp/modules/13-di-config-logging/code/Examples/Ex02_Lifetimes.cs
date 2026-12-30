// Example: service lifetimes: singleton, scoped, transient
// Module: csharp/13-di-config-logging (basics)
// Tests: dotnet test --filter "FullyQualifiedName~LifetimeTests"
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public static class Lifetimes
{
    // Created instances are recorded per run, so repeated runs do not share state.
    private sealed class Journal { public List<string> Created { get; } = []; }
    private sealed class SingletonService { public SingletonService(Journal j) => j.Created.Add("singleton"); }
    private sealed class ScopedService { public ScopedService(Journal j) => j.Created.Add("scoped"); }
    private sealed class TransientService { public TransientService(Journal j) => j.Created.Add("transient"); }

    public static string Count(int scopes, int resolutionsPerScope)
    {
        var journal = new Journal();
        var services = new ServiceCollection();
        services.AddSingleton(journal);
        services.AddSingleton<SingletonService>();
        services.AddScoped<ScopedService>();
        services.AddTransient<TransientService>();
        using var provider = services.BuildServiceProvider();

        for (var i = 0; i < scopes; i++)
        {
            using var scope = provider.CreateScope();
            for (var j = 0; j < resolutionsPerScope; j++)
            {
                scope.ServiceProvider.GetRequiredService<SingletonService>();
                scope.ServiceProvider.GetRequiredService<ScopedService>();
                scope.ServiceProvider.GetRequiredService<TransientService>();
            }
        }

        return string.Join(" ", journal.Created.GroupBy(x => x).Select(g => $"{g.Key}={g.Count()}"));
    }
}
