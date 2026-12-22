---
title: "DI, Options and Configuration catalog"
lang: en
track: csharp
kind: module
doc: overview
slug: 13a-di-options-configuration-catalog
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [dependency-injection, service-lifetime, service-provider, keyed-services, disposal, configuration, configuration-providers, options-pattern, options-validation, change-token, generic-host]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# DI, Options and Configuration catalog

🌐 [Русский](overview.ru.md) · **English**

## In short

Three mechanisms every .NET application rests on: the dependency injection container, configuration from layers of sources, and the Options pattern, which turns settings into validated typed objects. This module is a reference for all their capabilities: registrations and lifetimes, keyed services, decorators and factories, configuration sources and binding, `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`, every way to validate, reload, source generators, internals and cost. The introductory explanation is in [module 13](../13-di-config-logging/overview.en.md), and logging stays there.

## Key ideas

- Lifetimes are `Singleton`, `Scoped`, `Transient`; a singleton must not receive a scoped service.
- For one interface a single request gets the last registration, `IEnumerable<T>` gets all of them.
- The `ValidateScopes` and `ValidateOnBuild` checks are enabled only in `Development`.
- Configuration is flat strings with `:` keys; the last source wins, and lists are appended to when binding.
- `IOptions` does not change, `IOptionsSnapshot` is recomputed in every scope, `IOptionsMonitor` notifies of changes.
- `ValidateOnStart` brings the application down at startup, not on the first request; asynchronous validation (.NET 11) works only this way.
- Resolving services costs tens of nanoseconds, configuration binding costs microseconds; the binding generator speeds it up several times.

## Minimal example

```csharp
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOptions<MailOptions>()
    .BindConfiguration("Mail")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton<IMailSender, SmtpSender>();
using var host = builder.Build();
await host.RunAsync();

sealed class SmtpSender(IOptions<MailOptions> options) : IMailSender { /* uses options.Value */ }
```

## When to use it and when not

- ✅ Choosing a lifetime and an Options interface, analyzing resolution errors, validating settings, a custom configuration source, review and interviews.
- ❌ First encounter with DI — start with [module 13](../13-di-config-logging/basics.en.md). ASP.NET Core per-request setup — [ASP.NET Core 07](../../../aspnet-core/modules/07-configuration-and-di/overview.en.md). Secrets in production — [application-security 09](../../../application-security/modules/09-secrets-and-configuration/overview.en.md).

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tools map, registrations, lifetimes, `TryAdd`, open generics, configuration sources, binding, Options |
| [2. Advanced](advanced.en.md) | constructor selection, `ActivatorUtilities`, captive dependencies, disposal, keyed services, decorators, configuration order, validation and async validation, reload, host |
| [3. Expert](expert.en.md) | resolution and Options internals, a custom provider, host sources, generators, measurements, reference, gotchas, code review, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md): `Decorate`, assembly scanning, a router, a custom provider, cross-field validation, `OnChange` without repeats |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Registration.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [13 · DI, configuration, logging](../13-di-config-logging/overview.en.md)
- Nearby: [ASP.NET Core 07 · Configuration and DI](../../../aspnet-core/modules/07-configuration-and-di/overview.en.md), [ASP.NET Core 14 · Background services](../../../aspnet-core/modules/14-background-services/overview.en.md), [20 · Reflection and source generators](../20-reflection-and-source-generators/overview.en.md)
- Next: [21 · Architecture](../21-architecture/overview.en.md), [16 · Unit testing](../16-testing-unit/overview.en.md)
- Counterpart: [Angular 05 · Dependency injection](../../../angular/modules/05-dependency-injection/overview.en.md)
