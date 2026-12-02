---
title: "Dependency injection: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Dependency injection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory.

## Reference

### Terms and concepts

| Concept | Essence |
|---|---|
| DIP | a principle: depend on abstractions |
| IoC | inversion of the flow of control: the framework calls your code |
| DI | a technique of passing dependencies from outside |
| Composition root | the single place that assembles the graph |
| Container | automation of graph assembly and lifetime management |
| Service locator | a global registry from which a class takes dependencies itself |
| Pure DI | manual assembly without a container |

### Lifetimes (Microsoft.Extensions.DependencyInjection)

| Registration method | Lifetime | Creation |
|---|---|---|
| `AddSingleton` | one per container | on the first request (or a supplied instance) |
| `AddScoped` | one per scope | on the first request in the scope |
| `AddTransient` | a new one on every request | on every request |
| `AddKeyed...` | as the ordinary ones, plus a key | `GetRequiredKeyedService(key)` |
| `TryAdd...` | does not add if the type exists | — |

### Dependency rules by lifetime

| Consumer \ dependency | Singleton | Scoped | Transient |
|---|---|---|---|
| Singleton | yes | **no** (capture) | yes (but lives as a singleton) |
| Scoped | yes | yes | yes |
| Transient | yes | yes (in a scope) | yes |

### Idioms: C# and Python

| What | C# | Python |
|---|---|---|
| Injection | constructor parameters, `IServiceProvider` in the root | parameters, `functools.partial` |
| Container | `ServiceCollection`, `BuildServiceProvider` | your own or a third-party library |
| Substitution in a test | register a stub or use the constructor | pass a stub |

## Internals

- **The container builds the graph from constructors:** it picks a constructor whose parameters it can resolve and creates the dependencies recursively.
- **A scope (`IServiceScope`) owns scoped services and calls `Dispose` on disposable services the container created.**
- **Validation (`ValidateScopes`, `ValidateOnBuild`) walks the registered graph and finds captures and unresolvable dependencies before the first request** (verified).
- **A cycle is detected at resolution:** the container tracks the chain and throws `InvalidOperationException` (verified).
- **Several registrations of one type are kept as a list:** a single request takes the last, `IEnumerable<T>` takes all (verified).

## Gotchas

### 1. A singleton captures a scoped service

Without `ValidateScopes` there is no error: a "per request" object quietly lives forever (verified in the [advanced theory](advanced.en.md#captive-dependencies)).

### 2. The locator is invisible to the compiler

A class with a locator is created without errors and fails later (verified: `KeyNotFoundException` in C#, `KeyError` in Python). An explicit constructor reports the problem at once.

### 3. The last registration wins

If you register `Email` and then `Sms` for one interface, a request for one implementation returns `Sms` (verified). The order of registrations becomes part of the contract: it breaks unnoticed when lines are moved.

### 4. `TryAdd` silently does nothing

A registration through `TryAddSingleton` does not replace an existing one: `Push` in the example did not become the default implementation (verified).

### 5. Transients with disposable resources

The container calls `Dispose` on the disposable services it created only when the scope or the container is destroyed: many transient `IDisposable` services created in the root scope accumulate until the application ends.

## Trade-offs and alternatives

- **A container against manual assembly:** a container saves code in large graphs but hides the creation order and moves errors to startup.
- **A constructor against a property:** a constructor makes a dependency required, a property optional; prefer the constructor.
- **DI against a locator:** a locator is shorter but hides dependencies and gets in the way of tests.
- **An interface for every class:** not needed. An interface is justified at boundaries and where there is a second implementation or a stub.
- **Python: a container against functions:** functions and closures often replace a whole layer of registrations.

## Interview questions

<details><summary>1. What is dependency injection?</summary>

A technique in which an object receives dependencies from outside (most often through the constructor) rather than creating them itself.

→ [Basics](basics.en.md#why-dependency-injection-exists)

</details>

<details><summary>2. How does DI differ from IoC and DIP?</summary>

DIP is a principle (depend on abstractions); IoC is a general idea (the flow of control belongs to the framework); DI is a concrete technique of passing dependencies from outside.

→ [Basics](basics.en.md#why-dependency-injection-exists)

</details>

<details><summary>3. What is the composition root?</summary>

The single place at the entry of the application where concrete classes are chosen and the object graph is assembled.

→ [Basics](basics.en.md#the-composition-root)

</details>

<details><summary>4. Which lifetimes exist in .NET and how do they differ?</summary>

Singleton — one per application, Scoped — one per scope (request), Transient — a new one on every request.

→ [Basics](basics.en.md#service-lifetimes)

</details>

<details><summary>5. Gotcha: what is a captive dependency?</summary>

A singleton that received a scoped service holds it longer than intended. Found by scope validation.

→ [Advanced theory](advanced.en.md#captive-dependencies)

</details>

<details><summary>6. Why is a service locator called an anti-pattern?</summary>

It hides dependencies (they are not in the signature), moves errors to run time and complicates tests.

→ [Basics](basics.en.md#the-service-locator--an-anti-pattern)

</details>

<details><summary>7. What to do about a circular dependency?</summary>

Revisit the design: extract the common part into a third class, replace a link with an event or pass the dependency to a method. Lazy injection hides the problem.

→ [Advanced theory](advanced.en.md#circular-dependencies)

</details>

<details><summary>8. Which implementation does the container return when several are registered for one interface?</summary>

A single request — the last; `GetServices`/`IEnumerable<T>` — all in registration order.

→ [Advanced theory](advanced.en.md#several-implementations-of-one-service)

</details>

<details><summary>9. Gotcha: will `TryAddSingleton` replace an existing registration?</summary>

No, it does nothing if the type is already registered.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What do too many constructor parameters mean?</summary>

The class probably violates SRP: it does too much and should be split.

→ [Advanced theory](advanced.en.md#best-practices)

</details>

<details><summary>11. Is a DI container needed in Python?</summary>

Usually not: constructor and function parameters, `functools.partial` and `Protocol` are enough.

→ [Advanced theory](advanced.en.md#di-in-python)

</details>

<details><summary>12. Gotcha: is an interface needed for every class for the sake of DI?</summary>

No. An interface is justified at boundaries and where there are several implementations or a stub.

→ [Expert theory](expert.en.md#trade-offs-and-alternatives)

</details>

## Cheat sheet

| Topic | In one phrase |
|---|---|
| DI | dependencies come from outside |
| Composition root | one place of assembly |
| Singleton/Scoped/Transient | one for all / per scope / new every time |
| Capture | a singleton must not hold a scoped service |
| Locator | an anti-pattern: dependencies are invisible |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md)
- In C#: [Dependency injection, configuration, logging](../../../csharp/modules/13-di-config-logging/expert.en.md)

## Sources

- [Dependency injection — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [Service lifetimes — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Dependency injection guidelines — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
