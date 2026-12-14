---
title: "Integration testing: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Integration testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Replacing services

In the factory, registrations made after the application's override its own:

```csharp
public class ShopFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(new FixedClock(new DateTime(2030, 1, 1)));
        });
    }
}
```

The principle is that of the ordinary container: the last registration wins.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.TestHost@11.0.1
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseTestServer();
builder.Services.AddSingleton<IClock, RealClock>();
// What ConfigureTestServices does: registrations added after the application's own.
builder.Services.RemoveAll<IClock>();
builder.Services.AddSingleton<IClock>(new FixedClock(2030));

var app = builder.Build();
app.MapGet("/year", (IClock clock) => clock.Year);
await app.StartAsync();
Console.WriteLine(await app.GetTestClient().GetStringAsync("/year"));
await app.StopAsync();

interface IClock { int Year { get; } }
class RealClock : IClock { public int Year => DateTime.UtcNow.Year; }
class FixedClock(int year) : IClock { public int Year => year; }
```

```text
2030
```

## Authentication in tests

You add a test scheme whose handler takes the user from a header or from factory settings and make it the default, as in the examples of [module 10](../10-authorization/basics.en.md). Such a scheme lives only in the test project.

## The database

The EF Core InMemory provider does not behave like a real database: there are no constraints and transactions. A real DBMS in a container (Testcontainers) with a data reset between tests is more reliable.

## Best practices

- One factory per class (`IClassFixture`), its own data for each test.
- `TimeProvider` instead of `DateTime.UtcNow`, then time can be substituted (`FakeTimeProvider`).
- Check refusals too: `401`, `403`, `400`.

## Common mistakes

- ❌ Forgetting that the client follows redirects by default: the test sees `200` of the sign-in page. Turn `AllowAutoRedirect` off.
- ❌ `Task.Delay` while waiting for background work.

## Related materials

- [TimeProvider and testability](../../../csharp/modules/17-testing-integration/overview.en.md)

## Sources

- [ASP.NET Core: Customize WebApplicationFactory](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-11.0#customize-webapplicationfactory)
- [Testcontainers for .NET](https://dotnet.testcontainers.org/)
