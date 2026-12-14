---
title: "Исходящие HTTP-вызовы: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Исходящие HTTP-вызовы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## DelegatingHandler

Обработчик оборачивает каждый исходящий вызов: добавить заголовок, записать метрику, передать идентификатор корреляции.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddTransient<ApiKeyHandler>();
builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/")).AddHttpMessageHandler<ApiKeyHandler>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

app.MapGet("/echo", (HttpRequest r) => r.Headers["X-Api-Key"].ToString());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var api = app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("api");
Console.WriteLine(await api.GetStringAsync("echo"));
await app.StopAsync();

class ApiKeyHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("X-Api-Key", "demo-key");
        return base.SendAsync(request, cancellationToken);
    }
}
```

```text
demo-key
```

## Устойчивость

Пакет `Microsoft.Extensions.Http.Resilience` добавляет стандартный набор: общий таймаут, повторы, предохранитель (circuit breaker), таймаут попытки и ограничитель.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.Extensions.Http.Resilience@11.1.0

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHttpClient("flaky", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/"))
    .AddStandardResilienceHandler(o => o.Retry.Delay = TimeSpan.FromMilliseconds(10));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

var attempts = 0;
app.MapGet("/unstable", () => Interlocked.Increment(ref attempts) < 3 ? Results.StatusCode(503) : Results.Ok("ok"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var client = app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("flaky");
var response = await client.GetAsync("unstable");
Console.WriteLine($"{(int)response.StatusCode} after {attempts} attempts");
await app.StopAsync();
```

```text
200 after 3 attempts
```

## Что можно повторять

Повтор `POST` может создать дубликат. Отключи повторы для небезопасных методов (`o.Retry.DisableForUnsafeHttpMethods()`) или используй ключ идемпотентности.

## Лучшие практики

- Передавай `CancellationToken` запроса в исходящий вызов.
- Для больших ответов — `HttpCompletionOption.ResponseHeadersRead`.
- Адрес, пришедший от пользователя, проверяй против [SSRF](../../../application-security/modules/06-ssrf/overview.ru.md).

## Частые ошибки

- ❌ Типизированный клиент внутри singleton — его обработчик никогда не обновится.
- ❌ Повторы на всех уровнях сразу: запросы умножаются.

## Связанные материалы

- [Polly](../../../csharp/libraries/polly/overview.ru.md)

## Источники

- [.NET: Build resilient HTTP apps](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- [ASP.NET Core: Outgoing request middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-11.0#outgoing-request-middleware)
