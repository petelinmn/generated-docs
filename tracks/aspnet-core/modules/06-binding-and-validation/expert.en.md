---
title: "Binding and validation: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Binding and validation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`AddValidation()` registers an endpoint filter. A source generator finds the parameter types at compile time and builds descriptions of their properties with attributes; the filter walks the object graph after binding. MVC uses its own subsystem: `ModelState` and metadata providers.

```mermaid
flowchart LR
    B[Binding] --> A[Property attributes] --> T[Type attributes] --> I[IValidatableObject] --> H[Handler]
```

## Reference

| What | How |
|---|---|
| turn on | `AddValidation()` |
| turn off for an endpoint | `.DisableValidation()` |
| skip a type or member | `[SkipValidation]` |
| include a type outside signatures | `[ValidatableType]` |
| localization | `AddLocalization()` before `AddValidation()` |

.NET 11 added asynchronous validation and message localization (`ValidationOptions.LocalizerProvider`), and `ValidatableType` and `SkipValidation` stopped being experimental.

## Gotchas

### The order of stages

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/p", (Period p) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/p", new { from = 5, to = 1, note = "" });
Console.WriteLine(await r.Content.ReadAsStringAsync());
await app.StopAsync();

public record Period(int From, int To, [Required] string Note) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (From > To) yield return new ValidationResult("From must not exceed To", [nameof(From)]);
    }
}
```

```text
{"title":"One or more validation errors occurred.","status":400,"errors":{"Note":["The Note field is required."]}}
```

While there are property errors `Validate` is not called: the client sees the second error only after fixing the first.

### A missing value

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/pay", (Payment p) => $"amount={p.Amount} email={p.Email ?? "null"}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/pay", new { });
Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
await app.StopAsync();

public record Payment([Range(0, 100)] int Amount, [EmailAddress] string? Email);
```

```text
200 amount=0 email=null
```

A missing number became zero and passed the range, and `[EmailAddress]` lets `null` through. Being required is set separately.

## Trade-offs and alternatives

- DataAnnotations are short, but complex conditional rules are awkward in them.
- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md) is more expressive and tested separately.
- Domain invariants should be protected by the domain types themselves, not only by the HTTP boundary.

## Interview questions

**1. What is the difference between binding and validation?**

<details><summary>Answer</summary>

Binding creates an object from a request, validation checks its values.

</details>

**2. How do you turn on validation in Minimal APIs?**

<details><summary>Answer</summary>

`builder.Services.AddValidation()`.

</details>

**3. What is ProblemDetails?**

<details><summary>Answer</summary>

A standard JSON format for describing an error (RFC 9457).

</details>

**4. How do you check the relation of two fields?**

<details><summary>Answer</summary>

`IValidatableObject` or an attribute on the type.

</details>

**5. Why does `[Required]` not work on an `int`?**

<details><summary>Answer</summary>

Absence turns into `0`.

</details>

**6. What is mass assignment?**

<details><summary>Answer</summary>

The client sets fields it must not change because they are in the binding model.

</details>

**7. Is a uniqueness check in a validator enough?**

<details><summary>Answer</summary>

No: a guarantee in the database is needed.

</details>

**8. What status code for a validation error?**

<details><summary>Answer</summary>

`400`; some APIs choose `422`, what matters is consistency.

</details>

**9. Why validate on the server if there is a client?**

<details><summary>Answer</summary>

The client can be bypassed.

</details>

**10. What is new in .NET 11?**

<details><summary>Answer</summary>

Asynchronous checks and message localization.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a required field | `[Required]`, `int?` for numbers |
| a relation of fields | `IValidatableObject` |
| a check with I/O | `AsyncValidationAttribute` |
| your own error response | `TypedResults.ValidationProblem` |

## Related materials

- [Input validation and injections](../../../application-security/modules/02-injection/overview.en.md)

## Sources

- [ASP.NET Core: Model validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-11.0)
- [RFC 9457: Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457)
