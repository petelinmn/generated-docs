---
title: "Binding and validation: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Binding and validation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Minimal APIs](../04-minimal-apis/basics.en.md) · **Time:** ~1 h

## Why you need this

Data comes from anyone. Without a check a wrong value reaches the database and breaks it or the logic.

## Validation in Minimal APIs

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/users", (NewUser user) => $"ok {user.Name}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var user in new object[] { new { name = "Ann", age = 30 }, new { name = "", age = 200 } })
{
    var r = await http.PostAsJsonAsync("/users", user);
    Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();

public record NewUser([Required] string Name, [Range(1, 150)] int Age);
```

```text
200 ok Ann
400 {"title":"One or more validation errors occurred.","status":400,"errors":{"Name":["The Name field is required."],"Age":["The field Age must be between 1 and 150."]}}
```

The handler is not called for invalid data. Attributes also work on simple parameters: `([Range(1, 100)] int size)`.

## The main attributes

| Attribute | Checks |
|---|---|
| `[Required]` | there is a value and a string is not empty |
| `[Range(a, b)]` | range |
| `[StringLength]`, `[MinLength]`, `[MaxLength]` | length |
| `[EmailAddress]`, `[Url]` | format |
| `[RegularExpression]` | pattern |
| `[Compare]` | equality of two properties |

## Beginner mistakes

- ❌ Attributes without `AddValidation()` in Minimal APIs → they are ignored.
- ❌ Checking only in the browser → ✅ always on the server.
- ❌ Accepting a database entity → ✅ a separate request model.

## Related materials

- [Parameter binding](../04-minimal-apis/basics.en.md)

## Sources

- [ASP.NET Core: Validation in Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-11.0#validation-support-in-minimal-apis)
- [.NET: System.ComponentModel.DataAnnotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations?view=net-11.0)
