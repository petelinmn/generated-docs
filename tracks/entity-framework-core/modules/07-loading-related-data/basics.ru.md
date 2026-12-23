---
title: "Загрузка связанных данных: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Загрузка связанных данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Связи](../05-relationships/basics.ru.md), [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 05](../05-relationships/basics.ru.md) клиент получил навигацию `Orders`, а заказ — `Customer`. Но когда клиент загружен запросом из [модуля 03](../03-querying-with-linq/basics.ru.md), его коллекция `Orders` пуста: EF Core не тянет связанные строки, пока о них не попросили. Этот модуль объясняет, как попросить и в какой момент.

Модуль отвечает на вопросы:

1. **Почему навигация пуста** и как это исправить одним запросом (`Include`).
2. **Чем жадная загрузка отличается от явной и ленивой** и когда какую брать.
3. **Как загрузить только часть связанных строк** (фильтруемый `Include`).
4. **Что такое проблема N+1 и «декартов взрыв»** и как их избежать.

После модуля можно загрузить граф «клиент — заказы — позиции» ровно в том объёме, который нужен, и предсказать число SQL-команд. Следующий шаг — [отслеживание изменений](../08-change-tracking/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) с пакетами `Microsoft.EntityFrameworkCore.Sqlite` и (для ленивой загрузки) `Microsoft.EntityFrameworkCore.Proxies`. Модель магазина (клиенты, заказы, позиции, товары, категории и класс `ShopDatabase`, создающий базу в памяти с тестовыми данными) показана полностью в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка): файл `Shop.cs` — [code/Examples/Shop.cs](code/Examples/Shop.cs). Положите `Shop.cs` и четыре файла с примерами из этого модуля рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`).

В тестовых данных у Ada два заказа, у Linus два, у Grace один; всего 5 заказов. Каждый пример получает свежую базу (`new ShopDatabase()`).

## Навигации не загружаются сами

Аналогия: библиотечная карточка книги. На карточке написано имя автора, но чтобы прочитать другие его книги, нужно идти к полке. Объект `Customer` — такая карточка: в нём есть свойство `Orders`, но сами заказы лежат в другой таблице, и EF Core не ходит за ними без просьбы. Скрытые запросы опасны: безобидное обращение к свойству превратилось бы в обращение к базе.

```csharp
using var context = db.CreateContext();
var ada = context.Customers.Single(c => c.Name == "Ada");
Console.WriteLine($"without Include: {ada.Orders.Count}");
```

```text
without Include: 0
```

В базе у Ada два заказа, но коллекция пуста: запрос загрузил только строку из таблицы `Customers`. Это не ошибка, а поведение по умолчанию. Есть три способа попросить связанные данные.

```mermaid
flowchart LR
    Q["Запрос клиента"] --> E["Жадная загрузка<br/>Include: вместе с запросом"]
    Q --> X["Явная загрузка<br/>Load(): позже, по решению кода"]
    Q --> L["Ленивая загрузка<br/>прокси: при первом обращении"]
```

| Способ | Как | Когда |
|---|---|---|
| Жадная (eager) | `Include` в запросе | почти всегда: нужные данные известны заранее |
| Явная (explicit) | `Entry(e).Collection(...).Load()` | решение принято позже, после анализа загруженного |
| Ленивая (lazy) | прокси и `virtual`, загрузка при обращении | осторожно: легко получить N+1, см. [продвинутую теорию](advanced.ru.md) |

## Include и ThenInclude

`Include` добавляет в запрос связанную сущность. Файл `Ex02_Include.cs` содержит все примеры этого раздела:

```csharp
// Example: Include, ThenInclude and how many commands each form sends.
// Module: entity-framework-core/07-loading-related-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class IncludeExamples
{
    // Counts the commands sent while the action runs.
    public static int CountCommands(ShopDatabase db, Action<ShopContext> action)
    {
        int count = 0;
        using ShopContext context = db.CreateContext(_ => count++);
        action(context);
        return count;
    }

    // One Include: one command with a join.
    public static (int orders, int commands) IncludeOrders(ShopDatabase db)
    {
        int orders = 0;
        int commands = CountCommands(db, c => orders = c.Customers.Include(x => x.Orders).Single(x => x.Name == "Ada").Orders.Count);
        return (orders, commands);
    }

    // ThenInclude goes one level deeper; still one command.
    public static (int lines, int commands) ThenIncludeLines(ShopDatabase db)
    {
        int lines = 0;
        int commands = CountCommands(db, c => lines = c.Customers
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .Single(x => x.Name == "Ada").Orders.Sum(o => o.Lines.Count));
        return (lines, commands);
    }

    // A required reference is joined with INNER JOIN, so the products come with their category.
    public static string[] ProductsWithCategory(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.Include(p => p.Category).OrderBy(p => p.Id).Select(p => p.Category!.Name).Distinct().ToArray();
    }

    // Include after a projection is ignored: the shape is already decided by Select.
    public static bool IncludeIgnoredAfterSelect(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var names = context.Customers.Include(c => c.Orders).Select(c => c.Name).ToList();
        return names.Count == 3;
    }

    // Fix-up joins what was loaded by separate queries on the same context.
    public static int FixupAcrossQueries(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        _ = context.Orders.Where(o => o.CustomerId == ada.Id).ToList();
        return ada.Orders.Count;
    }
}
```

Метод `CountCommands` открывает контекст с журналом и считает отправленные команды: так видно не только результат, но и цену запроса. Часть `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh())
{
    Console.WriteLine(IncludeExamples.IncludeOrders(db));
    Console.WriteLine(IncludeExamples.ThenIncludeLines(db));
    Console.WriteLine(string.Join(", ", IncludeExamples.ProductsWithCategory(db)));
    Console.WriteLine(IncludeExamples.IncludeIgnoredAfterSelect(db));
    Console.WriteLine(IncludeExamples.FixupAcrossQueries(db));
}
```

```text
(2, 1)
(3, 1)
Books, Toys, Games
True
2
```

Разбор:

- `(2, 1)` — у Ada загружено два заказа, а команда одна. SQL этого запроса (его можно получить через `ToQueryString()`, см. [модуль 03](../03-querying-with-linq/basics.ru.md)):

```text
SELECT "c"."Id", "c"."City", "c"."Name", "o"."Id", "o"."CustomerId", "o"."PlacedAt", "o"."Status"
FROM "Customers" AS "c"
LEFT JOIN "Orders" AS "o" ON "c"."Id" = "o"."CustomerId"
WHERE "c"."Name" = 'Ada'
ORDER BY "c"."Id"
```

  `LEFT JOIN` нужен, чтобы клиент без заказов тоже попал в результат. Если связь обязательна (у товара всегда есть категория), EF Core использует `INNER JOIN`: так устроен запрос `context.Products.Include(p => p.Category)`.
- `ThenInclude` спускается на уровень ниже: `Customers → Orders → Lines`. Результат `(3, 1)`: у Ada в двух заказах три позиции, а команда по-прежнему одна.
- `Books, Toys, Games` — категории, пришедшие вместе с товарами.
- `IncludeIgnoredAfterSelect` вернул `True`: `Include` перед `Select` не мешает запросу работать, но и не влияет на результат. Проекция сама решает, какие столбцы нужны, поэтому `Include` перед ней игнорируется.
- `FixupAcrossQueries` вернул `2`: клиент и его заказы загружены двумя независимыми запросами, но коллекция `ada.Orders` оказалась заполнена. Контекст следит за загруженными объектами и сам связывает их по ключам (это *fix-up*, он описан в [модуле 05](../05-relationships/basics.ru.md)). Значит, пустая коллекция в первом примере — только пока заказы не попали в контекст другим путём.

Правила `Include`:

- Он действует на сущности, которые запрос возвращает; после `Select` с проекцией он не имеет смысла.
- Несколько `Include` на один запрос допустимы: каждый добавляет свою ветку графа.
- Каждый `Include` добавляет `JOIN`, поэтому загружайте только то, что действительно используете.

## Фильтруемый Include

Иногда нужна только часть связанных строк: например, заказы клиента, кроме новых. В `Include` можно передать выражение с `Where`:

```csharp
using var context = db.CreateContext();
var customers = context.Customers
    .Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
    .OrderBy(c => c.Id)
    .ToList();
foreach (var c in customers)
    Console.WriteLine($"{c.Name}: {c.Orders.Count}");
```

```text
Ada: 2
Linus: 1
Grace: 1
```

Все заказы Ada не новые, поэтому у неё осталось два; у Linus из двух заказов один новый (`Status = New`), и в коллекцию попал только второй. Внутри `Include` допускаются `Where`, `OrderBy`, `Skip`, `Take`; фильтр выполняется в базе, лишние строки не передаются.

## Явная загрузка

Если решение «нужны ли заказы» принимается после первого запроса, их загружают явно. Файл `Ex03_Explicit.cs`:

```csharp
// Example: explicit loading with Entry().Collection()/Reference().
// Module: entity-framework-core/07-loading-related-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class ExplicitLoading
{
    public static (bool before, bool after, int count) LoadCollection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        var entry = context.Entry(ada).Collection(c => c.Orders);
        bool before = entry.IsLoaded;
        entry.Load();
        return (before, entry.IsLoaded, ada.Orders.Count);
    }

    public static string? LoadReference(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        context.Entry(robot).Reference(p => p.Category).Load();
        return robot.Category?.Name;
    }

    // Query() gives an IQueryable to count or filter without loading everything.
    public static (int shipped, int loaded) QueryTheCollection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        int shipped = context.Entry(ada).Collection(c => c.Orders).Query().Count(o => o.Status == OrderStatus.Shipped);
        return (shipped, ada.Orders.Count);
    }
}
```

```csharp
using (var db = Fresh())
{
    Console.WriteLine(ExplicitLoading.LoadCollection(db));
    Console.WriteLine(ExplicitLoading.LoadReference(db));
    Console.WriteLine(ExplicitLoading.QueryTheCollection(db));
}
```

```text
(False, True, 2)
Toys
(1, 0)
```

Разбор:

- `(False, True, 2)`: до `Load()` флаг `IsLoaded` равен `False`, после — `True`, и в `ada.Orders` два заказа. Загрузка выполнила один запрос.
- `Toys` — категория, загруженная для товара `Robot` через `Reference(...).Load()`.
- `(1, 0)`: `Query()` возвращает `IQueryable` по связанной коллекции, поэтому можно посчитать отгруженные заказы (`1`), не загружая их: `ada.Orders.Count` остался `0`.

## Две ловушки: N+1 и декартов взрыв

Файл `Ex04_Split.cs` сравнивает варианты запросов:

```csharp
// Example: single query versus split query, and the N+1 problem.
// Module: entity-framework-core/07-loading-related-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class SplitExamples
{
    // Two collections through one customer: one command, but the rows multiply.
    public static (int commands, int orders) SingleQuery(ShopDatabase db)
    {
        int orders = 0;
        int commands = IncludeExamples.CountCommands(db, c => orders = c.Customers
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .ToList().Sum(x => x.Orders.Count));
        return (commands, orders);
    }

    // AsSplitQuery: one command per included collection; same result, no multiplication.
    public static (int commands, int orders) SplitQuery(ShopDatabase db)
    {
        int orders = 0;
        int commands = IncludeExamples.CountCommands(db, c => orders = c.Customers
            .AsSplitQuery()
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .ToList().Sum(x => x.Orders.Count));
        return (commands, orders);
    }

    // N+1: one query for the list, then one query per element.
    public static (int commands, int[] counts) NPlusOne(ShopDatabase db)
    {
        int[] counts = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            counts = c.Customers.OrderBy(x => x.Id).ToList()
                .Select(x => c.Orders.Count(o => o.CustomerId == x.Id)).ToArray();
        });
        return (commands, counts);
    }

    // The fix: let the database aggregate, a single command.
    public static (int commands, int[] counts) Aggregated(ShopDatabase db)
    {
        int[] counts = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            counts = c.Customers.OrderBy(x => x.Id).Select(x => x.Orders.Count).ToArray();
        });
        return (commands, counts);
    }
}
```

```csharp
using (var db = Fresh())
{
    Console.WriteLine(SplitExamples.SingleQuery(db));
    Console.WriteLine(SplitExamples.SplitQuery(db));
    var (n, counts) = SplitExamples.NPlusOne(db);
    Console.WriteLine($"{n} [{string.Join(",", counts)}]");
    (n, counts) = SplitExamples.Aggregated(db);
    Console.WriteLine($"{n} [{string.Join(",", counts)}]");
}
```

```text
(1, 5)
(3, 5)
4 [2,2,1]
1 [2,2,1]
```

Разбор:

- **N+1.** `NPlusOne` вернул 4 команды: одна за списком клиентов и по одной на каждого из трёх клиентов. Для 3 клиентов это мелочь, для 10 000 — 10 001 обращение к базе. Это типичная ошибка: цикл, в теле которого стоит запрос. `Aggregated` получает те же числа `[2,2,1]` одной командой, потому что подсчёт делает база.
- **Декартов взрыв.** `SingleQuery` выполняет одну команду: одним `JOIN` приносятся клиенты, заказы и позиции. Если у заказа много позиций, а у клиента много заказов, строки результата перемножаются: каждая строка клиента повторяется для каждой комбинации заказа и позиции. `AsSplitQuery()` (`SplitQuery`) разбивает запрос на три команды (клиенты, заказы, позиции) без перемножения; результат тот же — 5 заказов. Цена — несколько обращений к базе и возможная неконсистентность данных между ними, если данные меняются. Подробности и выбор режима — в [продвинутой теории](advanced.ru.md#декартов-взрыв-и-assplitquery).

## Ленивая загрузка и AutoInclude

Файл `Ex05_LazyAndAuto.cs`:

```csharp
// Example: lazy loading with proxies and AutoInclude, each in a small context of its own.
// Module: entity-framework-core/07-loading-related-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

// Lazy-loading proxies need public virtual navigations.
public class Dept
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public virtual List<Emp> Emps { get; set; } = [];
}

public class Emp
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int DeptId { get; set; }

    public virtual Dept? Dept { get; set; }
}

public class LazyContext(DbContextOptions<LazyContext> options) : DbContext(options)
{
    public DbSet<Dept> Depts => Set<Dept>();

    public DbSet<Emp> Emps => Set<Emp>();
}

// The same Category/Product classes as the shop, but Product.Category is always included.
public class AutoContext(DbContextOptions<AutoContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Product>().Navigation(p => p.Category).AutoInclude();
}

public static class LazyAndAuto
{
    static SqliteConnection Open()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    // Every first access of a navigation sends its own query: 1 for the list + 1 per department.
    public static (int commands, int[] sizes) LazyLoop()
    {
        using SqliteConnection connection = Open();
        var seed = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection).Options;
        using (var setup = new LazyContext(seed))
        {
            setup.Database.EnsureCreated();
            setup.Depts.AddRange(
                new Dept { Name = "Dev", Emps = [new Emp { Name = "a" }, new Emp { Name = "b" }] },
                new Dept { Name = "Ops", Emps = [new Emp { Name = "c" }] });
            setup.SaveChanges();
        }

        int commands = 0;
        var options = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection)
            .UseLazyLoadingProxies()
            .LogTo(_ => commands++, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted])
            .Options;
        using var context = new LazyContext(options);
        int[] sizes = context.Depts.OrderBy(d => d.Id).ToList().Select(d => d.Emps.Count).ToArray();
        return (commands, sizes);
    }

    // Without proxies the same code sees empty collections and sends no extra queries.
    public static (int commands, int[] sizes) NoLazyLoop()
    {
        using SqliteConnection connection = Open();
        var seed = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection).Options;
        using (var setup = new LazyContext(seed))
        {
            setup.Database.EnsureCreated();
            setup.Depts.Add(new Dept { Name = "Dev", Emps = [new Emp { Name = "a" }] });
            setup.SaveChanges();
        }

        int commands = 0;
        var options = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection)
            .LogTo(_ => commands++, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted])
            .Options;
        using var context = new LazyContext(options);
        int[] sizes = context.Depts.ToList().Select(d => d.Emps.Count).ToArray();
        return (commands, sizes);
    }

    // AutoInclude loads the category with no Include; IgnoreAutoIncludes switches it off per query.
    public static (string? withAuto, string? ignored) AutoInclude()
    {
        using SqliteConnection connection = Open();
        var options = new DbContextOptionsBuilder<AutoContext>().UseSqlite(connection).Options;
        using var context = new AutoContext(options);
        context.Database.EnsureCreated();
        context.Products.Add(new Product { Name = "Kite", Category = new Category { Name = "Toys" } });
        context.SaveChanges();
        context.ChangeTracker.Clear();

        string? withAuto = context.Products.Single().Category?.Name;
        context.ChangeTracker.Clear();
        string? ignored = context.Products.IgnoreAutoIncludes().Single().Category?.Name;
        return (withAuto, ignored);
    }
}
```

```csharp
var (n, s) = LazyAndAuto.LazyLoop();
Console.WriteLine($"lazy {n} [{string.Join(",", s)}]");
(n, s) = LazyAndAuto.NoLazyLoop();
Console.WriteLine($"nolazy {n} [{string.Join(",", s)}]");
Console.WriteLine(LazyAndAuto.AutoInclude());
```

```text
lazy 3 [2,1]
nolazy 1 [0]
(Toys, )
```

Разбор:

- `lazy 3 [2,1]`: с прокси (`UseLazyLoadingProxies`) обращение `d.Emps.Count` само отправляет запрос. Два отдела дали три команды (список и по одной на отдел): те же N+1, только скрытые. Для работы нужны пакет `Proxies` и `virtual` у навигаций.
- `nolazy 1 [0]`: без прокси та же программа не делает лишних запросов, но видит пустые коллекции. Иногда это безопаснее — ошибка проявляется сразу, а не нагрузкой.
- `(Toys, )`: `AutoInclude()` в модели загружает категорию вместе с каждым товаром без `Include`; `IgnoreAutoIncludes()` отключает это для конкретного запроса (вторая строка пуста).

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Страница показывает клиента с заказами | `Include` (один запрос) |
| Нужны заказы только по условию | фильтруемый `Include` |
| Решение о загрузке зависит от данных | явная загрузка `Load()` |
| Нужен только счётчик или сумма | запрос с агрегатом, без загрузки (`Select(c => c.Orders.Count)`) |
| Нужны несколько столбцов из связанных таблиц | проекция `Select` без `Include` |
| Граф широкий и вложенный (много коллекций) | `Include` + `AsSplitQuery()` |
| Ленивая загрузка | только осознанно: прототипы, где N+1 не критичен |

| Критерий | `Include` | Явная загрузка | Ленивая | Проекция `Select` |
|---|---|---|---|---|
| Число команд | одна (или несколько при split) | по одной на каждый `Load` | по одной на каждое обращение | одна |
| Прозрачность | видно в запросе | видно в коде | скрыта | видно в запросе |
| Лишние данные | целые сущности | целые сущности | целые сущности | только нужные поля |
| Риск N+1 | нет | при цикле | высокий | нет |

Для чтения «только показать» проекция почти всегда лучше `Include`: меньше столбцов и нет отслеживания. Принцип «загружать связанные данные явно» общий для ORM: в Hibernate и Django ORM те же вопросы решаются через `fetch join` и `select_related`/`prefetch_related`; в [SQL](../../../sql/overview.ru.md) это обычный `JOIN`.

## Попробуйте сами

<details>
<summary>1. Что будет, если в запросе с <code>Include(c =&gt; c.Orders)</code> убрать <code>Single</code> и вызвать <code>ToList()</code> для всех клиентов?</summary>

Команда останется одной (один `LEFT JOIN`), а у каждого клиента заказы будут загружены: два, два и один. Клиент без заказов тоже попал бы в результат с пустой коллекцией — именно поэтому используется `LEFT JOIN`.

</details>

<details>
<summary>2. Как изменится результат <code>FixupAcrossQueries</code>, если второй запрос отключить?</summary>

`ada.Orders.Count` станет `0`: заказов в контексте нет, а сама навигация не загружается. Связывание срабатывает только для объектов, которые контекст уже отслеживает.

</details>

<details>
<summary>3. Почему <code>NPlusOne</code> даёт 4 команды, а не 3?</summary>

Одна команда загружает список клиентов, затем по одной на каждого из трёх клиентов: 1 + 3. «N» — число клиентов, «1» — запрос за списком.

</details>

## Типичные ошибки новичков

- ❌ Забыть `Include` и удивляться пустой коллекции → ✅ загрузите связанные данные явно или спроектируйте нужные поля.
- ❌ `Include` перед `Select` → ✅ он ничего не даёт, возьмите проекцию целиком.
- ❌ Запрос внутри цикла по элементам → ✅ одна команда с `Include` или агрегатом.
- ❌ `Include` на всё подряд «на всякий случай» → ✅ каждый `Include` — лишний `JOIN` и больше данных в памяти.
- ❌ Считать элементы коллекции через `Count()` после `Include` → ✅ если нужно только число, посчитайте в базе.
- ❌ Включить ленивую загрузку «чтобы работало» → ✅ сначала осознайте, сколько команд будет отправлено.

## Итоги

- Навигации по умолчанию пусты: EF Core не делает скрытых запросов.
- `Include` и `ThenInclude` загружают граф одним запросом; фильтруемый `Include` ограничивает связанные строки.
- Явная загрузка (`Load`) выполняется по решению кода, `Query()` позволяет посчитать без загрузки.
- N+1 — запрос в цикле; декартов взрыв лечится `AsSplitQuery()`.
- Ленивая загрузка и `AutoInclude` скрывают загрузку и должны использоваться осознанно.

**Дальше:** загруженные объекты контекст отслеживает, а как именно и что делать с ними, если отслеживание мешает или нужно знать, что изменилось, — в [отслеживании изменений](../08-change-tracking/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — N+1, split queries, ленивая загрузка
- До этого: [05 · Связи](../05-relationships/basics.ru.md)
- Следующий модуль: [08 · Отслеживание изменений](../08-change-tracking/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL — соединения JOIN](../../../sql/overview.ru.md)

## Источники

- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
- [Eager loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Explicit loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/explicit)
- [Lazy loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/lazy)
