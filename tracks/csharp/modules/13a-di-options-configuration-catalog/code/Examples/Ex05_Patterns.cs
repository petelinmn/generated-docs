// Example: decorator, factory and lazy patterns on top of the built-in container.
// Module: csharp/13a-di-options-configuration-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Patterns"
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public static class Patterns
{
    #region decorator
    public interface IGreeter { string Greet(string name); }
    public sealed class Greeter : IGreeter { public string Greet(string name) => $"Hello, {name}"; }
    public sealed class Exclaim(IGreeter inner) : IGreeter { public string Greet(string name) => inner.Greet(name) + "!"; }

    public static string Decorator()
    {
        var services = new ServiceCollection();
        services.AddTransient<Greeter>();
        services.AddTransient<IGreeter>(p => ActivatorUtilities.CreateInstance<Exclaim>(p, p.GetRequiredService<Greeter>()));
        using var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<IGreeter>().Greet("Ann");
    }
    #endregion

    #region factory
    public sealed class Report(string format, TimeProvider time)
    {
        public string Title => $"{format} report, {time.GetUtcNow().Year}";
    }

    public sealed class ReportFactory(IServiceProvider services)
    {
        public Report Create(string format) => ActivatorUtilities.CreateInstance<Report>(services, format);
    }

    public static string Factory()
    {
        var services = new ServiceCollection();
        services.AddSingleton(TimeProvider.System).AddTransient<ReportFactory>();
        using var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<ReportFactory>().Create("pdf").Title;
    }
    #endregion

    #region lazy
    public sealed class Heavy
    {
        public static int Created;
        public Heavy() => Interlocked.Increment(ref Created);
    }

    public static (int Before, int After) LazyDependency()
    {
        Heavy.Created = 0;
        var services = new ServiceCollection();
        services.AddSingleton<Heavy>();
        services.AddSingleton(p => new Lazy<Heavy>(p.GetRequiredService<Heavy>));   // Lazy<T> is not built in
        using var sp = services.BuildServiceProvider();
        var lazy = sp.GetRequiredService<Lazy<Heavy>>();
        var before = Heavy.Created;
        _ = lazy.Value;
        return (before, Heavy.Created);
    }
    #endregion
}
