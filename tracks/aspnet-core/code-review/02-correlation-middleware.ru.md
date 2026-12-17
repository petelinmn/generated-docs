---
title: "02 · Middleware корреляции"
lang: ru
track: aspnet-core
kind: code-review
doc: task
slug: 02-correlation-middleware
part: 2
tags: [code-review]
versions: ".NET 11, xUnit v3"
status: draft
updated: 2026-12-16
---


# 02 · Middleware корреляции 🟡

🌐 **Русский** · [English](02-correlation-middleware.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Middleware идёт первым в конвейере. Требования:

- Каждый ответ, включая ответы с ошибкой и после начала записи тела, содержит заголовок `X-Correlation-Id`.
- Идентификатор берётся из запроса, если это 1–64 символа из `A-Za-z0-9-`; иначе создаётся новый `Guid`.
- Необработанное исключение — `500` с JSON-ответом `problem+json` без подробностей; исключение пишется в журнал.
- Отмена запроса клиентом (`RequestAborted`) — не ошибка: ни `500`, ни записи в журнал об ошибке.

## Код

`CorrelationMiddleware.cs`:

```csharp
namespace Review.Correlation;

public sealed class CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
{
    public const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var id = context.Request.Headers[Header].FirstOrDefault() ?? Guid.NewGuid().ToString();

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError("Request {Id} failed: {Message}", id, ex.Message);
            context.Response.StatusCode = StatusCodes.Status200OK;
            await context.Response.WriteAsync(ex.ToString());
        }

        context.Response.Headers[Header] = id;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 3 блокера, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 9 · важно · входящий идентификатор не проверяется**

Значение приходит от клиента и попадёт в журнал и в ответ. Клиент может прислать килобайты или управляющие символы. Проверь формат и длину и при несоответствии создай свой идентификатор.

**Комментарий к PR:** «Проверь формат и длину»

</details>

<details><summary>Проблема 2</summary>

**Строка 15 · важно · отмена запроса клиентом считается ошибкой**

При обрыве соединения `OperationCanceledException` — обычное событие. Оно не должно давать `500` и записи уровня Error: иначе журнал забит, а алерты срабатывают зря. Обрабатывай его отдельно: `when (context.RequestAborted.IsCancellationRequested)`.

**Комментарий к PR:** «Отдельная ветка для отмены»

</details>

<details><summary>Проблема 3</summary>

**Строка 17 · мелочь · в журнал не попадает исключение**

Записано только `ex.Message`: стек и внутренние исключения потеряны. Передай исключение первым аргументом: `LogError(ex, ...)`.

**Комментарий к PR:** «nit: `LogError(ex, ...)`»

</details>

<details><summary>Проблема 4</summary>

**Строка 18 · блокер · ошибка превращается в `200`**

Мониторинг, балансировщик и клиент считают ответ успешным. Нужен `500` и `application/problem+json`.

**Комментарий к PR:** «Блокер: ошибка должна быть `500`»

</details>

<details><summary>Проблема 5</summary>

**Строка 19 · блокер · клиенту отдаётся стек исключения**

`ex.ToString()` содержит внутренние имена, пути, а иногда строки подключения. Клиенту — общее сообщение, подробности — только в журнал.

**Комментарий к PR:** «Блокер: утечка внутренних данных»

</details>

<details><summary>Проблема 6</summary>

**Строка 22 · блокер · заголовок ставится после `next`**

Когда `next` написал тело, заголовки уже отправлены, и запись в `Headers` бросает `InvalidOperationException` («response has already started»). Middleware ломает каждый ответ с телом, а не только ошибочные. Добавляй заголовок до вызова `next` через `Response.OnStarting`: этот обратный вызов выполняется непосредственно перед отправкой заголовков.

**Комментарий к PR:** «Блокер: ломает каждый ответ; нужен `OnStarting`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** Константа с именем заголовка — хорошо: она используется и в тестах, и в других компонентах, опечатки исключены.

</details>

<details><summary>Замечания вне счёта</summary>

Идентификатор стоит также положить в `Activity`/область журнала (`logger.BeginScope`), чтобы он попадал во все записи запроса.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/CorrelationMiddleware.cs](code/Fixed/CorrelationMiddleware.cs), [code/Tests/CorrelationMiddlewareTests.cs](code/Tests/CorrelationMiddlewareTests.cs).

```bash
cd tracks/aspnet-core/code-review/code
dotnet test --filter "FullyQualifiedName~CorrelationMiddlewareTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Конвейер middleware](../modules/02-middleware/overview.ru.md)
- [Обработка ошибок](../modules/08-error-handling/overview.ru.md)
- [Развёртывание и наблюдаемость](../modules/19-deployment-and-observability/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Write custom ASP.NET Core middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write)
- [HttpResponse.OnStarting](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpresponse.onstarting)
- [Handle errors in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling)

</details>
