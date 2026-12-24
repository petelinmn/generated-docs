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
status: draft
updated: 2026-12-24
---

# Dependency injection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A class that itself creates `SmtpMailer()` and reads `datetime.now()` cannot be checked without real mail and a real clock and replacing a dependency requires editing the class. Dependency injection (DI) solves this: dependencies are passed from outside. The module analyzes constructor injection, the composition root, a container, service lifetimes and the service locator as an anti-pattern; the through scenario on an order service shows a test with substitutes, a simple container and the error of a "captive" dependency. It builds on the dependency inversion principle from [module 01](../01-solid/basics.en.md) and on the creational patterns from [module 03](../03-creational-patterns/basics.en.md): factories and the Singleton, which are replaced here by a container and a lifetime.

By the end of the module the reader can:

- pass dependencies through a constructor and replace them in a test;
- point to the composition root where the object graph is assembled;
- tell singleton from transient lifetime;
- recognize a service locator and explain its harm;
- find a captive dependency.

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

## An analogy: assembling a computer

A motherboard does not smelt a processor for itself but accepts any compatible one into a socket (constructor injection). The assembler who picks the parts and inserts them is the composition root. A warehouse that issues a new or an already known part on request is a container. If the board itself goes to the warehouse for a video card when it needs one, that is a service locator: from the look of the board one cannot tell what it needs.

```mermaid
flowchart TD
    R[composition root] --> C[container]
    C --> OS[OrderService]
    C --> CL[Clock: singleton]
    C --> M[Mailer: singleton]
    OS --> CL
    OS --> M
```

## A scenario: an order service and a container

`OrderService` receives `Clock` and `Mailer` in its constructor; in a test `FixedClock` and `FakeMailer` take their place. The class `Container` is a minimal container with two lifetimes: `singleton` creates an object once and `transient` on every request. `HiddenService` shows a locator and the last line shows a captive dependency. The script `di.py` uses only the standard library (Python 3.13):

```python
from abc import ABC, abstractmethod
from itertools import count

class Clock(ABC):
    @abstractmethod
    def now(self) -> str: ...
class SystemClock(Clock):
    def now(self): return "2026-01-01"
class FixedClock(Clock):
    def __init__(self, v): self.v = v
    def now(self): return self.v

class Mailer(ABC):
    @abstractmethod
    def send(self, to, text): ...
class FakeMailer(Mailer):
    def __init__(self): self.sent = []
    def send(self, to, text): self.sent.append((to, text))

# Constructor injection: dependencies are visible in the signature.
class OrderService:
    def __init__(self, clock: Clock, mailer: Mailer):
        self._clock, self._mailer = clock, mailer
    def place(self, user):
        self._mailer.send(user, f"order placed {self._clock.now()}")

mailer = FakeMailer()
OrderService(FixedClock("2030-05-05"), mailer).place("ann")
print("test with fakes:", mailer.sent)

# Composition root + a minimal container with lifetimes.
class Container:
    def __init__(self): self._reg = {}; self._singletons = {}
    def singleton(self, key, factory): self._reg[key] = ("singleton", factory)
    def transient(self, key, factory): self._reg[key] = ("transient", factory)
    def get(self, key):
        kind, factory = self._reg[key]
        if kind == "transient":
            return factory(self)
        if key not in self._singletons:
            self._singletons[key] = factory(self)
        return self._singletons[key]

ids = count(1)
class RequestContext:
    def __init__(self): self.id = next(ids)

c = Container()
c.singleton(Clock, lambda c: SystemClock())
c.singleton(Mailer, lambda c: FakeMailer())
c.transient(OrderService, lambda c: OrderService(c.get(Clock), c.get(Mailer)))
c.transient(RequestContext, lambda c: RequestContext())
a, b = c.get(OrderService), c.get(OrderService)
print("transient differs:", a is not b, "| singleton shared:", c.get(Mailer) is c.get(Mailer))
a.place("bob")
print("shared mailer saw:", c.get(Mailer).sent)
print("request ids:", c.get(RequestContext).id, c.get(RequestContext).id)

# Service locator: the dependency is hidden inside the method.
LOCATOR = {}
class HiddenService:
    def place(self, user):
        LOCATOR["mailer"].send(user, "hi")
try:
    HiddenService().place("eve")
except KeyError as e:
    print("locator fails late:", e)
try:
    OrderService()
except TypeError as e:
    print("constructor fails early:", str(e)[:60])

# Captive dependency: a singleton holding a per-request object.
c.singleton("report", lambda c: c.get(RequestContext))
print("captive ids:", c.get("report").id, c.get("report").id)
```

```text
test with fakes: [('ann', 'order placed 2030-05-05')]
transient differs: True | singleton shared: True
shared mailer saw: [('bob', 'order placed 2026-01-01')]
request ids: 1 2
locator fails late: 'mailer'
constructor fails early: OrderService.__init__() missing 2 required positional argume
captive ids: 3 3
```

### Walkthrough

- The test: the service got a fixed clock and a fake mailer so the result is deterministic (`order placed 2030-05-05`) and the letter is checked without a network. This is the gain of DI.
- The container and the composition root: all registrations are in one place, `OrderService` is transient (`transient differs: True`) and `Mailer` is a singleton (`singleton shared: True`) so a letter sent through the service is seen in the shared mailbox (`shared mailer saw`). Transient `RequestContext` got different numbers (`1 2`).
- The locator: `HiddenService()` is created without errors and fails only at the moment of the call (`locator fails late: 'mailer'`) while `OrderService()` without arguments is rejected at once (`constructor fails early`). The constructor shows what the class needs; with a locator the dependency is hidden in the method body.
- The captive dependency: `report` is registered as a singleton and holds a `RequestContext` designed for one request; both calls return the number `3 3`, i.e. a stale context lives for the whole run of the application. The rule: an object must not live longer than its dependencies.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| constructor injection | required dependencies | optional ones: a parameter with a default |
| a container | a large object graph | a small program: manual assembly in the root |
| a singleton | an expensive shared object without request state | the object keeps request data |
| a transient | a light object with its own state | expensive creation |
| a service locator | almost never (legacy code) | in all new classes: injection |

Comparison: manual assembly in the root is simpler than a container and suits small applications; ready containers (the built-in one in ASP.NET Core, `dependency-injector` and `punq` in Python) add scopes and graph validation. The factory pattern from [module 03](../03-creational-patterns/basics.en.md) is needed when an object is created during work and not at startup.

## Try it yourself

1. Register `Mailer` as `transient` and check `c.get(Mailer).sent` after `place`. What do you see?
2. Let `A` require `B` and `B` require `A` (both singletons). What happens on `get("A")`?
3. How can a test check that the letter was sent exactly once?

<details>
<summary>Answers</summary>

1. An empty list `[]`: the service got one mailer instance and you asked for another. State that must be shared cannot be transient.
2. `RecursionError`: a dependency cycle cannot be resolved. The way out is to extract the common part into a third class or pass an event instead of a reference.
3. Pass a `FakeMailer` and check `len(mailer.sent) == 1`: the fake implementation records the calls.

</details>

## Summary

- Dependencies are passed from outside, usually through a constructor.
- The object graph is assembled in one place — the composition root.
- A container manages lifetime: singleton and transient; an object must not outlive its dependencies.
- A service locator hides dependencies and brings the program down late.

**Next:** code can be assembled and substituted; how to know that it is time to change it and improve it safely is in the module [Code smells and refactoring](../08-code-smells-and-refactoring/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — captive dependencies, cycles, several implementations
- Before: [01 · SOLID](../01-solid/basics.en.md), [03 · Creational patterns](../03-creational-patterns/basics.en.md)
- Next module: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md)
- In C#: [Dependency injection, configuration, logging](../../../csharp/modules/13-di-config-logging/basics.en.md)

## Sources

- [Dependency injection — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [Dependency injection guidelines — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Inversion of Control Containers and the Dependency Injection pattern (Fowler)](https://martinfowler.com/articles/injection.html)
