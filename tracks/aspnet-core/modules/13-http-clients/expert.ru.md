---
title: "Исходящие HTTP-вызовы: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Исходящие HTTP-вызовы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Фабрика создаёт новый лёгкий `HttpClient`, но переиспользует цепочку обработчиков с пулом соединений. Цепочка живёт 2 минуты (`SetHandlerLifetime`), затем заменяется новой — так подхватываются изменения DNS. Обработчики создаются в своём scope, а не в scope запроса.

```mermaid
flowchart LR
    C[HttpClient] --> D1[DelegatingHandler] --> D2[Resilience] --> P[SocketsHttpHandler: pool]
```

## Справочник

| Настройка | Значение по умолчанию |
|---|---|
| `HttpClient.Timeout` | 100 секунд |
| `HandlerLifetime` | 2 минуты |
| `PooledConnectionLifetime` | не ограничено |
| таймаут попытки в стандартном обработчике | 10 секунд |
| общий таймаут | 30 секунд |
| повторы | 3, экспоненциальная задержка с разбросом |

Альтернатива фабрике: один `HttpClient` с `SocketsHttpHandler { PooledConnectionLifetime = … }` как singleton.

## Подвохи

### Scope обработчика не равен scope запроса

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<Marker>();
builder.Services.AddTransient<MarkerHandler>();
builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/")).AddHttpMessageHandler<MarkerHandler>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

app.MapGet("/echo", (HttpRequest r) => r.Headers["X-Marker"].ToString());
app.MapGet("/run", async (Marker marker, IHttpClientFactory factory) =>
    $"request={marker.Id} handler={await factory.CreateClient("api").GetStringAsync("echo")}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/run"));
Console.WriteLine(await http.GetStringAsync("/run"));
await app.StopAsync();

class Marker { private static int next; public int Id { get; } = Interlocked.Increment(ref next); }

class MarkerHandler(Marker marker) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("X-Marker", marker.Id.ToString());
        return base.SendAsync(request, cancellationToken);
    }
}
```

```text
request=1 handler=2
request=3 handler=2
```

Обработчик держит свой `Marker`, общий для всех запросов. Данные конкретного запроса так передавать нельзя: используй `IHttpContextAccessor` внутри `SendAsync` или свойства `HttpRequestMessage.Options`.

### Таймаут выглядит как отмена

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");
app.MapGet("/slow", async (CancellationToken ct) => { await Task.Delay(5000, ct); return "done"; });

await app.StartAsync();
using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()), Timeout = TimeSpan.FromMilliseconds(200) };
try { await client.GetStringAsync("slow"); }
catch (TaskCanceledException e) { Console.WriteLine($"{e.GetType().Name}, inner: {e.InnerException?.GetType().Name}"); }
await app.StopAsync();
```

```text
TaskCanceledException, inner: TimeoutException
```

Отличить таймаут от отмены можно по внутреннему `TimeoutException`.

## Компромиссы и альтернативы

- Ручной клиент даёт контроль, [Refit](../../../csharp/libraries/refit/overview.ru.md) и генерация по OpenAPI экономят код.
- Повторы повышают надёжность и нагрузку одновременно.
- Для частых внутренних вызовов можно выбрать [gRPC](../18-realtime-and-grpc/overview.ru.md).

## Вопросы с собеседований

**1. Почему плох `new HttpClient()` на запрос?**

<details><summary>Ответ</summary>

Исчерпание сокетов из-за соединений в TIME_WAIT.

</details>

**2. Чем плох один вечный клиент?**

<details><summary>Ответ</summary>

Может не замечать смены DNS без `PooledConnectionLifetime`.

</details>

**3. Что такое `DelegatingHandler`?**

<details><summary>Ответ</summary>

Звено конвейера исходящих запросов.

</details>

**4. Что такое circuit breaker?**

<details><summary>Ответ</summary>

Предохранитель: после серии сбоев временно не вызывает сервис.

</details>

**5. Когда повторять нельзя?**

<details><summary>Ответ</summary>

Когда операция не идемпотентна.

</details>

**6. Зачем разброс задержки?**

<details><summary>Ответ</summary>

Чтобы клиенты не повторяли запросы одновременно.

</details>

**7. Бросает ли `GetAsync` на `500`?**

<details><summary>Ответ</summary>

Нет; бросают `GetStringAsync`, `GetFromJsonAsync` и `EnsureSuccessStatusCode`.

</details>

**8. Какой таймаут по умолчанию?**

<details><summary>Ответ</summary>

100 секунд.

</details>

**9. Типизированный клиент в singleton?**

<details><summary>Ответ</summary>

Захватывает один обработчик навсегда.

</details>

**10. Как отличить таймаут от отмены?**

<details><summary>Ответ</summary>

По `InnerException` типа `TimeoutException` или состоянию токена.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| клиент сервиса | `AddHttpClient<T>` |
| общий заголовок | `DelegatingHandler` |
| устойчивость | `AddStandardResilienceHandler` |
| большой ответ | `ResponseHeadersRead` |

## Связанные материалы

- [19 · Наблюдаемость](../19-deployment-and-observability/overview.ru.md)

## Источники

- [.NET: IHttpClientFactory troubleshooting](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory-troubleshooting)
- [.NET: HTTP resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
