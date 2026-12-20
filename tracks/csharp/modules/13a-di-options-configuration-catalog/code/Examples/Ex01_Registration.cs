// Example: every way to register a service.
// Module: csharp/13a-di-options-configuration-catalog (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Registration"
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Examples;

public static class Registration
{
    #region types
    public interface IClock { DateTimeOffset Now { get; } }
    public sealed class SystemClock : IClock { public DateTimeOffset Now => DateTimeOffset.UtcNow; }

    public interface IStep { string Name { get; } }
    public sealed class Validate : IStep { public string Name => "validate"; }
    public sealed class Save : IStep { public string Name => "save"; }

    public interface IReader { }
    public interface IWriter { }
    public sealed class FileStore : IReader, IWriter { }

    public interface IRepository<T> { }
    public sealed class Repository<T> : IRepository<T> { }
    public sealed class AuditedRepository : IRepository<int> { }
    #endregion

    #region basic
    public static ServiceProvider BuildBasic()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IClock, SystemClock>();           // one instance per provider
        services.AddScoped<Validate>();                          // one instance per scope
        services.AddTransient<Save>();                           // new instance every time
        services.AddSingleton(TimeProvider.System);              // ready instance, not disposed by the container
        services.AddSingleton<IList<string>>(_ => new List<string>()); // factory
        return services.BuildServiceProvider();
    }
    #endregion

    #region multiple
    public static (string Single, string All) Multiple()
    {
        var services = new ServiceCollection();
        services.AddTransient<IStep, Validate>();
        services.AddTransient<IStep, Save>();
        using var sp = services.BuildServiceProvider();

        var single = sp.GetRequiredService<IStep>().Name;                              // last wins
        var all = string.Join(",", sp.GetServices<IStep>().Select(s => s.Name));       // registration order
        return (single, all);
    }
    #endregion

    #region try-add
    public static int TryAddCounts()
    {
        var services = new ServiceCollection();
        services.TryAddSingleton<IStep, Validate>();   // added
        services.TryAddSingleton<IStep, Save>();       // ignored: IStep is already registered

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IStep, Validate>()); // same pair: ignored
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IStep, Save>());     // new implementation: added
        return services.Count;
    }

    public static string ReplaceAndRemove()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IStep, Validate>();
        services.Replace(ServiceDescriptor.Singleton<IStep, Save>());
        var name = services.BuildServiceProvider().GetRequiredService<IStep>().Name;
        services.RemoveAll<IStep>();
        return $"{name}, after RemoveAll: {services.Count}";
    }
    #endregion

    #region forwarding
    public static (bool TwoRegistrations, bool Forwarded) Forwarding()
    {
        var two = new ServiceCollection();
        two.AddSingleton<IReader, FileStore>();
        two.AddSingleton<IWriter, FileStore>();                    // a second FileStore instance
        using var a = two.BuildServiceProvider();

        var forwarded = new ServiceCollection();
        forwarded.AddSingleton<FileStore>();
        forwarded.AddSingleton<IReader>(p => p.GetRequiredService<FileStore>());
        forwarded.AddSingleton<IWriter>(p => p.GetRequiredService<FileStore>());
        using var b = forwarded.BuildServiceProvider();

        return (ReferenceEquals(a.GetRequiredService<IReader>(), a.GetRequiredService<IWriter>()),
                ReferenceEquals(b.GetRequiredService<IReader>(), b.GetRequiredService<IWriter>()));
    }
    #endregion

    #region open-generic
    public static (string ForString, string ForInt, int AllForInt) OpenGeneric()
    {
        var services = new ServiceCollection();
        services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
        services.AddSingleton<IRepository<int>, AuditedRepository>();   // closed registration
        using var sp = services.BuildServiceProvider();

        return (sp.GetRequiredService<IRepository<string>>().GetType().Name,
                sp.GetRequiredService<IRepository<int>>().GetType().Name,
                sp.GetServices<IRepository<int>>().Count());
    }
    #endregion
}
