// Example: keyed services.
// Module: csharp/13a-di-options-configuration-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Keyed"
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public static class Keyed
{
    #region basic
    public interface IStorage { string Name { get; } }
    public sealed class MemoryStorage : IStorage { public string Name => "memory"; }
    public sealed class DiskStorage : IStorage { public string Name => "disk"; }

    public sealed class Uploader([FromKeyedServices("disk")] IStorage storage)
    {
        public string Target => storage.Name;
    }

    public static (string Injected, string Resolved, bool PlainIsMissing) Basic()
    {
        var services = new ServiceCollection();
        services.AddKeyedSingleton<IStorage, MemoryStorage>("memory");
        services.AddKeyedSingleton<IStorage, DiskStorage>("disk");
        services.AddTransient<Uploader>();
        using var sp = services.BuildServiceProvider();

        return (sp.GetRequiredService<Uploader>().Target,
                sp.GetRequiredKeyedService<IStorage>("memory").Name,
                sp.GetService<IStorage>() is null);       // keyed registrations are invisible without a key
    }
    #endregion

    #region any-key
    public sealed class Tenant([ServiceKey] string key) { public string Key => key; }

    public static (string First, string Second, bool SameInstance) AnyKey()
    {
        var services = new ServiceCollection().AddKeyedSingleton<Tenant>(KeyedService.AnyKey);
        using var sp = services.BuildServiceProvider();
        var eu = sp.GetRequiredKeyedService<Tenant>("eu");
        var us = sp.GetRequiredKeyedService<Tenant>("us");
        return (eu.Key, us.Key, ReferenceEquals(eu, sp.GetRequiredKeyedService<Tenant>("eu")));
    }
    #endregion

    #region inherit
    public sealed class Settings;
    public sealed class Handler([FromKeyedServices] Settings settings) { public Settings Settings => settings; }

    public static bool InheritKey()
    {
        var services = new ServiceCollection();
        services.AddKeyedSingleton<Settings>("a").AddKeyedSingleton<Settings>("b");
        services.AddKeyedSingleton<Handler>("a").AddKeyedSingleton<Handler>("b");
        using var sp = services.BuildServiceProvider();
        // [FromKeyedServices] without an argument takes the key of the service being created.
        return ReferenceEquals(sp.GetRequiredKeyedService<Handler>("b").Settings,
                               sp.GetRequiredKeyedService<Settings>("b"));
    }
    #endregion
}
