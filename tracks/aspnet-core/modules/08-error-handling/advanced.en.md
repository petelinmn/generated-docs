---
title: "Error handling: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Error handling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## IExceptionHandler

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/conflict", string () => throw new DuplicateNameException("tea"));
app.MapGet("/other", string () => throw new InvalidOperationException());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/conflict", "/other" })
{
    var r = await http.GetAsync(path);
    var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
    Console.WriteLine($"{(int)r.StatusCode} {problem.GetProperty("title")}");
}
await app.StopAsync();

class DuplicateNameException(string name) : Exception($"Duplicate: {name}");

class DomainExceptionHandler(IProblemDetailsService problems) : Microsoft.AspNetCore.Diagnostics.IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DuplicateNameException) return false;
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Title = "Name already exists", Status = 409 },
        });
    }
}
```

```text
409 Name already exists
500 Internal Server Error
```

There can be several handlers: they are called in registration order until one returns `true`.

## Request cancellation

If the client has gone, the request `CancellationToken` fires and operations throw `OperationCanceledException`. This is not a server error: pass the token on and do not raise an alarm because of such exceptions.

## Adding to all responses

`AddProblemDetails(o => o.CustomizeProblemDetails = c => c.ProblemDetails.Extensions["traceId"] = ...)` adds common fields, for example a trace identifier by which support can find the log record.

## Best practices

- `UseExceptionHandler` first in the pipeline.
- Stable `type` or error codes that a client can rely on.
- Log an exception once, not at every level.

## Common mistakes

- ❌ The handler placed after the endpoints it should protect.
- ❌ `throw ex;` loses the stack → ✅ `throw;`.
- ❌ Exceptions for ordinary branching on a hot path.

## Related materials

- [19 · Deployment and observability](../19-deployment-and-observability/overview.en.md)

## Sources

- [ASP.NET Core: IExceptionHandler](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0#iexceptionhandler)
- [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)
