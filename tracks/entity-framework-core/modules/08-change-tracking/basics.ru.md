---
title: "Отслеживание изменений: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, asnotracking, identity-resolution, find, reload]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Отслеживание изменений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Сохранение данных](../04-saving-data/basics.ru.md), [07 · Загрузка связанных данных](../07-loading-related-data/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-saving-data/basics.ru.md) контекст «знал», какие объекты изменены, и `SaveChanges` отправлял только нужные команды. За это отвечает *трекер изменений* (change tracker) — часть `DbContext`, которая хранит все загруженные и добавленные объекты вместе с их исходными значениями. Этот модуль открывает трекер: что в нём лежит, какие правила он вводит (один объект на строку) и когда его стоит отключить.

Модуль отвечает на вопросы:

1. **Что именно хранит трекер** и как это увидеть.
2. **Почему повторный запрос возвращает тот же объект** и не затирает несохранённые правки.
3. **Чем `Find` отличается от запроса.**
4. **Когда использовать `AsNoTracking`** и что при этом перестаёт работать.
5. **Как перечитать объект из базы** (`Reload`).

После модуля можно управлять тем, что отслеживается, и объяснить, почему данные в памяти иногда расходятся с базой. Следующий шаг — [конкурентность](../09-concurrency/basics.ru.md): что делать, когда расхождение возникло из-за другого пользователя.

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) и модель магазина из [модуля 03](../03-querying-with-linq/basics.ru.md#подготовка): файл `Shop.cs` — [code/Examples/Shop.cs](code/Examples/Shop.cs). Положите `Shop.cs`, `Ex02_Identity.cs` и `Ex04_NoTracking.cs` рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Каждый пример получает свежую базу (`new ShopDatabase()`). В тестовых данных 6 товаров; товар `Robot` стоит `25`.

## Трекер как рабочий стол

Аналогия: стол редактора. Каждая рукопись, взятая из архива, кладётся на стол вместе с её копией «как было». Редактор правит рукопись, а в конце дня сравнивает правки с копиями и решает, что отправить в архив. Трекер — это стол: для каждой загруженной сущности он хранит *запись* (`EntityEntry`) с состоянием и снимком исходных значений. На сравнении текущего значения с исходным построено всё, что делает `SaveChanges`.

```mermaid
flowchart LR
    DB[("База")] -- "запрос" --> R["Объект"]
    R --> T["Трекер:<br/>объект + исходные значения + состояние"]
    T -- "SaveChanges:<br/>сравнить и отправить разницу" --> DB
```

Файл `Ex02_Identity.cs`:

```csharp
// Example: the tracker, identity resolution and what lives in ChangeTracker.Entries().
// Module: entity-framework-core/08-change-tracking (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Identity
{
    // Every entity returned by a tracking query is registered in the tracker.
    public static (int tracked, int noTracking) EntriesAfterQuery(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        _ = a.Products.ToList();
        using ShopContext b = db.CreateContext();
        _ = b.Products.AsNoTracking().ToList();
        return (a.ChangeTracker.Entries().Count(), b.ChangeTracker.Entries().Count());
    }

    // Identity resolution: the same row is always the same object within one context.
    public static (bool sameInstance, bool otherContext) SameRowTwice(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        Product first = a.Products.Single(p => p.Name == "Robot");
        Product second = a.Products.Single(p => p.Name == "Robot");
        using ShopContext b = db.CreateContext();
        Product third = b.Products.Single(p => p.Name == "Robot");
        return (ReferenceEquals(first, second), ReferenceEquals(first, third));
    }

    // A tracking query does not overwrite values you already changed in memory.
    public static (decimal price, decimal original) QueryDoesNotOverwrite(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 99m;
        Product again = context.Products.Single(p => p.Name == "Robot");
        return (again.Price, context.Entry(again).Property(p => p.Price).OriginalValue);
    }

    // Find looks in the tracker first: the second call sends no command.
    public static int FindCommands(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        _ = context.Products.Find(1);
        _ = context.Products.Find(1);
        return commands;
    }

    public static Dictionary<EntityState, int> StatesAfterEdits(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        List<Product> products = context.Products.OrderBy(p => p.Id).ToList();
        products[0].Price += 1;
        context.Products.Remove(products[1]);
        context.Products.Add(new Product { Name = "New", CategoryId = 1 });
        context.ChangeTracker.DetectChanges();
        return context.ChangeTracker.Entries().GroupBy(e => e.State).ToDictionary(g => g.Key, g => g.Count());
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh())
{
    Console.WriteLine(Identity.EntriesAfterQuery(db));
    Console.WriteLine(Identity.SameRowTwice(db));
    Console.WriteLine(Identity.QueryDoesNotOverwrite(db));
    Console.WriteLine(Identity.FindCommands(db));
    var states = Identity.StatesAfterEdits(db);
    Console.WriteLine(string.Join(", ", states.OrderBy(k => k.Key).Select(k => $"{k.Key}: {k.Value}")));
}
```

```text
(6, 0)
(True, False)
(99, 25.0)
1
Unchanged: 4, Deleted: 1, Modified: 1, Added: 1
```

Разбор по строкам:

- `(6, 0)`: после обычного запроса в трекере 6 записей по числу товаров; запрос с `AsNoTracking()` не оставил ни одной.
- `(True, False)`: **идентичность**. Внутри одного контекста строка таблицы — один объект: два запроса про `Robot` вернули ссылку на один и тот же экземпляр (`True`). Второй запрос всё равно ходит в базу, но видит, что объект с таким ключом уже есть, и возвращает его. В другом контексте объект другой (`False`): трекер у каждого контекста свой.
- `(99, 25.0)`: следствие идентичности. После `robot.Price = 99m` повторное чтение вернуло тот же объект с ценой `99`, а исходное значение в трекере осталось `25`. **Повторный запрос не перезаписывает несохранённые изменения** и не обновляет объект данными из базы.
- `1`: `Find(1)` сначала ищет объект в трекере и идёт в базу, только если его там нет. Два вызова — одна команда. `Find` работает только по ключу; запрос по другому свойству всегда идёт в базу.
- `Unchanged: 4, Deleted: 1, Modified: 1, Added: 1`: загружено 6 товаров, у одного изменена цена, один удалён, один добавлен. Состояния определил `DetectChanges` (вызывается автоматически перед `SaveChanges` и по запросу); по этому набору `SaveChanges` строит `INSERT`, `UPDATE` и `DELETE`. Состояния описаны в [модуле 04](../04-saving-data/basics.ru.md#состояния-сущности).

Увидеть содержимое трекера можно без кода: `context.ChangeTracker.DebugView.ShortView` печатает строку на каждую запись, например `Product {Id: 3} Modified FK {CategoryId: 2}`.

## Когда трекер замечает изменения

Присваивание `robot.Price = 99m` — обычный код на C#: трекер о нём не получает уведомления. Он узнаёт об изменениях, когда сам сравнивает текущие значения свойств с исходными снимками. Это сравнение (`DetectChanges`) EF Core запускает автоматически перед `SaveChanges()`, перед обращением к `ChangeTracker.Entries()` и в некоторых других местах. Поэтому состояние `Modified` появляется не в момент присваивания, а при следующей проверке, а лишние сравнения в большом графе стоят времени: на тысячах объектов трекер заметно замедляет код. Это ещё одна причина читать данные без отслеживания и держать контекст коротким.

## Перечитать объект: Reload

Идентичность означает, что данные в памяти могут устареть: если другой пользователь изменил строку, повторный запрос объект не обновит. Для этого есть `Reload`:

```csharp
using Examples;

using var db = new ShopDatabase();
using var a = db.CreateContext();
var robot = a.Products.Single(p => p.Name == "Robot");

// Another context changes the same row and saves it.
using (var b = db.CreateContext())
{
    b.Products.Single(p => p.Name == "Robot").Price = 40m;
    b.SaveChanges();
}

Console.WriteLine($"seen {robot.Price}");
a.Products.Single(p => p.Name == "Robot");   // a query does not refresh the object
Console.WriteLine($"after requery {robot.Price}");
a.Entry(robot).Reload();                      // overwrites the values from the database
Console.WriteLine($"after reload {robot.Price}, state {a.Entry(robot).State}");
```

```text
seen 25.0
after requery 25.0
after reload 40.0, state Unchanged
```

Контекст `b` записал `40`, но контекст `a` по-прежнему видит `25`, даже после повторного запроса. `Reload` читает строку заново, заменяет и текущие, и исходные значения и возвращает состояние `Unchanged`: несохранённые правки этого объекта при этом теряются. Что делать, когда два пользователя правят одну строку одновременно, разбирает [следующий модуль](../09-concurrency/basics.ru.md).

## AsNoTracking

Отслеживание стоит памяти (запись и снимок на каждый объект) и времени. Если объекты нужны только для чтения (страница, отчёт, ответ API), трекер не нужен. Метод `AsNoTracking()` отключает его для одного запроса. Выдержка из `Ex04_NoTracking.cs` (файл целиком — [code/Examples/Ex04_NoTracking.cs](code/Examples/Ex04_NoTracking.cs), события трекера — в [продвинутой теории](advanced.ru.md)):

```csharp
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class NoTracking
{
    // Changing an untracked entity does nothing: SaveChanges sees no changes.
    public static (int saved, decimal inDatabase) ChangingUntrackedIsIgnored(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.AsNoTracking().Single(p => p.Name == "Robot");
        robot.Price = 99m;
        int saved = context.SaveChanges();
        using ShopContext fresh = db.CreateContext();
        return (saved, fresh.Products.Single(p => p.Name == "Robot").Price);
    }

    // The context-wide default can be switched: queries then do not track unless asked with AsTracking.
    public static (int plain, int asTracking) DefaultBehavior(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        _ = context.Products.ToList();
        int plain = context.ChangeTracker.Entries().Count();
        _ = context.Products.AsTracking().ToList();
        return (plain, context.ChangeTracker.Entries().Count());
    }
}
```

```csharp
Console.WriteLine(NoTracking.ChangingUntrackedIsIgnored(db));
Console.WriteLine(NoTracking.DefaultBehavior(db));
```

```text
(0, 25.0)
(0, 6)
```

Разбор:

- `(0, 25.0)`: цена объекта из `AsNoTracking` изменена в памяти, но `SaveChanges` вернул `0`, а в базе осталось `25`. Контекст не знает про такой объект и ничего не отправляет, причём без ошибки — это ловушка. Правило: **читаете — без трекера, меняете — с ним**.
- `(0, 6)`: режим можно переключить для всего контекста через `ChangeTracker.QueryTrackingBehavior`. Тогда обычный запрос не отслеживает (`0` записей), а `AsTracking()` включает отслеживание точечно (`6`). Частый приём — контекст «только для чтения» в сервисе отчётов.

У `AsNoTracking` есть цена: без трекера нет идентичности, и один и тот же клиент в десяти заказах материализуется десять раз как десять разных объектов. Если нужно и то и другое, есть `AsNoTrackingWithIdentityResolution()`; сравнение — в [продвинутой теории](advanced.ru.md).

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Прочитать данные и отдать их клиенту (API, отчёт) | `AsNoTracking()` |
| Загрузить, изменить, сохранить | обычный запрос (с трекером) |
| Найти по ключу, возможно уже загруженный | `Find` |
| Данные в памяти могли устареть | `Reload` или новый контекст |
| Сервис целиком только читает | `QueryTrackingBehavior.NoTracking` на контексте |
| Нужно изменить без загрузки | `Update`/`Attach` или `ExecuteUpdate` ([модуль 04](../04-saving-data/basics.ru.md)) |

| Критерий | С трекером | `AsNoTracking` |
|---|---|---|
| Память и время | больше (запись и снимок на объект) | меньше |
| Изменения сохраняются | да | нет |
| Один объект на строку | да | нет (если не `WithIdentityResolution`) |
| Свежесть данных | устаревают, пока не `Reload` | каждый запрос независим |
| Подходит для | команд, изменяющих данные | запросов, читающих данные |

Тот же принцип в других технологиях: Hibernate и JPA называют трекер «первым уровнем кеша» (session cache), а в Dapper трекера нет вообще: что изменено, приходится сообщать самому (сравнение — в [модуле 01](../01-orm-and-dbcontext/basics.ru.md#когда-использовать)).

## Попробуйте сами

<details>
<summary>1. Что вернёт <code>SaveChanges()</code>, если загрузить товар обычным запросом и присвоить его цене то же значение, которое уже стоит?</summary>

`0`. Трекер сравнивает текущее значение с исходным, они равны, объект остаётся `Unchanged`, команда не отправляется.

</details>

<details>
<summary>2. Два вызова <code>Products.Find(1)</code> подряд — сколько команд? А два вызова <code>Products.Single(p =&gt; p.Id == 1)</code>?</summary>

Для `Find` одна команда (второй вызов берёт объект из трекера), для `Single` две: запрос всегда идёт в базу, хотя возвращает тот же объект.

</details>

<details>
<summary>3. Что будет с несохранёнными правками объекта, если вызвать для него <code>Reload()</code>?</summary>

Они потеряются: значения заменятся данными из базы, состояние станет `Unchanged`.

</details>

## Типичные ошибки новичков

- ❌ Менять сущности, загруженные через `AsNoTracking`, и ждать сохранения → ✅ загружайте с трекером или используйте `Update`/`Attach`.
- ❌ Один контекст на всё приложение → ✅ контекст на единицу работы (запрос, операцию): иначе трекер растёт, а данные устаревают.
- ❌ Ждать, что повторный запрос обновит уже загруженный объект → ✅ `Reload` или новый контекст.
- ❌ Использовать `Find` для поиска по не-ключевому полю → ✅ `Find` только по ключу; остальное — запрос.
- ❌ Оставить трекер в запросах «только для чтения» → ✅ `AsNoTracking()`.

## Итоги

- Трекер хранит для каждого объекта состояние и исходные значения; `SaveChanges` отправляет разницу между текущим и исходным.
- В пределах контекста строка таблицы — один объект; повторный запрос не перезаписывает несохранённые изменения.
- `Find` ищет сначала в трекере, потом в базе; `Reload` перечитывает объект из базы.
- `AsNoTracking()` экономит ресурсы, но объекты не сохраняются без отслеживания.
- Правило: чтение — без трекера, изменение — с ним.

**Дальше:** трекер видит только изменения в своём контексте. Что происходит, когда строку одновременно меняет другой пользователь, показывает [конкурентность](../09-concurrency/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — значения свойств, `SetValues`, события
- До этого: [07 · Загрузка связанных данных](../07-loading-related-data/basics.ru.md)
- Следующий модуль: [09 · Конкурентность](../09-concurrency/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)

## Источники

- [Change Tracking in EF Core](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Accessing Tracked Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
