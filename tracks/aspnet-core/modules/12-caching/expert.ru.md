---
title: "Кэширование: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Кэширование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Output caching middleware строит ключ из запроса и правил `VaryBy`, ищет запись в `IOutputCacheStore`; при промахе буферизует ответ и сохраняет. Одновременные запросы одного ключа по умолчанию ждут первый.

```mermaid
flowchart LR
    R[Request] --> K[Key] --> S{In store?}
    S -->|yes| C[Cached response]
    S -->|no| L[Lock per key] --> H[Handler] --> W[Store and send]
```

## Справочник

| Средство | Где лежит | Общий для копий |
|---|---|---|
| `IMemoryCache` | память процесса | нет |
| `IDistributedCache` | внешнее хранилище, `byte[]` | да |
| `HybridCache` | оба уровня | второй уровень |
| output cache | память или Redis | зависит от хранилища |
| HTTP-кэш | клиент, прокси, CDN | — |

В .NET 11 появились `IOutputCachePolicyProvider` для выбора политик кодом и компонент `CacheView` в Blazor.

## Подвохи

### Аутентифицированные запросы не кэшируются

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOutputCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseOutputCache();

var builds = 0;
app.MapGet("/data", () => $"{Interlocked.Increment(ref builds)}").CacheOutput();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/data"));
Console.WriteLine(await http.GetStringAsync("/data"));
http.DefaultRequestHeaders.Authorization = new("Bearer", "x");
Console.WriteLine(await http.GetStringAsync("/data"));
Console.WriteLine(await http.GetStringAsync("/data"));
await app.StopAsync();
```

```text
1
1
2
3
```

Это защита от утечки чужих данных. Обходить её своей политикой можно только когда ответ одинаков для всех.

### GetOrCreate в IMemoryCache не защищает от stampede

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var cache = new MemoryCache(new MemoryCacheOptions());
var builds = 0;
var gate = new TaskCompletionSource();
var calls = Enumerable.Range(0, 5).Select(_ => cache.GetOrCreateAsync("k", async _ =>
{
    Interlocked.Increment(ref builds);
    await gate.Task;
    return 1;
})).ToArray();
gate.SetResult();
await Task.WhenAll(calls);
Console.WriteLine($"builds={builds}");
```

```text
builds=5
```

Все пять вызовов не нашли значение и построили его. `HybridCache` в такой ситуации строит один раз.

## Компромиссы и альтернативы

- Память процесса быстрее всего, но своя у каждой копии.
- Распределённый кэш общий, но это сеть и сериализация.
- CDN разгружает сервер сильнее всего, а инвалидация там самая медленная.

## Вопросы с собеседований

**1. Виды кэша в ASP.NET Core?**

<details><summary>Ответ</summary>

Данные в памяти и распределённые, hybrid, output, HTTP.

</details>

**2. Что такое cache stampede?**

<details><summary>Ответ</summary>

Много запросов одновременно строят одно отсутствующее значение.

</details>

**3. Output и response caching — разница?**

<details><summary>Ответ</summary>

Первый управляется сервером, второй следует заголовкам HTTP.

</details>

**4. Зачем теги?**

<details><summary>Ответ</summary>

Удалять группу записей разом.

</details>

**5. Что такое `ETag`?**

<details><summary>Ответ</summary>

Метка версии ресурса для условных запросов.

</details>

**6. `no-cache` и `no-store`?**

<details><summary>Ответ</summary>

Первое — перепроверять перед использованием, второе — не хранить.

</details>

**7. Что должно входить в ключ?**

<details><summary>Ответ</summary>

Всё, что влияет на результат.

</details>

**8. Чем опасен кэш без ограничения?**

<details><summary>Ответ</summary>

Растёт до исчерпания памяти.

</details>

**9. Как согласовать кэш нескольких копий?**

<details><summary>Ответ</summary>

Общий кэш, короткий срок или рассылка инвалидации.

</details>

**10. Почему нельзя изменять объект из кэша?**

<details><summary>Ответ</summary>

`IMemoryCache` хранит ссылку, изменения увидят все.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| данные, одна копия | `IMemoryCache` |
| данные, несколько копий | `HybridCache` |
| весь ответ | `CacheOutput` |
| экономия трафика | `ETag`, `Cache-Control` |

## Связанные материалы

- [17 · Производительность](../17-performance-and-aot/overview.ru.md)

## Источники

- [ASP.NET Core: In-memory caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/memory?view=aspnetcore-11.0)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
