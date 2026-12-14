---
title: "Binding and validation: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Binding and validation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Object-level rules

`IValidatableObject` checks relations between fields:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/periods", (Period p) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var period in new[] { new { from = 1, to = 5 }, new { from = 5, to = 1 } })
{
    var r = await http.PostAsJsonAsync("/periods", period);
    Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();

public record Period(int From, int To) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (From > To) yield return new ValidationResult("From must not exceed To", [nameof(From)]);
    }
}
```

```text
200 ok
400 {"title":"One or more validation errors occurred.","status":400,"errors":{"From":["From must not exceed To"]}}
```

## Asynchronous checks (.NET 11)

A check that needs a database or another service is described with `AsyncValidationAttribute` or `IAsyncValidatableObject`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/names", (Signup s) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var name in new[] { "bob", "admin" })
{
    var r = await http.PostAsJsonAsync("/names", new { name });
    Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();

public record Signup([UniqueName] string Name);

public class UniqueNameAttribute : AsyncValidationAttribute
{
    // The synchronous path is abstract in the base class and must be overridden too.
    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        throw new NotSupportedException("Use asynchronous validation");

    protected override async Task<ValidationResult?> IsValidAsync(object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        await Task.Delay(10, cancellationToken); // stands for a database query
        return value is "admin" ? new ValidationResult("Name is taken", [context.MemberName!]) : ValidationResult.Success;
    }
}
```

```text
200 ok
400 {"title":"One or more validation errors occurred.","status":400,"errors":{"Name":["Name is taken"]}}
```

The synchronous `IsValid` of the base class is abstract, so it has to be overridden too. Such a check does not replace a unique index: between the check and the insert another request can take the name.

## ProblemDetails

This is the standard error format (RFC 9457): `type`, `title`, `status`, `detail`, `instance` and extensions. To return it by hand: `TypedResults.ValidationProblem(errors)` or `TypedResults.Problem(...)`.

## Best practices

- One error format across the whole API.
- Limit string lengths and collection sizes.
- Separate models for creating and for changing.

## Common mistakes

- ❌ A uniqueness check without a constraint in the database → ✅ both.
- ❌ The text of an internal exception in the response → ✅ a neutral message.
- ❌ Binding `IsAdmin` from the body ([mass assignment](../../../application-security/overview.en.md)) → ✅ do not include it in the model.

## Related materials

- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)
- [08 · Error handling](../08-error-handling/overview.en.md)

## Sources

- [ASP.NET Core: Handle errors in APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
