---
title: "Обработка ошибок: продвинутая теория"
lang: ru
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

# Обработка ошибок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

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

Обработчиков может быть несколько: они вызываются в порядке регистрации, пока один не вернёт `true`.

## Отмена запроса

Если клиент ушёл, `CancellationToken` запроса срабатывает и операции бросают `OperationCanceledException`. Это не ошибка сервера: передавай токен дальше и не поднимай из-за таких исключений тревогу.

## Дополнить все ответы

`AddProblemDetails(o => o.CustomizeProblemDetails = c => c.ProblemDetails.Extensions["traceId"] = ...)` добавляет общие поля, например идентификатор трассировки, по которому поддержка найдёт запись в логе.

## Лучшие практики

- `UseExceptionHandler` — первым в конвейере.
- Стабильные `type` или коды ошибок, на которые клиент может опираться.
- Один раз логировать исключение, а не на каждом уровне.

## Частые ошибки

- ❌ Обработчик после эндпоинтов, которые должен защищать.
- ❌ `throw ex;` — теряется стек → ✅ `throw;`.
- ❌ Исключения для обычного ветвления на горячем пути.

## Связанные материалы

- [19 · Развёртывание и наблюдаемость](../19-deployment-and-observability/overview.ru.md)

## Источники

- [ASP.NET Core: IExceptionHandler](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0#iexceptionhandler)
- [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)
