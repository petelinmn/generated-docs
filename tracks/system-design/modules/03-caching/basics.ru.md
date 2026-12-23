---
title: "Кэширование: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 03-caching
part: 1
tags: [caching, cache-aside, ttl, hybridcache, stampede, invalidation]
versions: ".NET 11, C# 15, Microsoft.Extensions.Caching.Hybrid 11.0.1 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Кэширование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Масштабирование и балансировка](../02-scalability-and-load-balancing/basics.ru.md), async/await, DI в .NET · **Время:** ~2 ч

## О чём этот модуль

После [модуля 02](../02-scalability-and-load-balancing/basics.ru.md) экземпляры приложения мессенджера можно добавлять сколько угодно, но все они ходят в одну базу данных, которая масштабируется хуже. Значительная часть запросов при этом одинакова: профиль популярного пользователя, список чатов, справочник. Читать их из базы каждый раз расточительно. Решение — **кэш**: быстрое временное хранилище недавно прочитанных данных.

Модуль отвечает на вопросы:

1. **Где бывает кэш** и чем отличаются его уровни.
2. **Как приложение работает с кэшем**: паттерн cache-aside, срок жизни записей, инвалидация.
3. **Что идёт не так**: устаревшие данные и лавина запросов при пустом кэше (cache stampede), а также как их ограничить с помощью `HybridCache`.

После модуля можно реализовать кэширование цены или профиля с сроком жизни и сбросом после записи, объяснить, откуда берётся устаревшее значение, и защититься от лавины одинаковых запросов. Следующий шаг — [хранение данных](../04-data-storage/basics.ru.md): что стоит за кэшем и как выбрать хранилище.

## Что такое кэш и где он бывает

Аналогия: повар держит самые частые ингредиенты на рабочем столе, а остальные берёт из кладовой. Стол мал, но обращение к нему быстрее; кладовая вместительна, но дальше. Если 99% запросов обслуживает кэш, то при 10 000 запросов в секунду до базы доходит только 100. Но верно и обратное: когда кэш отказывает или очищен, база внезапно получает все 10 000, и система может не выдержать.

| Где | Что кэширует | Кто управляет |
|---|---|---|
| Браузер | ответы HTTP | заголовки `Cache-Control` |
| CDN и прокси | статику и публичные ответы | заголовки и настройки CDN |
| Память приложения (L1) | объекты | код приложения |
| Распределённый кэш (L2), например [Redis](../../../redis/overview.ru.md) | сериализованные значения | код приложения |
| База данных | страницы данных и индексов | СУБД |

L1 — самый быстрый, но у каждого экземпляра он свой: при нескольких экземплярах один и тот же объект кэшируется несколько раз и может быть в них разным. L2 общий для всех, но дальше — до него идёт сетевой запрос.

```mermaid
flowchart LR
    C[Запрос] --> A[Приложение]
    A -->|1. есть?| K[(Кэш)]
    K -->|попадание: значение| A
    K -.->|промах| A
    A -->|2. прочитать| D[(База данных)]
    A -->|3. положить в кэш с TTL| K
```

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект и подключите пакеты:

```bash
dotnet new console -o caching
cd caching
dotnet add package Microsoft.Extensions.Caching.Hybrid
dotnet add package Microsoft.Extensions.DependencyInjection
```

Файлы `Ex01_CacheAside.cs` и `Ex04_HybridCache.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты к ним — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям.

## Cache-aside

В паттерне **cache-aside** («кэш сбоку») кэшем управляет само приложение: при чтении оно сначала смотрит в кэш; при **промахе** (miss — записи нет) читает из базы и кладёт результат в кэш; при **попадании** (hit) база не затрагивается. После записи приложение удаляет запись из кэша, чтобы следующее чтение взяло свежее значение.

**TTL** (time to live) — срок, по истечении которого запись считается отсутствующей. Время берётся из `TimeProvider`: так программа (и тесты) может «передвинуть часы», а не ждать минуты.

Файл `Ex01_CacheAside.cs`:

```csharp
// Example: cache-aside with TTL, and invalidation after a write.
// Module: system-design/03-caching (basics)
// Tests: dotnet test --filter "FullyQualifiedName~CacheAside"
using System.Collections.Concurrent;

namespace CachingDesign.Examples;

public sealed class TtlCache<TKey, TValue>(TimeProvider clock) where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, (TValue Value, DateTimeOffset ExpiresAt)> _entries = new();

    public bool TryGet(TKey key, out TValue value)
    {
        if (_entries.TryGetValue(key, out var e) && clock.GetUtcNow() < e.ExpiresAt)
        {
            value = e.Value;
            return true;
        }
        value = default!;
        return false;
    }

    public void Set(TKey key, TValue value, TimeSpan ttl) => _entries[key] = (value, clock.GetUtcNow() + ttl);

    public void Remove(TKey key) => _entries.TryRemove(key, out _);
}

public sealed class ProductStore
{
    private readonly ConcurrentDictionary<int, decimal> _prices = new();
    public int Reads { get; private set; }

    public decimal Read(int id) { Reads++; return _prices.GetValueOrDefault(id); }
    public void Write(int id, decimal price) => _prices[id] = price;
}

public sealed class PriceService(ProductStore store, TtlCache<int, decimal> cache)
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public decimal GetPrice(int id)
    {
        if (cache.TryGet(id, out decimal cached)) return cached;
        decimal price = store.Read(id);
        cache.Set(id, price, Ttl);
        return price;
    }

    public void SetPrice(int id, decimal price)
    {
        store.Write(id, price);
        cache.Remove(id); // delete, do not update: concurrent writers could leave the older value
    }
}
```

- `TtlCache` — потокобезопасный словарь, в котором каждая запись хранит время истечения.
- `ProductStore` изображает базу данных и считает обращения к ней (`Reads`).
- `PriceService` реализует cache-aside: `GetPrice` читает через кэш, `SetPrice` пишет в базу и **удаляет** запись, а не обновляет: при двух одновременных записях обновление могло бы оставить в кэше более старое значение.

Начало `Program.cs`:

```csharp
using CachingDesign.Examples;
using Microsoft.Extensions.DependencyInjection;

// A clock that tests (and this demo) can move forward.
var clock = new ManualClock();
var store = new ProductStore();
var service = new PriceService(store, new TtlCache<int, decimal>(clock));

// 1. Cache-aside: the first read goes to the store, the second is a hit.
store.Write(1, 100m);
Console.WriteLine($"read 1: {service.GetPrice(1)}, store reads = {store.Reads}");
Console.WriteLine($"read 2: {service.GetPrice(1)}, store reads = {store.Reads}");

// 2. A write through the service invalidates the cache.
service.SetPrice(1, 120m);
Console.WriteLine($"after SetPrice: {service.GetPrice(1)}, store reads = {store.Reads}");

// 3. A write that bypasses the service leaves a stale value until the TTL expires.
store.Write(1, 150m);
Console.WriteLine($"after a direct write: {service.GetPrice(1)} (stale)");
clock.Advance(TimeSpan.FromMinutes(5));
Console.WriteLine($"after the TTL: {service.GetPrice(1)}, store reads = {store.Reads}");
```

В конец файла добавьте часы, которыми управляет программа:

```csharp
sealed class ManualClock : TimeProvider
{
    private DateTimeOffset _now = DateTimeOffset.UnixEpoch;
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan by) => _now += by;
}
```

```text
read 1: 100, store reads = 1
read 2: 100, store reads = 1
after SetPrice: 120, store reads = 2
after a direct write: 120 (stale)
after the TTL: 150, store reads = 3
```

Разбор:

- Первое чтение — промах: `store reads = 1`. Второе — попадание: число обращений к базе не выросло, хотя запрос ушёл.
- `SetPrice(1, 120m)` записал в базу и удалил запись из кэша; следующее чтение снова промах (`store reads = 2`) и вернуло 120.
- Прямая запись в базу в обход сервиса (`store.Write(1, 150m)`) кэш не заметил: он продолжает отдавать **устаревшее** значение 120. Так бывает, когда базу меняют другой сервис, скрипт или администратор.
- Только после истечения TTL (пять минут) запись пропала, и чтение дало актуальные 150. TTL — страховка на случай пропущенной инвалидации: он ограничивает, как долго значение может быть устаревшим.

Отсюда формула выбора TTL: чем дороже устаревшее значение (цена товара), тем короче срок; чем реже данные меняются (справочник стран), тем он может быть длиннее. «Инвалидация кэша» — удаление записей при изменении данных — сложна тем, что нужно знать, *кто* ещё может изменить данные.

## Лавина запросов (cache stampede)

Что происходит, когда популярная запись отсутствует (истёк TTL или кэш перезапущен), а запросов много? Если каждый из них видит промах, **все** одновременно идут в базу за одним и тем же. Это и есть cache stampede: база получает сотни одинаковых тяжёлых запросов вместо одного.

`HybridCache` из пакета `Microsoft.Extensions.Caching.Hybrid` защищает от этого: он объединяет L1 (память процесса) и необязательный L2 (распределённый кэш), выполняет cache-aside одним вызовом и **объединяет параллельные промахи** одного ключа в одну загрузку. Ещё он умеет сбрасывать записи по **тегу**: ключам можно назначить метку и убрать все записи с ней сразу.

Файл `Ex04_HybridCache.cs`:

```csharp
// Example: HybridCache coalesces concurrent misses and invalidates by tag.
// Module: system-design/03-caching (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Hybrid"
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace CachingDesign.Examples;

public static class HybridCacheFactory
{
    public static ServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddHybridCache(o => o.DefaultEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromMinutes(5),           // overall (L2) lifetime
            LocalCacheExpiration = TimeSpan.FromMinutes(1), // in-process (L1) lifetime
        });
        return services.BuildServiceProvider();
    }
}

public sealed class CatalogService(HybridCache cache)
{
    private int _loads;
    public int Loads => _loads;

    public ValueTask<string> GetNameAsync(int id, Task gate, CancellationToken ct = default) =>
        cache.GetOrCreateAsync(
            $"product:{id}",
            async _ =>
            {
                Interlocked.Increment(ref _loads);
                await gate; // stands in for a slow database query
                return $"Product {id}";
            },
            tags: ["products"],
            cancellationToken: ct);

    public ValueTask InvalidateAllAsync(CancellationToken ct = default) => cache.RemoveByTagAsync("products", ct);
}
```

`Expiration` задаёт общее время жизни записи (в L2), `LocalCacheExpiration` — время в L1; в L1 оно короче, чтобы экземпляры быстрее подхватывали изменения. Лямбда в `GetOrCreateAsync` вызывается только при промахе; `await gate` изображает медленный запрос к базе. Продолжение `Program.cs`:

```csharp
// 4. A stampede: ten concurrent misses of one key all go to the slow store.
var cache = new TtlCache<int, string>(clock);
int loads = 0;
async Task<string> NaiveGet(int id)
{
    if (cache.TryGet(id, out var hit)) return hit;
    Interlocked.Increment(ref loads);
    await Task.Delay(100); // a slow database query
    cache.Set(id, $"Product {id}", TimeSpan.FromMinutes(5));
    return $"Product {id}";
}
await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => NaiveGet(7)));
Console.WriteLine($"naive cache-aside, 10 concurrent callers: {loads} loads");

// 5. HybridCache loads once for the same ten callers.
using var provider = HybridCacheFactory.Build();
var catalog = new CatalogService(provider.GetRequiredService<Microsoft.Extensions.Caching.Hybrid.HybridCache>());
var gate = Task.Delay(100);
await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => catalog.GetNameAsync(7, gate).AsTask()));
Console.WriteLine($"HybridCache, 10 concurrent callers: {catalog.Loads} load");
await catalog.InvalidateAllAsync();
await catalog.GetNameAsync(7, Task.CompletedTask);
Console.WriteLine($"after RemoveByTag: {catalog.Loads} loads");
```

```text
naive cache-aside, 10 concurrent callers: 10 loads
HybridCache, 10 concurrent callers: 1 load
after RemoveByTag: 2 loads
```

Разбор:

- Простая реализация cache-aside при десяти одновременных запросах одного ключа сделала **десять** обращений к «базе»: до того как первый запрос положил значение в кэш, остальные уже получили промах.
- `HybridCache` на тех же десяти вызовах загрузил значение **один раз**: остальные девять ждали результат первого.
- `RemoveByTagAsync("products")` сделал недействительными все записи с этим тегом, и следующий вызов снова вызвал загрузку (`2 loads`). Так сбрасывают сразу всю группу данных после массового изменения.

Объединение промахов работает внутри одного процесса. В кластере из многих экземпляров каждый может загрузить значение самостоятельно, поэтому от лавины при перезапуске всего кэша защищаются ещё и разбросом TTL и прогревом — они разобраны в [продвинутой теории](advanced.ru.md#cache-stampede).

## Когда использовать

| Ситуация | Подходит ли кэш |
|---|---|
| Данные читаются часто и меняются редко (профили, справочники, каталог) | подходит, TTL от минут до часов |
| Результат дорого считать (агрегат, отчёт) | подходит, с явной инвалидацией |
| Данные должны быть строго актуальными (остаток на счёте при списании) | не подходит: читайте из источника, а кэш — только для показа |
| Уникальные запросы без повторов | не подходит: промахи будут всегда, кэш только добавит работы |
| Записи в сотни мегабайт | осторожно: вытеснит остальное, лучше объектное хранилище и CDN |

| Вариант | Скорость | Общий для экземпляров | Когда брать |
|---|---|---|---|
| L1: память приложения (`IMemoryCache`) | самый быстрый | нет | небольшие данные, допустимо расхождение между экземплярами |
| L2: [Redis](../../../redis/overview.ru.md) | сетевой запрос | да | общие данные, сессии, счётчики |
| `HybridCache` (L1 + L2) | быстрый для горячих ключей | да (через L2) | универсальный выбор в .NET, нужна защита от лавины |
| HTTP-кэш и CDN | не доходит до сервера | да | публичные ответы и статика ([продвинутая теория](advanced.ru.md#http-кэширование)) |
| Кэш запросов в самой БД | зависит от СУБД | да | не заменяет кэш приложения |

Как кэшировать конкретно в ASP.NET Core — в [рецепте](../../../csharp/recipes/caching/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Измените TTL в <code>PriceService</code> на 10 секунд и сдвиньте часы на 11 секунд вместо 5 минут. Что изменится в выводе?</summary>

Последняя строка по-прежнему покажет 150 и `store reads = 3`: запись истекла после 10 секунд. Устаревшее значение 120 живёт теперь не 5 минут, а 10 секунд: короткий TTL уменьшает время устаревания, но увеличивает число обращений к базе.

</details>

<details>
<summary>2. Замените в <code>SetPrice</code> удаление на <code>cache.Set(id, price, Ttl)</code>. Какую проблему это создаёт при двух одновременных записях?</summary>

Два писателя могут записать в базу значения A и B, а в кэш — в обратном порядке: в базе окажется B, а в кэше A, и несоответствие продержится до конца TTL. Удаление записи безопаснее: следующее чтение само возьмёт актуальное значение из базы.

</details>

<details>
<summary>3. Почему в примере с лавиной у <code>HybridCache</code> загрузка вызвалась один раз, а у простого cache-aside — десять?</summary>

Простой вариант проверяет кэш, а потом идёт в базу: между этими шагами проходит время, и все десять вызовов успевают увидеть пустой кэш. `HybridCache` ведёт список загрузок «в полёте» по ключу и присоединяет новых вызывающих к уже идущей загрузке.

</details>

## Типичные ошибки новичков

- ❌ Кэш без TTL → ✅ всегда ограничивать срок: он страхует от пропущенной инвалидации.
- ❌ Ключ без части входных данных (язык, пользователь, версия API) → ✅ всё, что влияет на результат, входит в ключ, иначе один пользователь получит данные другого.
- ❌ Сначала инвалидировать кэш, затем писать в базу → ✅ сначала запись, затем удаление: иначе параллельное чтение положит в кэш старое значение.
- ❌ Считать кэш хранилищем → ✅ система должна пережить его очистку, а данные — храниться в источнике.
- ❌ Кэшировать данные, которые должны быть строго актуальны → ✅ читать из источника.
- ❌ Не считать долю попаданий → ✅ мерить hit ratio: кэш с низкой долей попаданий только добавляет задержку.

## Итоги

- Кэш хранит недавно прочитанное быстрее, чем источник; бывает в браузере, CDN, памяти приложения (L1), распределённый (L2) и в самой базе.
- В cache-aside приложение читает через кэш, при промахе берёт из источника и кладёт с TTL, а после записи удаляет запись.
- TTL ограничивает время устаревания: кэш отдаёт старое значение, если данные меняют в обход сервиса.
- Лавина запросов возникает, когда много вызовов одновременно получают промах; `HybridCache` объединяет их в одну загрузку и умеет сбрасывать записи по тегу.
- Кэш не подходит для строго актуальных данных и для запросов без повторов.

**Дальше:** кэш снимает с хранилища часть чтений, но запись и хранение остаются на нём. Какие бывают хранилища и как выбрать подходящее — в [модуле 04 · Хранение данных](../04-data-storage/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — стратегии записи, вытеснение, защита от лавины
- До этого: [02 · Масштабирование и балансировка](../02-scalability-and-load-balancing/basics.ru.md)
- Следующий модуль: [04 · Хранение данных](../04-data-storage/basics.ru.md)
- Аналог: [Redis](../../../redis/overview.ru.md), [Рецепт кэширования в ASP.NET Core](../../../csharp/recipes/caching/overview.ru.md)

## Источники

- [HybridCache в ASP.NET Core](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid)
- [Паттерн Cache-Aside](https://learn.microsoft.com/azure/architecture/patterns/cache-aside)
