---
title: "Конвейер middleware: продвинутая теория"
lang: ru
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

# Конвейер middleware: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Класс middleware

По соглашению это класс с конструктором, принимающим `RequestDelegate`, и методом `InvokeAsync`. Конструктор вызывается один раз, поэтому scoped-сервисы получают параметрами `InvokeAsync`.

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

Есть и второй вариант — интерфейс `IMiddleware`: такой класс регистрируют в DI и создают на каждый запрос.

## Ветвление

| Метод | Условие | Возвращается в основную ветку |
|---|---|---|
| `Map` | префикс пути | нет |
| `MapWhen` | предикат | нет |
| `UseWhen` | предикат | да |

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

Внутри ветки `Map` префикс переносится из `Path` в `PathBase`.

## Начавшийся ответ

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

Чтобы изменить заголовки в последний момент, регистрируют `Response.OnStarting`.

## Лучшие практики

- Middleware делает одну вещь.
- Настройка — через метод расширения `UseXxx`.
- Тело запроса читай через буферизацию (`EnableBuffering`), если его читают дважды.

## Частые ошибки

- ❌ Писать в ответ, а потом вызывать `next` → ✅ следующее звено не сможет задать статус.
- ❌ Scoped-сервис в конструкторе → ✅ параметр `InvokeAsync`.
- ❌ Изменяемые поля в middleware → ✅ состояние в `HttpContext.Items`.

## Связанные материалы

- [08 · Обработка ошибок](../08-error-handling/overview.ru.md)

## Источники

- [ASP.NET Core: Write custom middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write?view=aspnetcore-11.0)
