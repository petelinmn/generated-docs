---
title: "OpenAPI and versioning: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI and versioning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The document is built on request from `ApiExplorer`: endpoint descriptions, metadata and type schemas via `System.Text.Json`. That is why JSON settings (names, enums) show up in the schemas. The document can also be generated at build time with the `Microsoft.Extensions.ApiDescription.Server` package.

```mermaid
flowchart LR
    E[Endpoints + metadata] --> X[ApiExplorer] --> S[JSON schemas] --> T[Transformers] --> D[Document]
```

## Reference

| Method or attribute | What it sets |
|---|---|
| `WithName` / `[EndpointName]` | `operationId` |
| `WithSummary`, `WithDescription` | texts |
| `WithTags` | grouping |
| `Produces<T>`, `ProducesProblem` | responses |
| `ExcludeFromDescription` | hide |
| `WithGroupName` | which document |

### What is new in .NET 11

- The default document version is 3.2; to get 3.1 back use `options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1`.
- The HTTP QUERY method, `SseItem<T>` streams, union types (`anyOf`), files as `string`/`binary`.
- `[Obsolete]` marks an operation as `deprecated`.

## Gotchas

### A deprecated and a hidden operation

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

app.MapGet("/old", [Obsolete] () => "old");
app.MapGet("/hidden", () => "hidden").ExcludeFromDescription();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
var paths = doc.GetProperty("paths");
Console.WriteLine(string.Join(",", paths.EnumerateObject().Select(p => p.Name)));
Console.WriteLine(paths.GetProperty("/old").GetProperty("get").TryGetProperty("deprecated", out var d) && d.GetBoolean());
Console.WriteLine(await http.GetStringAsync("/hidden"));
await app.StopAsync();
```

```text
/old
True
hidden
```

An endpoint hidden from the description keeps working: this is not protection.

## Trade-offs and alternatives

- Code-first is fast, contract-first (the document first) is better for agreement between teams.
- A version in the path is visible and cacheable, in a header it does not change addresses.
- gRPC and GraphQL solve contract evolution differently.

## Interview questions

**1. What is OpenAPI?**

<details><summary>Answer</summary>

A machine-readable description of an HTTP API.

</details>

**2. Are OpenAPI and Swagger UI the same?**

<details><summary>Answer</summary>

No: the first is a format, the second a viewer.

</details>

**3. Which changes break a contract?**

<details><summary>Answer</summary>

Removal, renaming, new required input, a change of type.

</details>

**4. Ways to specify a version?**

<details><summary>Answer</summary>

Path, query string, header, media type.

</details>

**5. How do you improve the description of responses?**

<details><summary>Answer</summary>

`TypedResults` or `Produces`.

</details>

**6. Does `ExcludeFromDescription` protect?**

<details><summary>Answer</summary>

No.

</details>

**7. What is a document transformer?**

<details><summary>Answer</summary>

Code that changes the generated document.

</details>

**8. How do you catch incompatible changes?**

<details><summary>Answer</summary>

Compare documents in CI, contract tests.

</details>

**9. What is the default OpenAPI version in .NET 11?**

<details><summary>Answer</summary>

3.2.

</details>

**10. How do you get the document at build time?**

<details><summary>Answer</summary>

The `Microsoft.Extensions.ApiDescription.Server` package.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| turn on | `AddOpenApi` + `MapOpenApi` |
| several documents | `AddOpenApi("v2")` + `WithGroupName("v2")` |
| a global change | a transformer |
| versions | groups or `Asp.Versioning` |

## Related materials

- [05 · Controllers and MVC](../05-controllers-and-mvc/overview.en.md)

## Sources

- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
