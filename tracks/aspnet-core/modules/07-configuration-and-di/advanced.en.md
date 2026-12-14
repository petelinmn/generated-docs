---
title: "Configuration, DI and options on the web: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Configuration, DI and options on the web: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Checking settings at startup

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOptions<ShopOptions>().BindConfiguration("Shop").ValidateDataAnnotations().ValidateOnStart();
var app = builder.Build();

try
{
    await app.StartAsync();
}
catch (Microsoft.Extensions.Options.OptionsValidationException e)
{
    Console.WriteLine(e.Failures.First());
}

class ShopOptions { [Required] public string Name { get; set; } = ""; }
```

```text
DataAnnotation validation failed for 'ShopOptions' members: 'Name' with the error: 'The Name field is required.'.
```

## Three options interfaces

| Interface | Lifetime | Sees changes |
|---|---|---|
| `IOptions<T>` | singleton | no |
| `IOptionsSnapshot<T>` | scoped | on every request |
| `IOptionsMonitor<T>` | singleton | immediately, has `OnChange` |

## Keyed services

Several implementations of one interface are told apart by a key:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddKeyedSingleton<INotifier, Email>("email");
builder.Services.AddKeyedSingleton<INotifier, Sms>("sms");
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/email", ([FromKeyedServices("email")] INotifier n) => n.Send());
app.MapGet("/sms", ([FromKeyedServices("sms")] INotifier n) => n.Send());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/email"));
Console.WriteLine(await http.GetStringAsync("/sms"));
await app.StopAsync();

interface INotifier { string Send(); }
class Email : INotifier { public string Send() => "by email"; }
class Sms : INotifier { public string Send() => "by sms"; }
```

```text
by email
by sms
```

## A scope outside a request

A background task or startup code has no request: `await using var scope = app.Services.CreateAsyncScope();`, then `scope.ServiceProvider.GetRequiredService<T>()`.

## Best practices

- The registrations of one feature go into an `AddOrders()` extension method.
- Dependencies in a constructor or parameters, without a service locator.
- Pass the current user explicitly, not through static fields.

## Common mistakes

- ❌ `IHttpContextAccessor` in business logic → ✅ pass the needed values.
- ❌ Using `HttpContext` after the response → ✅ copy the data beforehand.
- ❌ Parallel queries through one `DbContext` → ✅ one at a time or a factory.

## Related materials

- [14 · Background services](../14-background-services/overview.en.md)

## Sources

- [ASP.NET Core: Options pattern](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-11.0)
- [.NET: Keyed services](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview#keyed-services)
