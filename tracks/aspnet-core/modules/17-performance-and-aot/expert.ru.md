---
title: "Производительность и Native AOT: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Производительность и Native AOT: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Обычное приложение компилируется JIT во время работы и использует рефлексию. Native AOT компилирует всё заранее и обрезает неиспользуемый код: то, что достаётся рефлексией, может пропасть. Поэтому генераторы исходного кода заменяют её в привязке Minimal API и в JSON.

```mermaid
flowchart LR
    S[C# code] --> G[Source generators] --> IL[IL] --> T[Trimming] --> N[Native binary]
```

## Справочник

| Возможность в Native AOT | Поддержка |
|---|---|
| Minimal API, gRPC, JWT | да |
| MVC, Razor Pages, Blazor Server | нет |
| SignalR | частично |
| динамическая загрузка сборок, `Reflection.Emit` | нет |

Шаблон: `dotnet new webapiaot`. `WebApplication.CreateSlimBuilder` подключает меньше функций: например, без HTTPS и HTTP/3 в Kestrel по умолчанию. Публикация: `dotnet publish -c Release` при `PublishAot=true`, нужны инструменты C++ платформы.

## Подвохи

### Отказ по умолчанию — 503

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddRateLimiter(o => o.AddConcurrencyLimiter("one", c => { c.PermitLimit = 1; c.QueueLimit = 0; }));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseRateLimiter();

var release = new TaskCompletionSource();
var entered = new TaskCompletionSource();
app.MapGet("/", async () => { entered.TrySetResult(); await release.Task; return "ok"; }).RequireRateLimiting("one");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var first = http.GetAsync("/");
await entered.Task;
Console.WriteLine((int)(await http.GetAsync("/")).StatusCode);
release.SetResult();
Console.WriteLine((int)(await first).StatusCode);
await app.StopAsync();
```

```text
503
200
```

### Блокировка против await

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Diagnostics;

ThreadPool.SetMinThreads(2, 2);
ThreadPool.GetMaxThreads(out _, out var io);
ThreadPool.SetMaxThreads(Math.Max(2, Environment.ProcessorCount), io);

var count = Environment.ProcessorCount * 4;
var watch = Stopwatch.StartNew();
await Task.WhenAll(Enumerable.Range(0, count).Select(_ => Task.Run(async () => await Task.Delay(200))));
Console.WriteLine($"await: under 1s = {watch.ElapsedMilliseconds < 1000}");

watch.Restart();
await Task.WhenAll(Enumerable.Range(0, count).Select(_ => Task.Run(() => Thread.Sleep(200))));
Console.WriteLine($"blocking: slower = {watch.ElapsedMilliseconds >= 600}");
```

```text
await: under 1s = True
blocking: slower = True
```

Ожидающий `await` не занимает поток, а блокирующий вызов занимает; при ограниченном пуле работа выстраивается в очередь.

## Компромиссы и альтернативы

- AOT: быстрый старт и малая память против ограничений и долгой сборки.
- ReadyToRun — промежуточный вариант без ограничений AOT.
- Горизонтальное масштабирование часто дешевле микрооптимизаций.

## Вопросы с собеседований

**1. Что такое thread pool starvation?**

<details><summary>Ответ</summary>

Все потоки пула заблокированы, новые запросы ждут.

</details>

**2. Почему перцентили, а не среднее?**

<details><summary>Ответ</summary>

Среднее скрывает медленные запросы.

</details>

**3. Почему сжатие по HTTPS выключено?**

<details><summary>Ответ</summary>

Атаки на сжатие (CRIME, BREACH).

</details>

**4. Алгоритмы ограничения частоты?**

<details><summary>Ответ</summary>

Fixed window, sliding window, token bucket, concurrency.

</details>

**5. Что даёт Native AOT?**

<details><summary>Ответ</summary>

Быстрый старт, меньше памяти, один нативный файл.

</details>

**6. Что в нём не работает?**

<details><summary>Ответ</summary>

MVC, свободная рефлексия, генерация кода в runtime.

</details>

**7. Зачем source generator для JSON?**

<details><summary>Ответ</summary>

Сериализация без рефлексии.

</details>

**8. Какой код у rate limiter по умолчанию?**

<details><summary>Ответ</summary>

`503`.

</details>

**9. Как найти причину роста памяти?**

<details><summary>Ответ</summary>

Метрики GC, дамп (`dotnet-dump`), профиль аллокаций.

</details>

**10. Кто обычно узкое место?**

<details><summary>Ответ</summary>

База и внешние вызовы, а не фреймворк.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| сжатие | `AddResponseCompression` или прокси |
| зависшие запросы | `AddRequestTimeouts` |
| защита от потока запросов | `AddRateLimiter` |
| быстрый старт | Native AOT |

## Связанные материалы

- [19 · Наблюдаемость](../19-deployment-and-observability/overview.ru.md)

## Источники

- [ASP.NET Core: Native AOT](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/native-aot?view=aspnetcore-11.0)
- [.NET: Diagnostic tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/)
