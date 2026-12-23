---
title: "Сохранение данных: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, change-tracking, entity-state, crud]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Сохранение данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Читать данные из базы умеет любое приложение, но настоящая работа — изменять их: создавать заказы, обновлять цены, удалять устаревшее. В [модуле 01](../01-orm-and-dbcontext/basics.ru.md) `Add` и `SaveChanges` уже записали двух клиентов, а [модуль 03](../03-querying-with-linq/basics.ru.md) научил читать. Этот модуль объясняет, как EF Core превращает изменения объектов в `INSERT`, `UPDATE` и `DELETE`.

Модуль отвечает на вопросы:

1. **Как создать, изменить и удалить запись.**
2. **Откуда EF Core знает, что именно изменилось**, и какие SQL-команды отправит.
3. **Какие состояния бывает у объекта** в контексте.
4. **Как сохранить сразу связанные объекты** (заказ с позициями).

После модуля можно писать код записи данных и понимать, что отправится в базу. Следующий шаг — [связи между сущностями](../05-relationships/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка). Модель магазина (категории, товары, клиенты, заказы, позиции заказов и класс `ShopDatabase`, который создаёт базу в памяти с тестовыми данными) та же, что в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка): файл `Shop.cs` — [code/Examples/Shop.cs](code/Examples/Shop.cs). Файлы `Shop.cs`, `Ex02_Crud.cs` и `Ex03_States.cs` положите рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Каждый пример создаёт свою свежую базу (`new ShopDatabase()`): изменения одного не влияют на другой. `Program.cs` собирается по частям.

## Единица работы

Аналогия: черновик документа. Вы правите текст в редакторе, и ничего не меняется в файле на диске, пока не нажата «Сохранить». `DbContext` ведёт себя так же. Он **отслеживает** (tracks) загруженные и добавленные объекты и запоминает, что с ними сделали. `SaveChanges()` берёт накопленные изменения, превращает их в команды SQL и отправляет **одной транзакцией**: либо применились все, либо ни одно. Эту схему называют шаблоном **«единица работы»** (unit of work).

```mermaid
flowchart LR
    A["Add / Remove /<br/>изменение свойств"] --> B["Контекст<br/>отслеживает состояния"]
    B -- "SaveChanges()" --> C["Команды<br/>INSERT / UPDATE / DELETE"]
    C --> D[("База данных,<br/>одна транзакция")]
    D --> E["Ключи, выданные базой,<br/>записываются в объекты"]
```

## Создание

Файл `Ex02_Crud.cs` содержит все операции записи. Создание — это `Add` и `SaveChanges`:

```csharp
// Example: create, update and delete through the change tracker, and the SQL that SaveChanges sends.
// Module: entity-framework-core/04-saving-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Crud
{
    // Add marks the entity; SaveChanges sends INSERT and writes the generated key back into the object.
    public static (int idBefore, int rows, bool idAfterIsSet) Create(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var product = new Product { Name = "Kite", Price = 15m, Stock = 3, CategoryId = 2 };
        int before = product.Id;
        context.Products.Add(product);
        int rows = context.SaveChanges();
        return (before, rows, product.Id > 0);
    }

    // Changing a tracked property is enough: SaveChanges updates only the changed column.
    public static (int rows, List<string> sql) Update(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        Product product = context.Products.Single(p => p.Name == "Chess");
        log.Clear();
        product.Price = 35m;
        int rows = context.SaveChanges();
        return (rows, Sql(log));
    }

    // SaveChanges with no changes sends nothing.
    public static (int rows, int commands) NothingToSave(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        _ = context.Products.ToList();
        commands = 0;
        int rows = context.SaveChanges();
        return (rows, commands);
    }

    public static (int rows, int left) Delete(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product product = context.Products.Single(p => p.Name == "Cards");
        context.Products.Remove(product);
        int rows = context.SaveChanges();
        return (rows, context.Products.Count());
    }

    // The rows can be written without loading them: a stub entity with the key is enough for DELETE.
    public static (int rows, int commands) DeleteByStub(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        context.Products.Remove(new Product { Id = 6, Name = "stub" });
        int rows = context.SaveChanges();
        return (rows, commands);
    }

    static List<string> Sql(List<string> log) =>
        log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
}
```

Методы возвращают числа, которые показывает `Program.cs`. Начало файла:

```csharp
using Examples;

// Every call gets its own fresh database, so the results do not depend on each other.
static ShopDatabase Fresh() => new();

// 1. Create.
using (var db = Fresh())
{
    var (idBefore, rows, idAfterIsSet) = Crud.Create(db);
    Console.WriteLine($"create: id before {idBefore}, rows {rows}, id set after save {idAfterIsSet}");
}
```

```text
create: id before 0, rows 1, id set after save True
```

Разбор. Пока объект не сохранён, его ключ равен `0`, то есть «ещё не выдан». `SaveChanges` вернул `1`: затронута одна строка. Ключ, сгенерированный базой, записан обратно в `product.Id`: теперь объект можно использовать в других объектах и запросах.

## Изменение

Чтобы изменить запись, достаточно изменить свойство **загруженного** объекта и вызвать `SaveChanges`: контекст сравнит текущие значения со значениями при загрузке и найдёт различия. Продолжение `Program.cs`:

```csharp
// 2. Update: only the changed column is sent.
using (var db = Fresh())
{
    var (rows, sql) = Crud.Update(db);
    Console.WriteLine($"update: rows {rows}");
    foreach (string s in sql) Console.WriteLine($"  {s}");
    var (noRows, noCommands) = Crud.NothingToSave(db);
    Console.WriteLine($"nothing to save: rows {noRows}, commands {noCommands}");
}
```

```text
update: rows 1
  Executed DbCommand (0ms) [Parameters=[@p1='?' (DbType = Int32), @p0='?' (DbType = Decimal)], CommandType='Text', CommandTimeout='30'] UPDATE "Products" SET "Price" = @p0 WHERE "Id" = @p1 RETURNING 1;
nothing to save: rows 0, commands 0
```

Разбор. В `UPDATE` попал только изменённый столбец `Price`, остальные поля не перезаписываются, а строка найдена по ключу (`WHERE "Id" = @p1`). Если ничего не менялось, `SaveChanges()` возвращает `0` и не отправляет ни одной команды.

## Удаление

Удаление — `Remove` и `SaveChanges`. Загружать строку для удаления необязательно: достаточно объекта-заглушки с ключом. Продолжение `Program.cs`:

```csharp
// 3. Delete.
using (var db = Fresh())
{
    var (rows, left) = Crud.Delete(db);
    Console.WriteLine($"delete: rows {rows}, products left {left}");
    using var db2 = Fresh();
    var (stubRows, stubCommands) = Crud.DeleteByStub(db2);
    Console.WriteLine($"delete by stub: rows {stubRows}, commands {stubCommands}");
}
```

```text
delete: rows 1, products left 5
delete by stub: rows 1, commands 1
```

Разбор. После удаления одного из шести товаров остаётся пять. Вариант с заглушкой `new Product { Id = 6, Name = "stub" }` отправил ровно одну команду, `DELETE` без предварительного `SELECT`: для удаления нужен только ключ. Если у товара есть заказы, база может запретить удаление, зависит от настроек связей и каскадов ([модуль 05](../05-relationships/basics.ru.md)).

## Состояния сущности

Контекст хранит для каждого отслеживаемого объекта **состояние** (`EntityState`), от которого зависит, что сделает `SaveChanges`:

| Состояние | Что значит | Что сделает `SaveChanges` |
|---|---|---|
| `Detached` | контекст объект не знает | ничего |
| `Added` | новый | `INSERT` |
| `Unchanged` | совпадает с базой | ничего |
| `Modified` | есть изменения | `UPDATE` |
| `Deleted` | помечен к удалению | `DELETE` |

```mermaid
stateDiagram-v2
    [*] --> Detached
    Detached --> Added: Add
    Added --> Unchanged: SaveChanges
    Unchanged --> Modified: изменение свойства
    Modified --> Unchanged: SaveChanges
    Unchanged --> Deleted: Remove
    Modified --> Deleted: Remove
    Deleted --> Detached: SaveChanges
```

Файл `Ex03_States.cs` проходит весь цикл на одном объекте:

```csharp
// Example: entity states (Added, Unchanged, Modified, Deleted, Detached) and how operations move between them.
// Module: entity-framework-core/04-saving-data (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class States
{
    public static List<EntityState> Lifecycle(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var states = new List<EntityState>();

        var product = new Product { Name = "Drone", Price = 99m, CategoryId = 1 };
        states.Add(context.Entry(product).State);        // Detached: the context knows nothing about it

        context.Products.Add(product);
        states.Add(context.Entry(product).State);        // Added

        context.SaveChanges();
        states.Add(context.Entry(product).State);        // Unchanged: now it matches the database

        // With automatic detection off, the state stays Unchanged until DetectChanges runs.
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        product.Price = 89m;
        states.Add(context.Entry(product).State);        // still Unchanged
        context.ChangeTracker.DetectChanges();
        states.Add(context.Entry(product).State);        // Modified
        context.ChangeTracker.AutoDetectChangesEnabled = true;

        context.Products.Remove(product);
        states.Add(context.Entry(product).State);        // Deleted

        context.SaveChanges();
        states.Add(context.Entry(product).State);        // Detached again after the row is gone
        return states;
    }

    // By default reading Entry(...).State runs DetectChanges itself, so the change is already visible.
    public static EntityState EntryDetectsChangesByItself(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product product = context.Products.Single(p => p.Name == "Robot");
        product.Price = 27m;
        return context.Entry(product).State;
    }

    // Original and current values of a modified property.
    public static (decimal original, decimal current) OriginalValues(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product product = context.Products.Single(p => p.Name == "Robot");
        product.Price = 27m;
        var entry = context.Entry(product);
        return (entry.Property(p => p.Price).OriginalValue, entry.Property(p => p.Price).CurrentValue);
    }

    // The same operations on a tracked graph: Add on a parent adds every new child with it.
    public static (int rows, int lines) AddGraph(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var order = new Order
        {
            CustomerId = 3,
            PlacedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            Lines = [new OrderLine { ProductId = 1, Quantity = 2, UnitPrice = 45m }, new OrderLine { ProductId = 4, Quantity = 1, UnitPrice = 12m }],
        };
        context.Orders.Add(order);
        int rows = context.SaveChanges();
        return (rows, order.Lines.Count(l => l.OrderId == order.Id));
    }
}
```

Продолжение `Program.cs`:

```csharp
// 4. Entity states.
using (var db = Fresh())
{
    Console.WriteLine("lifecycle: " + string.Join(" -> ", States.Lifecycle(db)));
    Console.WriteLine($"Entry().State after a change: {States.EntryDetectsChangesByItself(db)}");
    var (original, current) = States.OriginalValues(db);
    Console.WriteLine($"original {original}, current {current}");
}
```

```text
lifecycle: Detached -> Added -> Unchanged -> Unchanged -> Modified -> Deleted -> Detached
Entry().State after a change: Modified
original 25.0, current 27
```

Разбор. Цикл `Drone`: новый объект `Detached`; после `Add` — `Added`; после `SaveChanges` — `Unchanged`. Четвёртое состояние тоже `Unchanged`, хотя цена уже изменена: автоматическое обнаружение изменений в примере отключено, и контекст узнаёт об изменении только при явном `DetectChanges()`, после чего состояние становится `Modified`. По умолчанию обнаружение включено, и чтение `Entry(...).State` само замечает изменение (вторая строка). `Remove` переводит объект в `Deleted`, а после успешного `SaveChanges` строки нет и объект снова `Detached`. Контекст хранит и **исходное значение** свойства (`25.0`), и текущее (`27`): так он понимает, что именно изменилось. Подробнее об отслеживании — в [модуле 08](../08-change-tracking/basics.ru.md).

## Граф объектов

Заказ состоит из позиций; в модели это связанные объекты. Если вызвать `Add` для заказа, контекст добавит и новые связанные объекты, достижимые через навигации: **граф** объектов. Продолжение `Program.cs`:

```csharp
// 5. A graph.
using (var db = Fresh())
{
    var (rows, lines) = States.AddGraph(db);
    Console.WriteLine($"graph: rows {rows}, lines with the order key {lines}");
}
```

```text
graph: rows 3, lines with the order key 2
```

Разбор. Одним `Add` для заказа сохранились три строки: заказ и две его позиции (`rows 3`). Внешний ключ `OrderId` в позициях EF Core проставил сам, когда стал известен `Order.Id`, и обе позиции ссылаются на заказ (`lines ... 2`). Все три вставки выполнены в одной транзакции: если упадёт любая, не сохранится ничего.

## Что происходит внутри SaveChanges

Вызов `SaveChanges()` выполняет несколько шагов подряд. Сначала контекст сравнивает текущие значения свойств с исходными и определяет, какие объекты изменились (`DetectChanges`). Затем он строит список команд и упорядочивает их с учётом зависимостей: сначала вставляется родитель, потом дети, чтобы внешний ключ ссылался на существующую строку, а при удалении порядок обратный. Команды отправляются в одной транзакции, а выданные базой ключи записываются в объекты. Только после успешного завершения транзакции контекст «принимает» изменения: `Added` и `Modified` становятся `Unchanged`, а удалённые объекты — `Detached`. Если любая команда не удалась (нарушено ограничение, нет такого внешнего ключа), транзакция откатывается целиком, `SaveChanges` бросает `DbUpdateException`, а состояния объектов остаются прежними, так что можно исправить данные и повторить сохранение.

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Создать или изменить несколько связанных объектов | `Add` / изменение свойств и один `SaveChanges` (единая транзакция) |
| Изменить одно поле у найденной записи | загрузить, изменить свойство, `SaveChanges` |
| Удалить запись по известному ключу | `Remove` объекта-заглушки с ключом |
| Изменить или удалить тысячи строк по условию | `ExecuteUpdate` / `ExecuteDelete` ([продвинутая теория](advanced.ru.md#executeupdate-и-executedelete)) |
| Объект пришёл «снаружи» (из запроса веб-API) | `Update` / `Attach` ([продвинутая теория](advanced.ru.md#объекты-снаружи-update-и-attach)) |
| Очень большая вставка (миллионы строк) | пакетные средства базы (`COPY`, `SqlBulkCopy`) |

| Критерий | `SaveChanges` | `ExecuteUpdate`/`ExecuteDelete` | Сырой SQL |
|---|---|---|---|
| Загружает строки | да | нет | нет |
| Отслеживание изменений | да | нет | нет |
| Одна транзакция для нескольких операций | по умолчанию | каждая команда отдельно | зависит |
| Много строк по условию | медленно | быстро | быстро |
| Работа с графом объектов | да | нет | нет |

Управление транзакциями и обработка конфликтов при записи — в модулях [09 · Конкурентность](../09-concurrency/basics.ru.md) и [10 · Транзакции](../10-transactions/basics.ru.md). Операции `INSERT`, `UPDATE`, `DELETE` сами по себе — трек [SQL](../../../sql/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Сколько строк вернёт <code>SaveChanges</code>, если загрузить товар и присвоить свойству то же значение, которое в нём уже стоит?</summary>

`0`, и команд не будет: контекст сравнивает текущее значение с исходным, и они равны, поэтому объект остаётся `Unchanged`. Присваивание само по себе не создаёт изменение.

</details>

<details>
<summary>2. Что будет, если выполнить <code>context.Products.Remove(product)</code>, но не вызвать <code>SaveChanges()</code>?</summary>

В базе ничего не изменится: объект получит состояние `Deleted` в памяти контекста, а `DELETE` не уйдёт. `Remove`, как и `Add`, только помечает объект.

</details>

<details>
<summary>3. Как изменится число строк в графе заказа, если у позиции <code>ProductId</code> указан несуществующий товар?</summary>

`SaveChanges` завершится ошибкой внешнего ключа, а не сохранит заказ с одной позицией: все `INSERT` идут в одной транзакции и откатываются целиком. Контекст не проверяет существование ключа заранее, это делает база.

</details>

## Типичные ошибки новичков

- ❌ Ожидать, что `Add` сразу пишет в базу → ✅ запись происходит только в `SaveChanges()`.
- ❌ Читать `Id` до `SaveChanges()` → ✅ ключ, сгенерированный базой, появляется после сохранения.
- ❌ Вызывать `SaveChanges()` в цикле на каждый объект → ✅ накопить изменения и сохранить один раз: это одна транзакция и меньше обращений к базе.
- ❌ Загружать объект только ради удаления → ✅ использовать заглушку с ключом.
- ❌ Менять тысячи строк циклом по загруженным объектам → ✅ `ExecuteUpdate` / `ExecuteDelete`.
- ❌ Не проверять число затронутых строк → ✅ `SaveChanges()` возвращает его.

## Итоги

- `DbContext` отслеживает объекты и запоминает изменения; `SaveChanges()` превращает их в `INSERT`, `UPDATE` и `DELETE` одной транзакцией (единица работы).
- `Add`, `Remove` и изменение свойств только меняют состояние в памяти; в базу ничего не уходит до `SaveChanges`.
- В `UPDATE` попадают только изменённые столбцы; без изменений `SaveChanges` ничего не отправляет.
- Состояния `Detached`, `Added`, `Unchanged`, `Modified`, `Deleted` определяют, какую команду отправит контекст.
- `Add` для родителя добавляет весь граф новых связанных объектов и сам проставляет внешние ключи.

**Дальше:** заказ и его позиции уже хранятся вместе, но их связь EF Core вывел сам. [Связи](../05-relationships/basics.ru.md) показывают, как описывать «один-ко-многим», «многие-ко-многим» и каскады.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — `Update` и `Attach`, `ExecuteUpdate`, атомарность
- До этого: [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md)
- Следующий модуль: [05 · Связи](../05-relationships/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL: изменение данных](../../../sql/overview.ru.md)

## Источники

- [Saving Data](https://learn.microsoft.com/en-us/ef/core/saving/)
- [Basic Save](https://learn.microsoft.com/en-us/ef/core/saving/basic)
- [Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
