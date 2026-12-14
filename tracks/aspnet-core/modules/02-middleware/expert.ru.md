---
title: "Конвейер middleware: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Конвейер middleware: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Конвейер — это один делегат `RequestDelegate`, построенный из функций `Func<RequestDelegate, RequestDelegate>`. `Build` оборачивает их с конца, поэтому первое зарегистрированное звено оказывается внешним.

```mermaid
flowchart LR
    Rq[Request] --> E[Exception handler] --> H[HSTS and redirect] --> Rt[Routing] --> Co[CORS] --> An[Authentication] --> Az[Authorization] --> Ep[Endpoint]
```

## Справочник

### Рекомендуемый порядок

| № | Компонент | Зачем здесь |
|---|---|---|
| 1 | `UseExceptionHandler` | ловит ошибки всего, что дальше |
| 2 | `UseHsts`, `UseHttpsRedirection` | до обработки по HTTP |
| 3 | `UseStaticFiles` или `MapStaticAssets` | статика без лишней работы |
| 4 | `UseRouting` | выбирает конечную точку |
| 5 | `UseCors` | до аутентификации, чтобы прошёл preflight |
| 6 | `UseAuthentication` | кто пользователь |
| 7 | `UseAuthorization` | можно ли ему |
| 8 | конечные точки | выполнение |

`WebApplication` сам добавляет маршрутизацию, аутентификацию и авторизацию, если зарегистрированы их сервисы, поэтому явные вызовы нужны в основном для порядка относительно других звеньев.

### Что нового в .NET 11

Сжатие ответов и распаковка запросов поддерживают Zstandard по умолчанию; сжатие всегда добавляет `Vary: Accept-Encoding`; middleware `ConcurrencyLimiter` удалён — вместо него rate limiter.

## Подвохи

### Терминальный Run не даёт работать тому, что после него

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Run(context => context.Response.WriteAsync("run"));
app.MapGet("/", () => "endpoint");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
run
```

Хотя `MapGet` подошёл бы по пути, маршрутизация только выбирает конечную точку, а выполняется она в конце конвейера, до которого `Run` не пускает.

### Middleware знает выбранную конечную точку

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    Console.WriteLine(context.GetEndpoint()?.DisplayName ?? "no endpoint");
    await next(context);
});
app.MapGet("/a", () => "a");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetAsync("/a");
await http.GetAsync("/missing");
await app.StopAsync();
```

```text
HTTP: GET /a
no endpoint
```

`GetEndpoint` возвращает значение только после маршрутизации; в `WebApplication` она добавлена раньше твоих звеньев.

## Компромиссы и альтернативы

- Middleware видит все запросы, фильтр — только выбранные конечные точки и их аргументы.
- Условная регистрация (`UseWhen`) проще проверок внутри звена.
- Много мелких звеньев читаемы, но каждое добавляет немного работы на запрос.

## Вопросы с собеседований

**1. Что такое middleware?**

<details><summary>Ответ</summary>

Компонент конвейера, обрабатывающий запрос и ответ и решающий, вызывать ли следующий.

</details>

**2. Почему порядок важен?**

<details><summary>Ответ</summary>

Звенья выполняются по порядку регистрации: авторизация до аутентификации не знает пользователя.

</details>

**3. Чем `Use` отличается от `Run`?**

<details><summary>Ответ</summary>

`Run` терминален: следующего звена нет.

</details>

**4. Как получить scoped-сервис в middleware?**

<details><summary>Ответ</summary>

Параметром `InvokeAsync` или через `IMiddleware`.

</details>

**5. Сколько раз создаётся класс по соглашению?**

<details><summary>Ответ</summary>

Один раз при построении конвейера.

</details>

**6. Что такое short-circuit?**

<details><summary>Ответ</summary>

Ответ без вызова остальных звеньев.

</details>

**7. Чем `UseWhen` отличается от `MapWhen`?**

<details><summary>Ответ</summary>

После `UseWhen` запрос возвращается в основной конвейер.

</details>

**8. Что будет, если менять заголовки после начала ответа?**

<details><summary>Ответ</summary>

`InvalidOperationException`.

</details>

**9. Где ставить обработчик исключений?**

<details><summary>Ответ</summary>

Первым.

</details>

**10. Как передать данные между звеньями?**

<details><summary>Ответ</summary>

Через `HttpContext.Items` или scoped-сервис.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| действие вокруг запроса | `Use` |
| отдельная ветка | `Map`, `MapWhen` |
| условное звено | `UseWhen` |
| заголовок перед отправкой | `Response.OnStarting` |

## Связанные материалы

- [10 · Авторизация](../10-authorization/overview.ru.md)
- [04 · Minimal API: фильтры](../04-minimal-apis/overview.ru.md)

## Источники

- [ASP.NET Core: Middleware order](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-11.0#middleware-order)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
