---
title: "OpenAPI and versioning: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI and versioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Minimal APIs](../04-minimal-apis/basics.en.md) · **Time:** ~1 h

## Why you need this

A consumer of an API needs to know what to send and what will come back. A description built from the code does not diverge from it.

## A document from the code

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@11.0.1
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOpenApi();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapOpenApi();

app.MapGet("/todos/{id:int}", (int id) => new Todo(id, "learn")).WithName("GetTodo").WithSummary("Returns one todo").WithTags("Todos");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
Console.WriteLine(doc.GetProperty("openapi"));
var operation = doc.GetProperty("paths").GetProperty("/todos/{id}").GetProperty("get");
Console.WriteLine(operation.GetProperty("operationId"));
Console.WriteLine(operation.GetProperty("summary"));
Console.WriteLine(string.Join(",", doc.GetProperty("components").GetProperty("schemas").EnumerateObject().Select(p => p.Name)));
await app.StopAsync();

record Todo(int Id, string Title);
```

```text
3.2.0
GetTodo
Returns one todo
Todo
```

The `Microsoft.AspNetCore.OpenApi` package serves only JSON (or YAML). Viewers such as Scalar or Swagger UI are added with separate packages.

## Beginner mistakes

- ❌ Opening `/openapi` to everyone in production without deciding to.
- ❌ Returning `object` or an untyped `Results` → an empty description.

## Related materials

- [TypedResults](../04-minimal-apis/advanced.en.md)

## Sources

- [ASP.NET Core: OpenAPI support](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-11.0)
- [ASP.NET Core: Include OpenAPI metadata](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/include-metadata?view=aspnetcore-11.0)
