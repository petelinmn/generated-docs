// Example: scopes, captive dependencies and disposal.
// Module: csharp/13a-di-options-configuration-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Scopes"
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public static class Scopes
{
    #region worker
    public sealed class UnitOfWork
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    // A singleton must not depend on a scoped service; it creates a scope per unit of work.
    public sealed class Worker(IServiceScopeFactory scopes)
    {
        public async Task<Guid> RunOnceAsync()
        {
            await using var scope = scopes.CreateAsyncScope();
            return scope.ServiceProvider.GetRequiredService<UnitOfWork>().Id;
        }
    }
    #endregion

    #region captive
    public sealed class Cache(UnitOfWork work)
    {
        public UnitOfWork Work { get; } = work;
    }

    public static string CaptiveError()
    {
        var services = new ServiceCollection();
        services.AddScoped<UnitOfWork>().AddSingleton<Cache>();
        try
        {
            using var sp = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
            return "built";
        }
        catch (AggregateException e) { return e.InnerExceptions[0].InnerException!.Message; }
    }
    #endregion

    #region disposal
    public sealed class Log { public List<string> Entries { get; } = []; }
    public sealed class Connection(Log log) : IDisposable { public void Dispose() => log.Entries.Add("Connection"); }
    public sealed class Transaction(Log log, Connection connection) : IDisposable
    {
        public Connection Connection { get; } = connection;
        public void Dispose() => log.Entries.Add("Transaction");
    }

    public static IReadOnlyList<string> DisposalOrder()
    {
        var services = new ServiceCollection();
        var log = new Log();
        services.AddSingleton(log).AddScoped<Connection>().AddScoped<Transaction>();
        using var sp = services.BuildServiceProvider();
        using (var scope = sp.CreateScope()) scope.ServiceProvider.GetRequiredService<Transaction>();
        return log.Entries;                                   // dependents are disposed first
    }
    #endregion

    #region async-disposal
    public sealed class AsyncOnly : IAsyncDisposable { public ValueTask DisposeAsync() => default; }

    public static async Task<string> AsyncDisposalAsync()
    {
        var services = new ServiceCollection().AddScoped<AsyncOnly>();
        await using var sp = services.BuildServiceProvider();
        await using (var good = sp.CreateAsyncScope()) good.ServiceProvider.GetRequiredService<AsyncOnly>();

        try
        {
            using var bad = sp.CreateScope();                  // synchronous Dispose
            bad.ServiceProvider.GetRequiredService<AsyncOnly>();
        }
        catch (InvalidOperationException e) { return e.Message; }
        return "no error";
    }
    #endregion
}
