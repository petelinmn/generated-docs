// Solutions to the exercises of csharp/13-di-config-logging.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Solutions;

// Exercise 1: depend on an interface; the container injects a fake clock.
public interface IClock { DateTime Now { get; } }
public class FakeClock(DateTime now) : IClock { public DateTime Now { get; } = now; }
public class GreetingService(IClock clock)
{
    public string Greet(string n) => (clock.Now.Hour < 12 ? "Good morning, " : "Hello, ") + n;
}

// Exercise 2: instance counts reveal the lifetimes.
public class Journal { public List<string> Created { get; } = []; }
public class SingletonSvc { public SingletonSvc(Journal j) => j.Created.Add("singleton"); }
public class ScopedSvc { public ScopedSvc(Journal j) => j.Created.Add("scoped"); }
public class TransientSvc { public TransientSvc(Journal j) => j.Created.Add("transient"); }

// Exercise 3: fail fast on invalid configuration.
public class SmtpOptions
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; } = 25;
}

// Exercise 4: a singleton creates a scope per operation.
public class DbIds { private int _next; public int Next() => Interlocked.Increment(ref _next); }
public class Db(DbIds ids) { public int Id { get; } = ids.Next(); }
public class Cleaner(IServiceScopeFactory factory)
{
    public string Run()
    {
        using var scope = factory.CreateScope();
        return "db#" + scope.ServiceProvider.GetRequiredService<Db>().Id;
    }
}

// Exercise 5: a decorator built with a factory registration.
public interface IOrderService { string Place(string item); }
public class OrderService : IOrderService { public string Place(string item) => $"placed {item}"; }
public class LoggingOrderService(IOrderService inner, List<string> log) : IOrderService
{
    public string Place(string item)
    {
        log.Add($"before {item}");
        var result = inner.Place(item);
        log.Add($"after {result}");
        return result;
    }
}

public static class Exercises
{
    public static string Greet(DateTime now, string name)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IClock>(new FakeClock(now));
        services.AddTransient<GreetingService>();
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<GreetingService>().Greet(name);
    }

    public static string CountInstances()
    {
        var journal = new Journal();
        var services = new ServiceCollection();
        services.AddSingleton(journal);
        services.AddSingleton<SingletonSvc>();
        services.AddScoped<ScopedSvc>();
        services.AddTransient<TransientSvc>();
        using var provider = services.BuildServiceProvider();
        for (var i = 0; i < 2; i++)
        {
            using var scope = provider.CreateScope();
            for (var j = 0; j < 2; j++)
            {
                scope.ServiceProvider.GetRequiredService<SingletonSvc>();
                scope.ServiceProvider.GetRequiredService<ScopedSvc>();
                scope.ServiceProvider.GetRequiredService<TransientSvc>();
            }
        }

        return string.Join(" ", journal.Created.GroupBy(x => x).Select(g => $"{g.Key}={g.Count()}"));
    }

    public static IHost BuildSmtpHost(Dictionary<string, string?> settings)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        builder.Configuration.AddInMemoryCollection(settings);
        builder.Logging.ClearProviders();
        builder.Services.AddOptions<SmtpOptions>()
            .Bind(builder.Configuration.GetSection("Smtp"))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        return builder.Build();
    }

    public static string CleanTwice()
    {
        var services = new ServiceCollection();
        services.AddSingleton<DbIds>();
        services.AddScoped<Db>();
        services.AddSingleton<Cleaner>();
        using var provider = services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        var cleaner = provider.GetRequiredService<Cleaner>();
        return cleaner.Run() + " " + cleaner.Run();
    }

    public static (string Result, string Log) PlaceWithLogging(string item)
    {
        var log = new List<string>();
        var services = new ServiceCollection();
        services.AddSingleton<OrderService>();
        services.AddSingleton<IOrderService>(sp => new LoggingOrderService(sp.GetRequiredService<OrderService>(), log));
        using var provider = services.BuildServiceProvider();
        var result = provider.GetRequiredService<IOrderService>().Place(item);
        return (result, string.Join(" | ", log));
    }
}
