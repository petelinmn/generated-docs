---
title: "Error handling: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Error handling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [middleware pipeline](../02-middleware/basics.en.md) · **Time:** ~1 h

## Why you need this

Without exception handling the client gets an empty `500`, and in Development a page with a stack trace. In production you need one safe response.

## The exception handler

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/fail", string () => throw new InvalidOperationException("secret connection string"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/fail");
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine($"{(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType}");
Console.WriteLine(problem.GetProperty("title"));
Console.WriteLine(problem.ToString().Contains("secret"));
await app.StopAsync();
```

```text
500 application/problem+json
Internal Server Error
False
```

The client sees a general title without the text of the exception.

## Empty responses with an error status

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseStatusCodePages();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/missing");
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine($"{(int)r.StatusCode} {problem.GetProperty("title")}");
await app.StopAsync();
```

```text
404 Not Found
```

## Expected outcomes

Return "not found" or "already exists" explicitly: `Results.NotFound()`, `Results.Conflict()`. Leave exceptions for the unexpected.

## Beginner mistakes

- ❌ `catch (Exception e) { return Results.Ok(e.Message); }` → ✅ the right status and a neutral text.
- ❌ A stack trace in a production response → ✅ into the log.
- ❌ `catch` without logging → ✅ let the exception reach the handler.

## Related materials

- [Logs and errors](../../../application-security/modules/13-logging-and-errors/basics.en.md)

## Sources

- [ASP.NET Core: Handle errors](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0)
- [ASP.NET Core: Handle errors in APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-11.0)
