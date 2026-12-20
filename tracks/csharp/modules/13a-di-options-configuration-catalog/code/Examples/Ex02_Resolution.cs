// Example: constructor selection, optional dependencies and ActivatorUtilities.
// Module: csharp/13a-di-options-configuration-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Resolution"
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public static class Resolution
{
    #region constructors
    public sealed class Dependency;
    public sealed class TwoConstructors
    {
        public string Used { get; }
        public TwoConstructors() => Used = "()";
        public TwoConstructors(Dependency d) => Used = "(Dependency)";
    }

    public sealed class Optional(Dependency? dependency = null, int retries = 3)
    {
        public string Description { get; } = $"dependency={(dependency is null ? "null" : "resolved")}, retries={retries}";
    }

    public static (string Constructor, string Optional) Select()
    {
        var services = new ServiceCollection();
        services.AddSingleton<Dependency>().AddTransient<TwoConstructors>();
        using var sp = services.BuildServiceProvider();
        var ctor = sp.GetRequiredService<TwoConstructors>().Used;         // the longest satisfiable

        using var empty = new ServiceCollection().AddTransient<Optional>().BuildServiceProvider();
        var optional = empty.GetRequiredService<Optional>().Description;  // default values are used
        return (ctor, optional);
    }
    #endregion

    #region activator
    public sealed class Job(Dependency dependency, string name)
    {
        public string Name { get; } = name;
        public Dependency Dependency { get; } = dependency;
    }

    public static (string FromCreateInstance, string FromFactory) Activate()
    {
        using var sp = new ServiceCollection().AddSingleton<Dependency>().BuildServiceProvider();

        // Constructor arguments are matched by type; the rest comes from the container.
        var once = ActivatorUtilities.CreateInstance<Job>(sp, "import");

        // Compile once, create many times.
        ObjectFactory<Job> factory = ActivatorUtilities.CreateFactory<Job>([typeof(string)]);
        var again = factory(sp, ["export"]);
        return (once.Name, again.Name);
    }
    #endregion

    #region is-service
    public static (bool Registered, bool Unregistered, bool Provider) IsService()
    {
        using var sp = new ServiceCollection().AddSingleton<Dependency>().BuildServiceProvider();
        var check = sp.GetRequiredService<IServiceProviderIsService>();   // does not create anything
        return (check.IsService(typeof(Dependency)),
                check.IsService(typeof(Job)),
                check.IsService(typeof(IServiceProvider)));
    }
    #endregion
}
