---
title: "Производительность и Native AOT: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Производительность и Native AOT: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `async`/`await` · **Время:** ~1 ч

## Зачем это нужно

Медленный сервис — это расходы на железо и ушедшие пользователи. Но без измерений легко оптимизировать не то.

## Что измерять

Запросы в секунду, задержку по перцентилям (p50, p99), долю ошибок, память и паузы GC. Инструменты: `dotnet-counters` для метрик, `dotnet-trace` для профиля, BenchmarkDotNet для отдельных методов, нагрузочные генераторы для всего сервиса.

## Сжатие ответов

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddResponseCompression();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseResponseCompression();

app.MapGet("/text", () => new string('a', 10_000));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var encoding in new[] { "zstd", "br", "gzip", "identity" })
{
    var request = new HttpRequestMessage(HttpMethod.Get, "/text");
    request.Headers.AcceptEncoding.ParseAdd(encoding);
    var response = await http.SendAsync(request);
    var bytes = (await response.Content.ReadAsByteArrayAsync()).Length;
    Console.WriteLine($"{encoding}: {response.Content.Headers.ContentEncoding.FirstOrDefault() ?? "none"} smaller={bytes < 10_000} vary={response.Headers.Vary}");
}
await app.StopAsync();
```

```text
zstd: zstd smaller=True vary=Accept-Encoding
br: br smaller=True vary=Accept-Encoding
gzip: gzip smaller=True vary=Accept-Encoding
identity: none smaller=False vary=Accept-Encoding
```

В .NET 11 Zstandard включён по умолчанию вместе с Brotli и gzip. По HTTPS сжатие в middleware выключено по умолчанию (`EnableForHttps`), так как сжатие секретов вместе с вводом пользователя даёт атаки вроде BREACH. Часто сжатие делает прокси.

## Ошибки новичка

- ❌ `.Result`, `.Wait()` → исчерпание пула потоков.
- ❌ Читать большой файл целиком в `byte[]`.
- ❌ Тысяча строк из базы без пагинации.

## Связанные материалы

- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [ASP.NET Core: Performance best practices](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices?view=aspnetcore-11.0)
- [ASP.NET Core: Response compression](https://learn.microsoft.com/en-us/aspnet/core/performance/response-compression?view=aspnetcore-11.0)
