---
title: "Integration testing: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Integration testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [testing in C#](../../../csharp/modules/17-testing-integration/basics.en.md) · **Time:** ~1 h

## Why you need this

A unit test of a handler will not see that a route is mistyped, a filter is not attached or the JSON is named differently.

## The test server

`WebApplicationFactory` from the `Microsoft.AspNetCore.Mvc.Testing` package is used in a test project that references the application. Below is the same mechanism in one file: `TestServer` from the `Microsoft.AspNetCore.TestHost` package.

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
app.MapGet("/todos/{id:int}", (int id) => id == 1 ? Results.Ok(new { id, title = "learn" }) : Results.NotFound());
await app.StartAsync();

var client = app.GetTestClient();
Console.WriteLine(client.BaseAddress);
Console.WriteLine(await client.GetStringAsync("/todos/1"));
Console.WriteLine((int)(await client.GetAsync("/todos/2")).StatusCode);
await app.StopAsync();
```

```text
http://localhost/
{"id":1,"title":"learn"}
404
```

No port is opened: requests are passed inside the process.

## The test project

```bash
dotnet new install xunit.v3.templates
dotnet new xunit3 -o Tests
dotnet add Tests package Microsoft.AspNetCore.Mvc.Testing
dotnet add Tests reference App
dotnet test
```

To run with `dotnet test` on .NET 10+ set `"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json`. The application's `Program` must be visible to the tests. With top-level statements in .NET 10+ the `Program` class is already public; earlier versions added `public partial class Program;`.

## Beginner mistakes

- ❌ Tests call external services.
- ❌ Checking only the status code, not the body.
- ❌ Shared mutable state between tests.

## Related materials

- [Integration testing in C#](../../../csharp/modules/17-testing-integration/advanced.en.md)

## Sources

- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-11.0)
