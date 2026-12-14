---
title: "The middleware pipeline: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# The middleware pipeline: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A middleware class

By convention it is a class with a constructor taking a `RequestDelegate` and an `InvokeAsync` method. The constructor is called once, so scoped services are received as `InvokeAsync` parameters.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<RequestId>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.UseMiddleware<IdHeader>();
app.MapGet("/", (RequestId id) => id.Value);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var i in new[] { 1, 2 })
{
    var response = await http.GetAsync("/");
    var same = response.Headers.GetValues("X-Request").First() == await response.Content.ReadAsStringAsync();
    Console.WriteLine($"request {i}: same id in header and body = {same}");
}
Console.WriteLine($"middleware instances: {IdHeader.Created}");
await app.StopAsync();

class RequestId { public string Value { get; } = Guid.NewGuid().ToString("N")[..8]; }

class IdHeader
{
    public static int Created;
    private readonly RequestDelegate next;
    public IdHeader(RequestDelegate next) { this.next = next; Created++; }

    public async Task InvokeAsync(HttpContext context, RequestId id)
    {
        context.Response.Headers["X-Request"] = id.Value;
        await next(context);
    }
}
```

```text
request 1: same id in header and body = True
request 2: same id in header and body = True
middleware instances: 1
```

There is a second variant, the `IMiddleware` interface: such a class is registered in DI and created for every request.

## Branching

| Method | Condition | Returns to the main branch |
|---|---|---|
| `Map` | path prefix | no |
| `MapWhen` | predicate | no |
| `UseWhen` | predicate | yes |

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.UseWhen(c => c.Request.Query.ContainsKey("trace"), branch => branch.Use(async (context, next) =>
{
    context.Response.Headers["X-Traced"] = "yes";
    await next(context);
}));
app.Map("/admin", branch => branch.Run(c => c.Response.WriteAsync($"admin, path = '{c.Request.Path}'")));
app.MapGet("/", () => "home");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var traced = await http.GetAsync("/?trace=1");
Console.WriteLine($"{await traced.Content.ReadAsStringAsync()}, traced = {traced.Headers.Contains("X-Traced")}");
Console.WriteLine(await http.GetStringAsync("/admin/users"));
await app.StopAsync();
```

```text
home, traced = True
admin, path = '/users'
```

Inside a `Map` branch the prefix moves from `Path` to `PathBase`.

## A started response

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    await next(context);
    try { context.Response.Headers["X-Late"] = "1"; }
    catch (InvalidOperationException) { Console.WriteLine($"HasStarted = {context.Response.HasStarted}: headers are read-only"); }
});
app.MapGet("/", async (HttpContext context) => await context.Response.WriteAsync("body"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/");
await app.StopAsync();
```

```text
HasStarted = True: headers are read-only
```

To change headers at the last moment, register `Response.OnStarting`.

## Best practices

- Middleware does one thing.
- It is configured through a `UseXxx` extension method.
- Read the request body through buffering (`EnableBuffering`) if it is read twice.

## Common mistakes

- ❌ Writing to the response and then calling `next` → ✅ the next link will not be able to set the status.
- ❌ A scoped service in the constructor → ✅ an `InvokeAsync` parameter.
- ❌ Mutable fields in middleware → ✅ keep state in `HttpContext.Items`.

## Related materials

- [08 · Error handling](../08-error-handling/overview.en.md)

## Sources

- [ASP.NET Core: Write custom middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write?view=aspnetcore-11.0)
