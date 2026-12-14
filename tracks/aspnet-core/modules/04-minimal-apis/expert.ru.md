---
title: "Minimal API: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal API: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

При запуске `RequestDelegateFactory` (или генератор исходного кода при Native AOT) один раз строит для каждого обработчика делегат, который достаёт аргументы из запроса и записывает результат. Ошибки в сигнатуре, например два параметра из тела, обнаруживаются при построении конечной точки.

```mermaid
flowchart LR
    R[Request] --> B[Bind arguments] --> F1[Filter] --> F2[Filter] --> H[Handler] --> W[Write result]
```

## Справочник

### Атрибуты источника

| Атрибут | Откуда |
|---|---|
| `[FromRoute]`, `[FromQuery]`, `[FromHeader]` | маршрут, строка запроса, заголовок |
| `[FromBody]`, `[FromForm]` | тело JSON, поля формы |
| `[FromServices]`, `[FromKeyedServices("k")]` | контейнер |
| `[AsParameters]` | свойства структуры |

Типы `HttpContext`, `HttpRequest`, `HttpResponse`, `ClaimsPrincipal`, `CancellationToken`, `Stream`, `PipeReader`, `IFormFile` привязываются без атрибутов.

### Что нового в .NET 11

- Фильтры выполняются и тогда, когда привязка параметров не удалась.
- В JSON-телах поддерживаются union-типы C# (в маршруте, строке запроса и формах — нет).
- Атрибут `[ShortCircuit]`, асинхронная валидация.

## Подвохи

### Два параметра из тела

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/two", (A a, B b) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/two", new { });
Console.WriteLine((int)r.StatusCode);
await app.StopAsync();

record A(int X);
record B(int Y);
```

```text
500
```

Приложение запускается, а конечная точка отвечает `500`: тело можно прочитать только один раз.

### Неверный JSON и неверный тип

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/n", (N n) => n.Value);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var (body, type) in new[] { ("{\"value\":1}", "application/json"), ("{\"value\":\"x\"}", "application/json"), ("{", "application/json"), ("value=1", "text/plain") })
    Console.WriteLine($"{body} {type} -> {(int)(await http.PostAsync("/n", new StringContent(body, System.Text.Encoding.UTF8, type))).StatusCode}");
await app.StopAsync();

record N(int Value);
```

```text
{"value":1} application/json -> 200
{"value":"x"} application/json -> 400
{ application/json -> 400
value=1 text/plain -> 415
```

Ошибки разбора дают `400`, неподходящий `Content-Type` — `415`.

### Фильтр при неудачной привязке

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/n/{n}", (int n) => "ok")
    .AddEndpointFilter(async (context, next) =>
    {
        Console.WriteLine($"filter: status={context.HttpContext.Response.StatusCode} n={context.GetArgument<int>(0)}");
        return await next(context);
    });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/n/abc")).StatusCode);
await app.StopAsync();
```

```text
filter: status=400 n=0
400
```

Начиная с .NET 11 фильтр вызывается и при ошибке привязки: статус уже `400`, а на месте аргумента значение по умолчанию. Не считай, что аргументы в фильтре всегда настоящие.

## Компромиссы и альтернативы

- Меньше церемоний и совместимость с AOT, но соглашения по организации кода придумываешь сам.
- Фильтры проще фильтров MVC, но беднее: нет отдельных этапов для ресурсов и исключений.
- Контроллеры удобнее, когда нужны представления или готовые расширения MVC.

## Вопросы с собеседований

**1. Как определяется источник параметра?**

<details><summary>Ответ</summary>

По атрибуту, специальному типу, имени в шаблоне, наличию в контейнере, иначе тело.

</details>

**2. Чем `TypedResults` лучше `Results`?**

<details><summary>Ответ</summary>

Конкретный тип виден тестам и описанию API.

</details>

**3. Что такое endpoint filter?**

<details><summary>Ответ</summary>

Обёртка вокруг обработчика с доступом к его аргументам и результату.

</details>

**4. Фильтр или middleware?**

<details><summary>Ответ</summary>

Фильтр — когда нужны аргументы конкретной конечной точки.

</details>

**5. Сколько параметров может читаться из тела?**

<details><summary>Ответ</summary>

Один.

</details>

**6. Что вернёт отсутствующий обязательный параметр?**

<details><summary>Ответ</summary>

`400`.

</details>

**7. Зачем `[AsParameters]`?**

<details><summary>Ответ</summary>

Собрать длинный список параметров в тип.

</details>

**8. Как тестировать обработчик?**

<details><summary>Ответ</summary>

Вызвать метод напрямую и проверить тип результата, либо через `WebApplicationFactory`.

</details>

**9. Зачем `CancellationToken`?**

<details><summary>Ответ</summary>

Прекратить работу, когда клиент отменил запрос.

</details>

**10. Что происходит с сигнатурой при Native AOT?**

<details><summary>Ответ</summary>

Код привязки генерируется при компиляции.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| `201` с адресом | `TypedResults.Created` |
| несколько ответов | `Results<T1, T2>` |
| общая проверка | фильтр на группе |
| много параметров | `[AsParameters]` |

## Связанные материалы

- [11 · OpenAPI и версионирование](../11-openapi-and-versioning/overview.ru.md)
- [17 · Производительность и Native AOT](../17-performance-and-aot/overview.ru.md)

## Источники

- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
- [ASP.NET Core: Request Delegate Generator](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/aot/request-delegate-generator/rdg?view=aspnetcore-11.0)
