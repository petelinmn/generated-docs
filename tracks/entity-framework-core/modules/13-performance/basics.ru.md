---
title: "Производительность: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 13-performance
part: 2
tags: [ef-core, performance, tosquerystring, projection, asnotracking, round-trips]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md), [07 · Загрузка связанных данных](../07-loading-related-data/basics.ru.md), [08 · Отслеживание изменений](../08-change-tracking/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Приложение с EF Core почти всегда сначала работает правильно, а уже потом оказывается медленным. Причины чаще всего не в самом EF Core, а в том, сколько запросов отправлено, сколько данных они принесли и что контекст делает с каждой строкой. В предыдущих модулях эти причины уже встречались поодиночке: проекции ([модуль 03](../03-querying-with-linq/basics.ru.md)), `AsNoTracking` ([модуль 08](../08-change-tracking/basics.ru.md)), N+1 ([модуль 07](../07-loading-related-data/basics.ru.md)). Этот модуль собирает их в порядок действий: сначала измерить, потом читать меньше, потом обращаться к базе реже.

Модуль отвечает на вопросы:

1. **Как увидеть SQL и цену запроса** до оптимизации.
2. **Как читать только нужное**: проекция вместо сущности.
3. **Когда отключать трекер.**
4. **Как считать обращения к базе** и находить лишние.
5. **Почему фильтровать нужно в базе**, а не в памяти.

После модуля можно найти типичные причины медленных запросов и устранить их без специальных инструментов. Следующий шаг — [тестирование](../14-testing/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) и модель магазина: [code/Examples/Shop.cs](code/Examples/Shop.cs) (полностью показана в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка)). Положите `Shop.cs` и `Ex02_Analyze.cs` рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Каждый пример получает свежую базу. Примеры работают на небольшой тестовой базе, поэтому вместо секундомера в них считаются команды и столбцы: эти числа детерминированы и не зависят от машины.

## Порядок оптимизации

Аналогия: врач не лечит «на всякий случай», а сначала ставит диагноз. Оптимизация без измерений часто ускоряет не то место, а код усложняет. У запросов к базе всего три рычага, и они идут в порядке отдачи:

```mermaid
flowchart LR
    M["1. Измерить:<br/>какой SQL, сколько команд"] --> A["2. Меньше команд:<br/>убрать N+1, агрегаты в базе"]
    A --> B["3. Меньше данных:<br/>проекция, фильтр в базе"]
    B --> C["4. Меньше работы EF:<br/>AsNoTracking"]
```

На реальных базах первым делом смотрят **число обращений** (каждое — сетевой круг, как правило, единицы миллисекунд), затем **объём данных** (лишние столбцы и строки), а затем уже накладные расходы самого EF Core.

## Сначала измерить

Файл `Ex02_Analyze.cs`:

```csharp
// Example: looking at the SQL and at what a query costs, without a stopwatch.
// Module: entity-framework-core/13-performance (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Analyze
{
    // ToQueryString shows the SQL without running the query.
    public static string QueryString(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int min = 10;
        return context.Products.Where(p => p.Stock > min).OrderBy(p => p.Name).Select(p => p.Name).ToQueryString();
    }

    // A projection reads only the needed columns; an entity reads them all.
    public static (string entity, string projection) ColumnsRead(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        static string Select(string sql)
        {
            int from = sql.IndexOf("FROM", StringComparison.Ordinal);
            return sql[sql.IndexOf("SELECT", StringComparison.Ordinal)..from].Replace("SELECT", "").Trim().Replace("\"p\".", "").Replace("\"", "");
        }
        return (Select(context.Products.ToQueryString()), Select(context.Products.Select(p => new { p.Name, p.Price }).ToQueryString()));
    }

    // Tracking costs: tracked queries keep every entity, no-tracking ones keep nothing.
    public static (int tracked, int noTracking) TrackerFootprint(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        _ = a.Products.ToList();
        using ShopContext b = db.CreateContext();
        _ = b.Products.AsNoTracking().ToList();
        return (a.ChangeTracker.Entries().Count(), b.ChangeTracker.Entries().Count());
    }

    // The N+1 pattern shows up as a command count: every extra query is a round trip.
    public static (int perOrderCommands, int singleCommands) RoundTrips(ShopDatabase db)
    {
        int Count(Action<ShopContext> action)
        {
            int n = 0;
            using ShopContext c = db.CreateContext(_ => n++);
            action(c);
            return n;
        }

        int perOrder = Count(c =>
        {
            foreach (Order o in c.Orders.ToList())
            {
                _ = c.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity);
            }
        });
        int single = Count(c => _ = c.Orders.Select(o => o.Lines.Sum(l => l.Quantity)).ToList());
        return (perOrder, single);
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh()) Console.WriteLine(Analyze.QueryString(db));
```

```text
.param set @min 10

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE "p"."Stock" > @min
ORDER BY "p"."Name"
```

`ToQueryString()` показывает SQL, не выполняя запрос. Переменная `min` ушла параметром `@min` (строка `.param set` — это пометка вывода, а не SQL), а в `SELECT` только один столбец, потому что запрос заканчивается проекцией `Select(p => p.Name)`. Для запросов, которые уже выполнились, смотрите лог команд (`LogTo`, как в `Shop.cs`): он показывает фактические команды и время.

## Читайте только нужное

Сущность читает все столбцы таблицы. Проекция — только перечисленные:

```csharp
using (var db = Fresh())
{
    var (entity, projection) = Analyze.ColumnsRead(db);
    Console.WriteLine($"Product: {entity}\nSelect(Name, Price): {projection}");
}
```

```text
Product: Id, CategoryId, Name, Price, Stock
Select(Name, Price): Name, Price
```

В таблице из пяти столбцов разница мала, но у реальных сущностей десятки столбцов, а некоторые хранят длинный текст или бинарные данные. Список заказов на экране не требует тела письма и вложений. Правило: для списков и отчётов используйте проекцию в DTO или анонимный тип; сущность нужна, когда вы будете её менять.

## AsNoTracking

Каждая сущность из отслеживаемого запроса получает запись в трекере ([модуль 08](../08-change-tracking/basics.ru.md)): это память и время.

```csharp
using (var db = Fresh()) Console.WriteLine(Analyze.TrackerFootprint(db));
```

```text
(6, 0)
```

После чтения шести товаров обычный запрос оставил в трекере 6 записей, запрос с `AsNoTracking()` — ни одной. Для запросов «только чтение» добавляйте `AsNoTracking()`; для всего сервиса можно переключить режим по умолчанию. На тысячах строк разница заметна и по скорости, и по памяти.

## Число обращений к базе

Каждая команда — сетевой круг до базы, и цикл с запросом на каждой итерации превращает один запрос в десятки и сотни ([N+1, модуль 07](../07-loading-related-data/basics.ru.md)).

```csharp
using (var db = Fresh()) Console.WriteLine(Analyze.RoundTrips(db));
```

```text
(6, 1)
```

Вариант с циклом (`foreach` по заказам и запрос позиций для каждого) отправил `6` команд: один запрос заказов и по одному на каждый из пяти. Вариант `Orders.Select(o => o.Lines.Sum(l => l.Quantity))` — одну: подсчёт сделала база. Для 5 заказов разница незаметна, для 5000 заказов это 5001 обращение вместо одного. Метод `RoundTrips` считает команды через журнал контекста, поэтому проверка не зависит от скорости машины: именно так лишние запросы ловят в тестах ([модуль 14](../14-testing/basics.ru.md)).

## Вынесите работу на сервер

Фильтрация, сортировка, агрегаты и `Count` должны выполняться в базе, а не после `ToList()`. Разница хорошо видна на числе загруженных объектов:

```csharp
using var db = Fresh();

using var client = db.CreateContext();
int a = client.Products.ToList().Where(p => p.Stock > 10).Count();
Console.WriteLine($"client filter: loaded {client.ChangeTracker.Entries().Count()} entities, result {a}");

using var server = db.CreateContext();
int b = server.Products.Where(p => p.Stock > 10).Count();
Console.WriteLine($"server filter: {server.ChangeTracker.Entries().Count()} entities, result {b}");
```

```text
client filter: loaded 6 entities, result 2
server filter: 0 entities, result 2
```

Результат одинаков, цена разная. `ToList()` вытянул в память всю таблицу и фильтровал уже в C# (6 загруженных объектов), а `Where` перед `Count` превратился в `SELECT COUNT(*) ... WHERE "p"."Stock" > 10`: база прислала единственное число. На таблице из миллиона строк первый вариант — это миллион объектов в памяти. Аналогично `Any()` быстрее и дешевле, чем `Count() > 0`: он переводится в `SELECT EXISTS (...)` и останавливается на первой найденной строке, а `Count` считает все.

Если нужен только кусок результата (страница списка), берут `Skip`/`Take`, и ограничение тоже уходит в SQL (`LIMIT`/`OFFSET` или `OFFSET ... FETCH`). Пагинацию, устойчивую к росту номера страницы, разбирает [экспертная теория](expert.ru.md#пагинация), кэш запросов — [продвинутая](advanced.ru.md).

## Что считать медленным запросом

«Медленно» зависит от нагрузки: запрос на 50 мс, который выполняется раз в сутки, безразличен, а на 5 мс, который вызывается тысячу раз в секунду, — критичен. Поэтому сначала выясняют, какие запросы самые частые и самые тяжёлые, и берутся за них. Полезные источники сведений: журнал команд EF Core (`LogTo`, как в `Shop.cs`) с временем выполнения каждой команды, статистика самой СУБД (например, `pg_stat_statements` в PostgreSQL) и мониторинг приложения. Оптимизировать стоит по результатам таких измерений на данных, близких к рабочим: на тестовой базе из шести строк любой запрос быстрый, а проблемы N+1 и лишних столбцов проявляются только на объёме.

## Когда использовать

| Симптом | Что проверить |
|---|---|
| Страница грузится дольше, чем растёт число записей | N+1: считайте команды, добавьте `Include` или агрегат |
| Запрос тянет много данных, из которых нужна малая часть | проекция `Select` |
| Большие выборки «только показать» | `AsNoTracking()` |
| `ToList()` в начале цепочки, а фильтр после | перенести `Where`/`Count`/`Any` до `ToList()` |
| Запрос выполняется долго, SQL выглядит разумно | индексы и план запроса ([экспертная теория](expert.ru.md)) |
| Один и тот же запрос выполняется очень часто | скомпилированные запросы ([продвинутая теория](advanced.ru.md)) |

| Рычаг | Что экономит | Цена |
|---|---|---|
| Меньше команд (убрать N+1) | сетевые круги | запрос становится сложнее |
| Проекция | трафик, память | нет сущности: изменить через неё нельзя |
| `AsNoTracking` | память и время трекера | изменения не сохраняются |
| Фильтр в базе | трафик и память | нужен перевод в SQL (не всё переводится) |
| Индекс | время запроса | замедляет запись, занимает место |

Принципы общие для любой базы: [SQL](../../../sql/overview.ru.md) подробно объясняет планы запросов и индексы, а [PostgreSQL](../../../postgresql/overview.ru.md) показывает `EXPLAIN` на живой базе.

## Попробуйте сами

<details>
<summary>1. Сколько команд отправит <code>RoundTrips</code>, если в базе 50 заказов?</summary>

`51` для варианта с циклом (1 + 50) и `1` для варианта с агрегатом. Число команд растёт вместе с числом заказов в первом случае и остаётся постоянным во втором.

</details>

<details>
<summary>2. Что покажет <code>ToQueryString()</code> для запроса с <code>AsNoTracking()</code>?</summary>

Тот же SQL: отслеживание — настройка материализации в памяти, а не части запроса. `AsNoTracking` не меняет текст команды, а лишь отказывается от записей в трекере.

</details>

<details>
<summary>3. Почему <code>products.Where(p =&gt; p.Stock &gt; 10).Count()</code> лучше, чем <code>products.ToList().Count(p =&gt; p.Stock &gt; 10)</code>?</summary>

В первом случае база считает строки и возвращает одно число; во втором в память загружаются все товары, и лишь потом считается результат. Поведение одинаковое, цена разная.

</details>

## Типичные ошибки новичков

- ❌ Оптимизировать без измерений → ✅ сначала `ToQueryString()`, лог команд и счётчик обращений.
- ❌ `ToList()` в начале цепочки, фильтр после → ✅ фильтры, сортировка и агрегаты — до материализации.
- ❌ Запрос в цикле → ✅ один запрос с `Include`, проекцией или агрегатом.
- ❌ Загружать сущность целиком ради двух полей → ✅ проекция.
- ❌ Оставлять трекер в запросах «только чтение» → ✅ `AsNoTracking()`.
- ❌ `Count() > 0` для проверки наличия → ✅ `Any()`.

## Итоги

- Оптимизация начинается с измерения: `ToQueryString()`, лог команд, счётчик обращений.
- Рычаги по порядку отдачи: меньше команд, меньше данных, меньше работы трекера.
- Проекция читает только нужные столбцы; `AsNoTracking` убирает записи трекера.
- Фильтры, сортировка и агрегаты выполняются в базе: `ToList()` в начале цепочки тянет всю таблицу.
- Число команд — детерминированная метрика, которую удобно проверять тестами.

**Дальше:** как проверить такой код автоматическими тестами и на какой базе их запускать — в [тестировании](../14-testing/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — кэш запросов, скомпилированные запросы
- До этого: [12 · Сырой SQL](../12-raw-sql/basics.ru.md)
- Следующий модуль: [14 · Тестирование](../14-testing/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL](../../../sql/overview.ru.md)

## Источники

- [Efficient Querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Performance Diagnosis](https://learn.microsoft.com/en-us/ef/core/performance/performance-diagnosis)
