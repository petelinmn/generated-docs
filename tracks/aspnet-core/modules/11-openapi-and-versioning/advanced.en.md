---
title: "OpenAPI and versioning: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI and versioning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Responses and transformers

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@11.0.1
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer((document, context, ct) =>
{
    document.Info.Title = "Shop API";
    return Task.CompletedTask;
}));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapOpenApi();

app.MapGet("/todos/{id:int}", Results<Ok<string>, NotFound> (int id) => id == 1 ? TypedResults.Ok("learn") : TypedResults.NotFound());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
Console.WriteLine(doc.GetProperty("info").GetProperty("title"));
var responses = doc.GetProperty("paths").GetProperty("/todos/{id}").GetProperty("get").GetProperty("responses");
Console.WriteLine(string.Join(",", responses.EnumerateObject().Select(p => p.Name)));
await app.StopAsync();
```

```text
Shop API
200,404
```

There are transformers for the document, an operation and a schema: with them you add a security scheme, common responses, examples.

## API versions

A simple way without packages is route groups:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var v1 = app.MapGroup("/v1");
var v2 = app.MapGroup("/v2");
v1.MapGet("/user", () => new { Name = "Ann Lee" });
v2.MapGet("/user", () => new { FirstName = "Ann", LastName = "Lee" });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/v1/user"));
Console.WriteLine(await http.GetStringAsync("/v2/user"));
await app.StopAsync();
```

```text
{"name":"Ann Lee"}
{"firstName":"Ann","lastName":"Lee"}
```

The `Asp.Versioning.*` packages add choosing a version by header or query string, announcing deprecated versions and a separate document per version.

## What breaks clients

| Safe | Breaks |
|---|---|
| a new optional field in a response | removing or renaming a field |
| a new endpoint | a new required field in a request |
| a new optional parameter | changing a type or meaning |

## Best practices

- Build the document in CI and compare it with the previous one.
- Separate contracts for versions, shared business logic.
- Announce when an old version will be removed.

## Common mistakes

- ❌ Copying the whole application for a new version.
- ❌ A new enum value without checking how clients will take it.

## Related materials

- [13 · HTTP clients](../13-http-clients/overview.en.md)

## Sources

- [ASP.NET Core: Customize OpenAPI documents](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi?view=aspnetcore-11.0)
- [dotnet/aspnet-api-versioning](https://github.com/dotnet/aspnet-api-versioning)
