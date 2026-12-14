---
title: "Controllers and MVC: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Controllers and MVC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

At startup MVC finds controllers in application parts and turns every action into an endpoint. For a request the controller is created, the arguments are filled by model binding and the filter chain runs.

```mermaid
flowchart LR
    A[Authorization] --> R[Resource] --> B[Model binding] --> AF[Action filters] --> M[Action] --> E[Exception filters] --> RF[Result filters] --> W[Response]
```

## Reference

| Filter | When it runs |
|---|---|
| Authorization | first |
| Resource | around everything else, before binding |
| Action | around the action |
| Exception | on an exception in the controller, action or binding |
| Result | around the execution of the result |

Order by scope: global → controller → action, and the reverse after the action. `Order` changes it.

What `[ApiController]` gives: an automatic `400` for an invalid model, parameter source inference, ProblemDetails for error statuses, mandatory attribute routes.

In .NET 11: `[ShortCircuit]` works on actions too, several `[ProducesResponseType]` for one status are preserved, the old MVC compatibility switches are removed.

## Gotchas

### A value type and [Required]

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/pay", new { });
Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
await app.StopAsync();

public record Payment([System.ComponentModel.DataAnnotations.Required] int Amount);

[ApiController]
public class PayController : ControllerBase
{
    [HttpPost("/pay")]
    public string Pay(Payment p) => $"amount={p.Amount}";
}
```

```text
200 amount=0
```

`[Required]` on an `int` checks nothing: a missing field has already become zero. Use `int?` or `required`.

### An exception in a result filter

Exception filters do not catch errors from result filters or from writing the response. For the whole application you need a [handler at the middleware level](../08-error-handling/overview.en.md).

## Trade-offs and alternatives

- Controllers give rich conventions and filters but use reflection: a slower start, no Native AOT.
- [Minimal APIs](../04-minimal-apis/overview.en.md) are simpler and faster.
- For pages without separate controller logic there are [Razor Pages](../20-razor-pages/overview.en.md), for an interactive UI there is [Blazor](../../../blazor/overview.en.md).

## Interview questions

**1. How does `ControllerBase` differ from `Controller`?**

<details><summary>Answer</summary>

`Controller` adds support for views.

</details>

**2. What does `[ApiController]` give?**

<details><summary>Answer</summary>

An automatic `400`, source inference, ProblemDetails, attribute routing.

</details>

**3. What is the lifetime of a controller?**

<details><summary>Answer</summary>

A new instance per request.

</details>

**4. The order of filters?**

<details><summary>Answer</summary>

Authorization, resource, action, exception, result.

</details>

**5. Filter or middleware?**

<details><summary>Answer</summary>

A filter knows the action and its arguments, middleware only the request.

</details>

**6. What is `ActionResult<T>`?**

<details><summary>Answer</summary>

A value of type `T` or any action result.

</details>

**7. Why is `[Required]` on an `int` useless?**

<details><summary>Answer</summary>

There is already a default value.

</details>

**8. Where are views located?**

<details><summary>Answer</summary>

`Views/<Controller>/` and `Views/Shared/`.

</details>

**9. Does MVC support Native AOT?**

<details><summary>Answer</summary>

No.

</details>

**10. How are controllers discovered?**

<details><summary>Answer</summary>

Through application parts: public classes with the `Controller` suffix or attribute.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| API | `AddControllers`, `MapControllers` |
| with HTML | `AddControllersWithViews` |
| a shared filter | `options.Filters.Add<T>()` |
| `201` | `CreatedAtAction` |

## Related materials

- [10 · Authorization](../10-authorization/overview.en.md)
- [20 · Razor Pages](../20-razor-pages/overview.en.md)

## Sources

- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
- [ASP.NET Core: Native AOT support](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/native-aot?view=aspnetcore-11.0)
