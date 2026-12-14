---
title: "Integration testing: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Integration testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The factory finds the application's entry point, intercepts the host building, replaces Kestrel with `TestServer` and applies the test settings. The `HttpClient` gets a handler that calls the pipeline directly.

```mermaid
flowchart LR
    T[Test] --> C[HttpClient] --> H[TestServer handler] --> P[Real middleware pipeline] --> E[Endpoints]
```

## Reference

| What | How |
|---|---|
| environment | `UseEnvironment` |
| settings | `UseSetting`, `ConfigureAppConfiguration` |
| services | `ConfigureTestServices` |
| client | `CreateClient(new WebApplicationFactoryClientOptions { … })` |
| application services | `factory.Services.CreateScope()` |
| a real port (for a browser) | `UseKestrel` on the factory, .NET 10+ |

## Gotchas

### The test client defaults differ from real ones

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.TestHost@11.0.1
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseTestServer();
var app = builder.Build();
app.MapGet("/who", (HttpContext c) => $"scheme={c.Request.Scheme} ip={c.Connection.RemoteIpAddress?.ToString() ?? "null"} protocol={c.Request.Protocol}");
await app.StartAsync();
Console.WriteLine(await app.GetTestClient().GetStringAsync("/who"));
await app.StopAsync();
```

```text
scheme=http ip=null protocol=HTTP/1.1
```

There is no TCP and no client address. Logic that depends on the IP, TLS or protocol is not checked by such a test.

### Settings read too early

If the application reads `builder.Configuration["X"]` before the host is built, values added by the test through `ConfigureAppConfiguration` will not get there. Use `UseSetting` or read settings through options.

## Trade-offs and alternatives

- In memory is fast; a real port is needed for browser tests (Playwright).
- Substitutes make a test stable but move it away from reality.
- Aspire brings up a whole distributed application for end-to-end tests.

## Interview questions

**1. How does an integration test differ from a unit test?**

<details><summary>Answer</summary>

It checks components working together.

</details>

**2. What does `WebApplicationFactory` do?**

<details><summary>Answer</summary>

Brings up the application with a test server and gives a client.

</details>

**3. Is a port opened?**

<details><summary>Answer</summary>

Not by default.

</details>

**4. How do you replace a service?**

<details><summary>Answer</summary>

`ConfigureTestServices`.

</details>

**5. Why is the InMemory provider bad?**

<details><summary>Answer</summary>

It does not enforce relational constraints and transactions.

</details>

**6. How do you test protected endpoints?**

<details><summary>Answer</summary>

With a test authentication scheme.

</details>

**7. How do you make time deterministic?**

<details><summary>Answer</summary>

`TimeProvider`.

</details>

**8. Why isolate data?**

<details><summary>Answer</summary>

So that test order does not affect the result.

</details>

**9. Why did the test get `200` instead of `401`?**

<details><summary>Answer</summary>

The client followed a redirect to the sign-in page.

</details>

**10. What will `TestServer` not check?**

<details><summary>Answer</summary>

The network, TLS, the behaviour of Kestrel and proxies.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| bring up the application | `WebApplicationFactory<Program>` |
| substitution | `ConfigureTestServices` |
| a user | a test scheme |
| a database | a container |

## Related materials

- [10 · Authorization](../10-authorization/overview.en.md)

## Sources

- [.NET: WebApplicationFactory API](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.testing.webapplicationfactory-1?view=aspnetcore-11.0)
