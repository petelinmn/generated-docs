---
title: "Configuration, DI and options on the web: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Configuration, DI and options on the web: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The host builds one root provider. Before the pipeline a request scope is created, after the response it is disposed: `Dispose` is called on all scoped and transient objects created in it that implement `IDisposable`. In Development scope validation is on: you cannot resolve a scoped service from the root.

```mermaid
flowchart TD
    Root[Root provider: singletons] --> S1[Request scope 1] & S2[Request scope 2]
    S1 --> A[Scoped A]
    S2 --> B[Scoped B]
```

## Reference

| What | By default |
|---|---|
| `ValidateScopes`, `ValidateOnBuild` | only in Development |
| order of sources | appsettings → appsettings.{env} → user secrets (Development) → environment variables → arguments |
| several registrations | `GetService<T>` gives the last one, `IEnumerable<T>` all of them |
| `TryAdd*` | does not replace an existing one |

Conventional middleware is created once: scoped services are passed to `InvokeAsync`, not to the constructor.

## Gotchas

### Captive dependency

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Host.UseDefaultServiceProvider(o => o.ValidateScopes = false);
builder.Services.AddScoped<PerRequest>();
builder.Services.AddSingleton<Holder>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Holder holder, PerRequest current) => $"held={holder.Inner.Id} current={current.Id}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class PerRequest { private static int next; public int Id { get; } = Interlocked.Increment(ref next); }
class Holder(PerRequest inner) { public PerRequest Inner => inner; }
```

```text
held=1 current=2
held=1 current=3
```

The singleton has held the first instance forever. With `ValidateScopes = true` (as in Development) this is an error at build time or at the first resolution, not a silent bug.

### Who disposes the object

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<Resource>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Resource r) => "used");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/");
await Task.Delay(100);
Console.WriteLine("after request");
await app.StopAsync();

class Resource : IDisposable { public void Dispose() => Console.WriteLine("disposed"); }
```

```text
disposed
after request
```

The container disposes what it created itself. You do not have to call `Dispose` on a service you received. An instance passed to `AddSingleton(instance)` is not disposed by the container.

## Trade-offs and alternatives

- The built-in container is simple and fast; third-party ones are needed for decorators and interception.
- `IOptions` versus a plain settings object: a plain object is simpler in tests, options give validation and reload.
- For secrets in production use a secret store, not files.

## Interview questions

**1. The three lifetimes?**

<details><summary>Answer</summary>

Singleton, scoped, transient.

</details>

**2. What is a scope in a web application?**

<details><summary>Answer</summary>

The area of one request.

</details>

**3. What is a captive dependency?**

<details><summary>Answer</summary>

A long-lived service holds a short-lived one.

</details>

**4. How do you use a scoped service in middleware?**

<details><summary>Answer</summary>

As a parameter of `InvokeAsync`.

</details>

**5. `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`?**

<details><summary>Answer</summary>

A constant value, a value per request, a value with notifications.

</details>

**6. Why `ValidateOnStart`?**

<details><summary>Answer</summary>

To learn about wrong settings at startup.

</details>

**7. What happens with two registrations of an interface?**

<details><summary>Answer</summary>

A single resolution gives the last one, enumeration gives both.

</details>

**8. Why is a service locator bad?**

<details><summary>Answer</summary>

The dependencies are hidden and testing is harder.

</details>

**9. How do you get a `DbContext` in the background?**

<details><summary>Answer</summary>

Create a scope or use a factory.

</details>

**10. How do you set `Shop:Name` with an environment variable?**

<details><summary>Answer</summary>

`Shop__Name`.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| validated settings | `AddOptions<T>().BindConfiguration().ValidateOnStart()` |
| choosing an implementation | keyed services |
| outside a request | `CreateAsyncScope` |
| reload | `IOptionsMonitor<T>` |

## Related materials

- [15 · Integration testing](../15-integration-testing/overview.en.md)

## Sources

- [.NET: Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [.NET: Options pattern](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)
