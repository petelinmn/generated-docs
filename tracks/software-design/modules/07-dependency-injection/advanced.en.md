---
title: "Dependency injection: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Dependency injection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Injection styles

| Style | When | Drawbacks |
|---|---|---|
| through the constructor | required dependencies (the default) | many parameters mean an overloaded class |
| through a property | optional dependencies with a reasonable default | the object can be in an incomplete state |
| through a method parameter | the dependency is needed by one call only | pollutes the signature |
| through a factory (`Func<T>`, a factory interface) | the dependency is created later or several times | one more level of indirection |

The rule: required goes into the constructor; a dependency for one call is a method parameter; the rest is a factory.

## Captive dependencies

A singleton that receives a scoped service in its constructor **captures** it: the scoped object (for example a database context) lives as long as the singleton although it was meant for one request. Without validation the container is silent; enabled validation (`ValidateScopes` and `ValidateOnBuild`) finds the error:
```csharp
using Microsoft.Extensions.DependencyInjection;

public class DbContextLike { }
public class CacheSingleton(DbContextLike db) { public DbContextLike Db => db; }   // a singleton holding a scoped object

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddScoped<DbContextLike>();
        services.AddSingleton<CacheSingleton>();

        // without validation the scoped object is silently captured by the singleton
        using (var provider = services.BuildServiceProvider(validateScopes: false))
        {
            var cache = provider.GetRequiredService<CacheSingleton>();
            Console.WriteLine($"no validation: captured {cache.Db.GetType().Name}");
        }

        try
        {
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        }
        catch (Exception e)
        {
            Console.WriteLine($"validation: {((AggregateException)e).InnerExceptions[0].Message}");
        }
    }
}
```

```text
no validation: captured DbContextLike
validation: Error while validating the service descriptor 'ServiceType: CacheSingleton Lifetime: Singleton ImplementationType: CacheSingleton': Cannot consume scoped service 'DbContextLike' from singleton 'CacheSingleton'.
```

In the built-in .NET container validation is enabled by default only in the development environment (in web applications); in other cases you enable it explicitly. In Python a hand-written container does not have this problem until you cache a "per request" object inside a singleton yourself.

## Circular dependencies

If `A` needs `B` and `B` needs `A`, the graph cannot be built:
```csharp
using Microsoft.Extensions.DependencyInjection;

public class A(B b) { }
public class B(A a) { }

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddTransient<A>();
        services.AddTransient<B>();
        using var provider = services.BuildServiceProvider();
        try { provider.GetRequiredService<A>(); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message.Split('\n')[0]); }
    }
}
```

```text
A circular dependency was detected for the service of type 'A'.
```

A cycle is a design signal: two services are too coupled. The cure: extract the common part into a third class, replace one link with an event ([Observer](../05-behavioral-patterns-1/overview.en.md)) or pass the dependency to a method. Working around it with property injection or `Lazy<T>` only hides the problem.

## Several implementations of one service

When several implementations of an interface are registered, the container has rules:
```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

public interface INotifier { string Name { get; } }
public class Email : INotifier { public string Name => "email"; }
public class Sms : INotifier { public string Name => "sms"; }
public class Push : INotifier { public string Name => "push"; }

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddSingleton<INotifier, Email>();
        services.AddSingleton<INotifier, Sms>();                       // a second registration of the same service type
        services.TryAddSingleton<INotifier, Push>();                   // ignored: the type is already registered
        services.AddKeyedSingleton<INotifier, Push>("urgent");         // keyed registration (.NET 8+)

        using var provider = services.BuildServiceProvider();
        Console.WriteLine($"single:  {provider.GetRequiredService<INotifier>().Name}");                       // the last one wins
        Console.WriteLine($"all:     {string.Join(",", provider.GetServices<INotifier>().Select(n => n.Name))}");
        Console.WriteLine($"keyed:   {provider.GetRequiredKeyedService<INotifier>("urgent").Name}");
    }
}
```

```text
single:  sms
all:     email,sms
keyed:   push
```

Requesting one service returns the **last** registration, `GetServices` returns all (in registration order), `TryAdd...` does not add if the type is already registered, and keyed services (`AddKeyed...`, .NET 8+) are selected by key. If you need "one of several by a condition", use [Strategy](../05-behavioral-patterns-1/overview.en.md) and a factory.

## DI in Python

Python is dynamic, so DI is often implemented without a container:

- parameters of functions and constructors (as in the example from the basics);
- `functools.partial` — substituting a dependency in advance;
- default values that a test overrides (careful: a default is evaluated once);
- `Protocol` — a description of what a class needs ([ISP](../01-solid/overview.en.md)).

Third-party containers exist but are usually excessive in small projects.

## How to choose

| Situation | Approach |
|---|---|
| An application up to a few dozen services | manual assembly (pure DI) |
| A web application on ASP.NET Core | the built-in container |
| Interceptors or complex conditional resolution are needed | a third-party container |
| A script or library in Python | parameters and functions |

## Best practices

- One composition root; business classes do not know about the container.
- Inject interfaces or narrow protocols, not concrete classes.
- No more than 3–4 constructor parameters: more is a reason to split the class.
- For stateful services think about thread safety before registering a singleton.
- Enable scope and graph validation at build time.
- Do not inject the container (`IServiceProvider`) into business classes.

## Common mistakes

- ❌ A singleton depends on a scoped service → ✅ scope validation, a factory or another scope.
- ❌ A cycle "solved" by lazy injection → ✅ revisit the boundaries.
- ❌ Registration by concrete classes everywhere → ✅ interfaces at the boundaries.
- ❌ One interface with a dozen methods for the sake of injection convenience → ✅ narrow interfaces.

## Related materials

- Before: [basic theory](basics.en.md), [01 · SOLID](../01-solid/advanced.en.md)
- Next: [expert theory](expert.en.md)
- Next module: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md)
- In C#: [Dependency injection, configuration, logging](../../../csharp/modules/13-di-config-logging/advanced.en.md)

## Sources

- [Dependency injection guidelines — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Service lifetimes — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [functools.partial — Python documentation](https://docs.python.org/3/library/functools.html#functools.partial)
