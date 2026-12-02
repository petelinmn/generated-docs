---
title: "Dependency injection: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Dependency injection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15) with the `Microsoft.Extensions.DependencyInjection` 11.0.0 package, Python — 3.15; outputs are copied from the runs. The service namespace in which every fragment was wrapped is removed from error messages.

## Why dependency injection exists

When a class creates what it needs itself (`new SmtpMailer()`), it is rigidly tied to a concrete class: a test cannot substitute a stub, and changing the implementation requires editing the class. DI turns this around: a class **declares** a need (a constructor parameter), and outside code supplies it. It is a concrete use of [DIP](../01-solid/basics.en.md) and a special case of inversion of control.

| Term | Meaning |
|---|---|
| Dependency inversion (DIP) | a principle: the high level depends on an abstraction |
| Inversion of control (IoC) | a general idea: the flow of control belongs to the framework, not your code |
| Dependency injection (DI) | a technique: dependencies are passed from outside |
| Container (IoC container) | a tool that assembles an object graph automatically |

## Constructor injection

One class creates the dependency itself (a test always sends a real email), the other receives it from outside:
```csharp
public class SmtpMailer { public string Send(string to) => $"smtp -> {to}"; }

public class SignupBad                                    // creates its own dependency: cannot be replaced
{
    private readonly SmtpMailer _mailer = new();
    public string Register(string email) => _mailer.Send(email);
}

public interface IMailer { string Send(string to); }
public class Smtp : IMailer { public string Send(string to) => $"smtp -> {to}"; }
public class FakeMailer : IMailer
{
    public List<string> Sent { get; } = new();
    public string Send(string to) { Sent.Add(to); return "fake"; }
}

public class SignupGood(IMailer mailer)                    // the dependency comes from outside (constructor injection)
{
    public string Register(string email) => mailer.Send(email);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new SignupBad().Register("a@x.io"));          // always real SMTP, even in a test
        var fake = new FakeMailer();
        new SignupGood(fake).Register("a@x.io");                        // a test passes a fake
        Console.WriteLine($"fake got: {string.Join(",", fake.Sent)}");
        Console.WriteLine(new SignupGood(new Smtp()).Register("a@x.io"));
    }
}
```

```python
class Smtp:
    def send(self, to: str) -> str:
        return f"smtp -> {to}"


class SignupBad:
    def __init__(self) -> None:
        self._mailer = Smtp()                    # creates its own dependency: cannot be replaced

    def register(self, email: str) -> str:
        return self._mailer.send(email)


class FakeMailer:
    def __init__(self) -> None:
        self.sent = []

    def send(self, to: str) -> str:
        self.sent.append(to)
        return "fake"


class SignupGood:
    def __init__(self, mailer) -> None:          # the dependency comes from outside (constructor injection)
        self._mailer = mailer

    def register(self, email: str) -> str:
        return self._mailer.send(email)


print(SignupBad().register("a@x.io"))            # always real SMTP, even in a test
fake = FakeMailer()
SignupGood(fake).register("a@x.io")              # a test passes a fake
print(f"fake got: {','.join(fake.sent)}")
print(SignupGood(Smtp()).register("a@x.io"))
```

```text
smtp -> a@x.io
fake got: a@x.io
smtp -> a@x.io
```

A test passes a `FakeMailer` and checks that the email was "sent" without touching the network. The constructor is the best place for required dependencies: an object cannot be created in an incomplete state.

## The composition root

Somewhere the concrete classes have to be chosen and connected. This is done **once, at the entry of the application** — in the composition root. The rest of the code knows only interfaces:
```csharp
public interface IClock { DateTime Now { get; } }
public class FixedClock : IClock { public DateTime Now => new(2026, 1, 1); }

public interface IRepo { void Save(string item); }
public class ConsoleRepo(IClock clock) : IRepo
{
    public void Save(string item) => Console.WriteLine($"saved '{item}' at {clock.Now:yyyy-MM-dd}");
}

public class OrderService(IRepo repo)
{
    public void Place(string item) => repo.Save(item);
}

public static class Demo
{
    public static void Run()
    {
        // the composition root: the one place that knows concrete classes and wires the graph
        IClock clock = new FixedClock();
        IRepo repo = new ConsoleRepo(clock);
        var service = new OrderService(repo);

        service.Place("book");
    }
}
```

```python
from datetime import date


class FixedClock:
    def today(self) -> date:
        return date(2026, 1, 1)


class ConsoleRepo:
    def __init__(self, clock) -> None:
        self._clock = clock

    def save(self, item: str) -> None:
        print(f"saved '{item}' at {self._clock.today():%Y-%m-%d}")


class OrderService:
    def __init__(self, repo) -> None:
        self._repo = repo

    def place(self, item: str) -> None:
        self._repo.save(item)


def main() -> None:
    # the composition root: the one place that knows concrete classes and wires the graph
    clock = FixedClock()
    repo = ConsoleRepo(clock)
    service = OrderService(repo)
    service.place("book")


main()
```

```text
saved 'book' at 2026-01-01
```

This is "DI without a container" (pure DI): enough for small programs. When the graph grows, assembly is handed to a container.

## A container

A container receives "interface → implementation" registrations and builds the graph itself, passing dependencies into constructors. The same graph through the built-in .NET container:
```csharp
using Microsoft.Extensions.DependencyInjection;

public interface IClock { DateTime Now { get; } }
public class FixedClock : IClock { public DateTime Now => new(2026, 1, 1); }
public interface IRepo { void Save(string item); }
public class ConsoleRepo(IClock clock) : IRepo
{
    public void Save(string item) => Console.WriteLine($"saved '{item}' at {clock.Now:yyyy-MM-dd}");
}
public class OrderService(IRepo repo) { public void Place(string item) => repo.Save(item); }

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IClock, FixedClock>();
        services.AddScoped<IRepo, ConsoleRepo>();
        services.AddTransient<OrderService>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<OrderService>().Place("book");   // the container builds the whole graph
    }
}
```

```text
saved 'book' at 2026-01-01
```

`GetRequiredService<OrderService>()` built `OrderService → ConsoleRepo → FixedClock` itself. Python has no standard container; a small example with a hand-written one (a singleton and a transient service):

```python
class Container:
    """A tiny container: factories registered per name, singleton or transient."""

    def __init__(self) -> None:
        self._factories, self._singletons = {}, {}

    def register(self, name: str, factory, singleton: bool = False) -> None:
        self._factories[name] = (factory, singleton)

    def resolve(self, name: str):
        factory, singleton = self._factories[name]
        if not singleton:
            return factory(self)
        if name not in self._singletons:
            self._singletons[name] = factory(self)
        return self._singletons[name]


class Repo:
    created = 0

    def __init__(self) -> None:
        Repo.created += 1


class Service:
    def __init__(self, repo: Repo) -> None:
        self.repo = repo


c = Container()
c.register("repo", lambda c: Repo(), singleton=True)
c.register("service", lambda c: Service(c.resolve("repo")))      # transient: a new Service every time

a, b = c.resolve("service"), c.resolve("service")
print(f"services differ: {a is not b}, repo shared: {a.repo is b.repo}, repos created: {Repo.created}")
```

```text
services differ: True, repo shared: True, repos created: 1
```

## Service lifetimes

| Lifetime | Instance | A typical example |
|---|---|---|
| Singleton | one for the whole application | a cache, configuration, an HTTP client |
| Scoped | one per scope (in the web — per request) | a database context |
| Transient | a new one on every request | lightweight stateless services |
```csharp
using Microsoft.Extensions.DependencyInjection;

public class Counter { private static int _next; public int Id { get; } = ++_next; }
public class SingletonSvc : Counter;
public class ScopedSvc : Counter;
public class TransientSvc : Counter;

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddSingleton<SingletonSvc>();
        services.AddScoped<ScopedSvc>();
        services.AddTransient<TransientSvc>();
        using var provider = services.BuildServiceProvider();

        for (int request = 1; request <= 2; request++)
        {
            using var scope = provider.CreateScope();          // one scope ~ one web request
            var sp = scope.ServiceProvider;
            Console.WriteLine($"request {request}: singleton={sp.GetRequiredService<SingletonSvc>().Id} " +
                $"scoped={sp.GetRequiredService<ScopedSvc>().Id}/{sp.GetRequiredService<ScopedSvc>().Id} " +
                $"transient={sp.GetRequiredService<TransientSvc>().Id}/{sp.GetRequiredService<TransientSvc>().Id}");
        }
    }
}
```

```text
request 1: singleton=1 scoped=2/2 transient=3/4
request 2: singleton=1 scoped=5/5 transient=6/7
```

The singleton got number 1 in both requests. A scoped service is one within a request (`2/2`, then `5/5`) and a new one in the next request. A transient is new every time (`3/4`, `6/7`). The numbers run through because the counter is shared.

## The service locator — an anti-pattern

A service locator is a global registry from which a class itself takes what it needs (`Locator.Get<IMailer>()`). It looks like DI but hides dependencies:
```csharp
public interface IMailer { string Send(string to); }
public class Smtp : IMailer { public string Send(string to) => $"smtp -> {to}"; }

public static class Locator                                  // a static registry: the anti-pattern
{
    private static readonly Dictionary<Type, object> Items = new();
    public static void Register<T>(T item) where T : notnull => Items[typeof(T)] = item;
    public static T Get<T>() => (T)Items[typeof(T)];
}

public class SignupViaLocator
{
    public string Register(string email) => Locator.Get<IMailer>().Send(email);   // the dependency is invisible
}

public class SignupViaConstructor(IMailer mailer)
{
    public string Register(string email) => mailer.Send(email);                   // the dependency is explicit
}

public static class Demo
{
    public static void Run()
    {
        var service = new SignupViaLocator();                 // compiles and constructs without complaint...
        try { service.Register("a@x.io"); }
        catch (KeyNotFoundException) { Console.WriteLine("locator: fails only at run time, deep inside the method"); }

        Locator.Register<IMailer>(new Smtp());
        Console.WriteLine(service.Register("a@x.io"));
        // SignupViaConstructor cannot even be created without a mailer: the compiler enforces it
        Console.WriteLine(new SignupViaConstructor(new Smtp()).Register("b@x.io"));
    }
}
```

```python
class Smtp:
    def send(self, to: str) -> str:
        return f"smtp -> {to}"


_registry: dict[str, object] = {}                        # a global registry: the anti-pattern


class SignupViaLocator:
    def register(self, email: str) -> str:
        return _registry["mailer"].send(email)           # the dependency is invisible


class SignupViaConstructor:
    def __init__(self, mailer) -> None:
        self._mailer = mailer                            # the dependency is explicit

    def register(self, email: str) -> str:
        return self._mailer.send(email)


service = SignupViaLocator()                             # constructs without complaint...
try:
    service.register("a@x.io")
except KeyError:
    print("locator: fails only at run time, deep inside the method")

_registry["mailer"] = Smtp()
print(service.register("a@x.io"))
try:
    SignupViaConstructor()                               # ...while the explicit one reports it immediately
except TypeError as e:
    print(f"constructor: {e}")
```

```text
locator: fails only at run time, deep inside the method
smtp -> a@x.io
smtp -> b@x.io
```

Python output:

```text
locator: fails only at run time, deep inside the method
smtp -> a@x.io
constructor: SignupViaConstructor.__init__() missing 1 required positional argument: 'mailer'
```

The class with a locator **is created without errors** and fails only at the call, deep inside the method; the signature does not show that it needs an `IMailer`. The class with a constructor reports the problem at once (in C# at compile time, in Python at creation). More in the anti-patterns module (planned in the track roadmap).

## Common beginner mistakes

- ❌ `new` of dependencies inside a business class → ✅ a constructor parameter.
- ❌ Calling `GetService` from business code or passing the container into classes → ✅ receive ready dependencies in the constructor.
- ❌ Registering a stateful service as a singleton without thread safety → ✅ choose the right lifetime.
- ❌ A constructor with seven parameters → ✅ split the class.
- ❌ Assembling the graph in several places → ✅ one composition root.

## Related materials

- Next: [advanced theory](advanced.en.md) — captive dependencies, cycles, several implementations
- Before: [01 · SOLID](../01-solid/basics.en.md), [03 · Creational patterns](../03-creational-patterns/basics.en.md)
- Next module: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md)
- In C#: [Dependency injection, configuration, logging](../../../csharp/modules/13-di-config-logging/basics.en.md)

## Sources

- [Dependency injection — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [Dependency injection guidelines — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Inversion of Control Containers and the Dependency Injection pattern (Fowler)](https://martinfowler.com/articles/injection.html)
