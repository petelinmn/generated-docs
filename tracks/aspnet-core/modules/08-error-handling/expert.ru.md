---
title: "Обработка ошибок: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Обработка ошибок: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`UseExceptionHandler` вызывает остаток конвейера в `try`. При исключении, если ответ ещё не начат, он очищает ответ, ставит `500` и вызывает обработчики `IExceptionHandler`, затем `IProblemDetailsService`.

```mermaid
flowchart TD
    E[Exception] --> S{Response started?}
    S -->|yes| R[Rethrow, connection is aborted]
    S -->|no| H[IExceptionHandler chain] --> P[ProblemDetails]
```

## Справочник

| Средство | Ловит |
|---|---|
| `UseExceptionHandler` | исключения дальше по конвейеру |
| `UseStatusCodePages` | ответы 4xx/5xx без тела |
| страница разработчика | то же, что и первое, только в Development, со стеком |
| фильтр исключений MVC | только внутри MVC |
| `IExceptionHandler` | вызывается из `UseExceptionHandler` |

## Подвохи

### Ошибка после начала ответа

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/stream", async context =>
{
    await context.Response.WriteAsync("part1;");
    await context.Response.Body.FlushAsync();
    throw new InvalidOperationException("late");
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
using var r = await http.GetAsync("/stream", HttpCompletionOption.ResponseHeadersRead);
Console.WriteLine((int)r.StatusCode);
try { Console.WriteLine(await r.Content.ReadAsStringAsync()); }
catch (HttpRequestException) { Console.WriteLine("connection aborted"); }
await app.StopAsync();
```

```text
200
connection aborted
```

Статус `200` уже ушёл. Сервер может только оборвать ответ, и клиент должен заметить, что тело неполное.

### Обработанное исключение не попадает в лог

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddProvider(new ErrorPrinter());
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<Swallow>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/fail", string () => throw new InvalidOperationException());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/fail")).StatusCode);
Console.WriteLine($"errors logged: {ErrorPrinter.Count}");
await app.StopAsync();

class Swallow : Microsoft.AspNetCore.Diagnostics.IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        context.Response.StatusCode = 418;
        return ValueTask.FromResult(true);
    }
}

class ErrorPrinter : ILoggerProvider, ILogger
{
    public static int Count;
    public ILogger CreateLogger(string categoryName) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (IsEnabled(logLevel)) Interlocked.Increment(ref Count);
    }
    public void Dispose() { }
}
```

```text
418
errors logged: 0
```

Начиная с .NET 10 middleware не пишет диагностику об исключениях, которые обработал `IExceptionHandler`. Если запись нужна, сделай её в самом обработчике.

## Компромиссы и альтернативы

- Исключения против типа результата (Result): результат явнее и дешевле для ожидаемых исходов, исключения не требуют проверки на каждом уровне.
- Один общий обработчик проще, несколько `IExceptionHandler` разделяют ответственность.
- Подробный ответ удобен клиенту, но раскрывает устройство сервера.

## Вопросы с собеседований

**1. Где ставить `UseExceptionHandler`?**

<details><summary>Ответ</summary>

В начале конвейера.

</details>

**2. Что такое ProblemDetails?**

<details><summary>Ответ</summary>

Стандартный формат описания ошибки.

</details>

**3. Зачем `IExceptionHandler`?**

<details><summary>Ответ</summary>

Перевести известные исключения в ответы вне кода конечных точек.

</details>

**4. Что будет с исключением после отправки заголовков?**

<details><summary>Ответ</summary>

Код не изменить, ответ обрывается.

</details>

**5. Что делает `UseStatusCodePages`?**

<details><summary>Ответ</summary>

Добавляет тело к пустым ответам с кодом ошибки.

</details>

**6. 400, 401, 403, 404, 409 — когда?**

<details><summary>Ответ</summary>

Неверный запрос, не опознан, нет прав, нет ресурса, конфликт состояния.

</details>

**7. Почему нельзя отдавать текст исключения?**

<details><summary>Ответ</summary>

Он раскрывает внутренние данные.

</details>

**8. Ошибка ли отмена запроса клиентом?**

<details><summary>Ответ</summary>

Нет, это нормальный исход.

</details>

**9. Как связать ответ с записью в логе?**

<details><summary>Ответ</summary>

Идентификатором трассировки.

</details>

**10. Пишет ли middleware лог для обработанного исключения в .NET 11?**

<details><summary>Ответ</summary>

По умолчанию нет.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| безопасный `500` | `AddProblemDetails` + `UseExceptionHandler` |
| свой код для исключения | `IExceptionHandler` |
| тело для `404` | `UseStatusCodePages` |
| ошибка из конечной точки | `TypedResults.Problem` |

## Связанные материалы

- [05 · Контроллеры и MVC](../05-controllers-and-mvc/overview.ru.md)

## Источники

- [ASP.NET Core: Handle errors](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0)
- [.NET 10 breaking change: exception diagnostics](https://learn.microsoft.com/en-us/dotnet/core/compatibility/aspnet-core/10/exception-handler-diagnostics-suppressed)
