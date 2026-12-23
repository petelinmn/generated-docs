---
title: "Запросы LINQ: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, querying, iqueryable, deferred-execution, projection]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Запросы LINQ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Основы моделирования](../02-modeling-basics/basics.ru.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-orm-and-dbcontext/basics.ru.md) данные записывались и читались целиком, а [модуль 02](../02-modeling-basics/basics.ru.md) описал, во что превращаются классы. Реальные программы читают не всё подряд, а выбирают: товары дешевле 25, заказы клиента, названия категорий. Для этого служат запросы **LINQ** (Language Integrated Query, запросы, встроенные в язык C#): методы `Where`, `Select`, `OrderBy` и другие. EF Core переводит их в SQL.

Модуль отвечает на вопросы:

1. **Как выбрать, отфильтровать и отсортировать данные** запросом LINQ.
2. **Что такое проекция** и почему она ускоряет чтение.
3. **Какие операторы запускают запрос** и чем они различаются.
4. **Когда запрос выполняется** (отложенное выполнение) и почему от этого зависит результат.

После модуля можно писать типичные запросы чтения, понимать, что выполнится в базе, когда запрос уйдёт и сколько данных вернётся. Следующий шаг — [сохранение данных](../04-saving-data/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка). Все примеры модуля идут на небольшой модели магазина: категории, товары, клиенты, заказы. Файл `Shop.cs` содержит сущности, контекст и класс `ShopDatabase`, который создаёт базу SQLite в памяти и заполняет её шестью товарами, тремя клиентами и пятью заказами; он общий для всех примеров:

```csharp
// Shared model for the examples: a small shop (categories, products, customers, orders) in in-memory SQLite.
// Module: entity-framework-core/03-querying-with-linq
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Category
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}

public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? City { get; set; }

    public List<Order> Orders { get; set; } = [];
}

public enum OrderStatus
{
    New = 0,
    Paid = 1,
    Shipped = 2,
}

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime PlacedAt { get; set; }

    public OrderStatus Status { get; set; }

    public List<OrderLine> Lines { get; set; } = [];
}

public class OrderLine
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
}

// One open connection keeps the in-memory database alive; every test creates its own.
public sealed class ShopDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public ShopDatabase()
    {
        _connection.Open();
        using ShopContext context = CreateContext();
        context.Database.EnsureCreated();
        Seed(context);
    }

    public ShopContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<ShopContext> builder = new DbContextOptionsBuilder<ShopContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new ShopContext(builder.Options);
    }

    static void Seed(ShopContext context)
    {
        var books = new Category { Name = "Books" };
        var toys = new Category { Name = "Toys" };
        var games = new Category { Name = "Games" };
        context.Categories.AddRange(books, toys, games);

        Product[] products =
        [
            new() { Name = "C# in Depth", Price = 45m, Stock = 10, Category = books },
            new() { Name = "EF Core in Action", Price = 50m, Stock = 0, Category = books },
            new() { Name = "Robot", Price = 25m, Stock = 7, Category = toys },
            new() { Name = "Puzzle", Price = 12m, Stock = 30, Category = toys },
            new() { Name = "Chess", Price = 30m, Stock = 5, Category = games },
            new() { Name = "Cards", Price = 5m, Stock = 100, Category = games },
        ];
        context.Products.AddRange(products);

        var ada = new Customer { Name = "Ada", City = "London" };
        var linus = new Customer { Name = "Linus", City = "Helsinki" };
        var grace = new Customer { Name = "Grace" };
        context.Customers.AddRange(ada, linus, grace);

        Order O(Customer c, int day, OrderStatus s, params (Product p, int q)[] lines) => new()
        {
            Customer = c,
            PlacedAt = new DateTime(2026, 1, day, 0, 0, 0, DateTimeKind.Utc),
            Status = s,
            Lines = lines.Select(l => new OrderLine { Product = l.p, Quantity = l.q, UnitPrice = l.p.Price }).ToList(),
        };

        context.Orders.AddRange(
            O(ada, 1, OrderStatus.Shipped, (products[0], 1), (products[3], 2)),
            O(ada, 5, OrderStatus.Paid, (products[2], 1)),
            O(linus, 3, OrderStatus.New, (products[4], 1), (products[5], 4)),
            O(linus, 9, OrderStatus.Shipped, (products[1], 1)),
            O(grace, 7, OrderStatus.Paid, (products[0], 2)));
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
```

Файлы `Shop.cs`, `Ex02_Queries.cs` и `Ex03_Deferred.cs` положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). `Program.cs` собирается по частям и начинается с общей подготовки.

## Запрос — это описание

Аналогия: заказ в ресторане. Официант записывает заказ на листок и только потом несёт его на кухню; блюда появляются, когда заказ выполнен. В LINQ методы `Where` и `Select` записывают заказ, а выполняет его перечисление результата (`ToList()`, `foreach`, `Count()`). Поэтому тип такого выражения — `IQueryable<T>`, а не список: это описание запроса, которое провайдер переводит в SQL.

```mermaid
flowchart LR
    A["context.Products<br/>.Where(...).OrderBy(...)"] --> B["IQueryable:<br/>дерево выражения"]
    B -- "ToList(), Count(), foreach" --> C["Перевод в SQL"]
    C --> D[("База данных")]
    D --> E["Результат: объекты<br/>или значения"]
```

## Операторы запроса

Файл `Ex02_Queries.cs` содержит основные запросы и методы, которые показывают их SQL:

```csharp
// Example: the basic query operators and projections, with the SQL they produce.
// Module: entity-framework-core/03-querying-with-linq (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record ProductCard(string Name, decimal Price, string Category);

public static class Queries
{
    // Filtering and ordering happen in the database; only the names come back.
    public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
        context.Products
            .Where(p => p.Price <= maxPrice && p.Stock > 0)
            .OrderBy(p => p.Price)
            .Select(p => p.Name)
            .ToList();

    public static string CheapInStockSql(ShopContext context, decimal maxPrice) =>
        context.Products
            .Where(p => p.Price <= maxPrice && p.Stock > 0)
            .OrderBy(p => p.Price)
            .Select(p => p.Name)
            .ToQueryString();

    // A projection to a DTO: EF Core joins Categories itself and selects only the needed columns.
    public static List<ProductCard> Cards(ShopContext context) =>
        context.Products
            .OrderBy(p => p.Name)
            .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
            .ToList();

    public static string CardsSql(ShopContext context) =>
        context.Products
            .OrderBy(p => p.Name)
            .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
            .ToQueryString();

    // First / Single / Any / Count — the terminal operators that run the query.
    public static (string first, string single, bool any, int count) Terminals(ShopContext context) =>
    (
        context.Products.OrderBy(p => p.Price).First().Name,
        context.Products.Single(p => p.Name == "Chess").Name,
        context.Products.Any(p => p.Stock == 0),
        context.Products.Count(p => p.Price > 20)
    );

    // SingleOrDefault returns null for no row and throws for more than one.
    public static (string? none, string exception) SingleOrDefaultBehaviour(ShopContext context)
    {
        string? none = context.Products.SingleOrDefault(p => p.Name == "Nope")?.Name;
        try
        {
            _ = context.Products.SingleOrDefault(p => p.Price > 0);
            return (none, "no exception");
        }
        catch (InvalidOperationException)
        {
            return (none, nameof(InvalidOperationException));
        }
    }
}
```

`Where` задаёт условие (`WHERE`), `OrderBy` и `ThenBy` — сортировку (`ORDER BY`), `Select` — какие столбцы вернуть. Условие, написанное на C#, превращается в SQL, а значение `maxPrice` уходит **параметром** `@maxPrice`, а не частью текста. Начало `Program.cs`:

```csharp
using Examples;

using var db = new ShopDatabase();
using ShopContext context = db.CreateContext();

// 1. Where, OrderBy, Select.
Console.WriteLine("cheap in stock: " + string.Join(", ", Queries.CheapInStock(context, 25m)));
Console.WriteLine(Queries.CheapInStockSql(context, 25m));
```

```text
cheap in stock: Cards, Puzzle, Robot
.param set @maxPrice '25.0'

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE ef_compare("p"."Price", @maxPrice) <= 0 AND "p"."Stock" > 0
ORDER BY "p"."Price" COLLATE EF_DECIMAL
```

Разбор. Из шести товаров условию «цена не больше 25 и на складе есть» удовлетворяют три, отсортированные по цене: `Cards` (5), `Puzzle` (12), `Robot` (25). В SQL остался только столбец `Name`, потому что `Select` попросил одни имена. Функция `ef_compare` и сортировка `EF_DECIMAL` — особенность провайдера SQLite для `decimal` (SQLite не имеет такого типа); в SQL Server и PostgreSQL сравнение записывается обычным `<=`.

## Проекции

**Проекция** (projection) — это `Select`, который возвращает не сущности целиком, а нужные данные: одно поле, кортеж или объект специально для вывода (DTO, data transfer object). Если нужно имя категории товара, EF Core добавит `JOIN` по навигации сам. Продолжение `Program.cs`:

```csharp
// 2. A projection to a DTO.
Console.WriteLine(Queries.CardsSql(context));
foreach (ProductCard card in Queries.Cards(context).Take(2)) Console.WriteLine(card);
```

```text
SELECT "p"."Name", "p"."Price", "c"."Name"
FROM "Products" AS "p"
INNER JOIN "Categories" AS "c" ON "p"."CategoryId" = "c"."Id"
ORDER BY "p"."Name"
ProductCard { Name = C# in Depth, Price = 45.0, Category = Books }
ProductCard { Name = Cards, Price = 5.0, Category = Games }
```

Разбор. Запрос выбирает три столбца вместо всех и сам добавляет `INNER JOIN` с таблицей категорий; объекты `Product` целиком не создаются. Проекция читает меньше данных, не создаёт **отслеживаемых** объектов (контекст не запоминает их для сохранения, [модуль 08](../08-change-tracking/basics.ru.md)) и поэтому быстрее: это основной способ ускорить чтение. Если данные нужны только для показа, берите проекцию, а не сущность.

## Операторы, которые выполняют запрос

Часть операторов не просто дополняют описание, а запускают запрос и возвращают результат:

| Оператор | Результат | Если строк нет / их несколько |
|---|---|---|
| `ToList()` | список | пустой список |
| `First()` / `FirstOrDefault()` | первая строка | исключение / `null` |
| `Single()` / `SingleOrDefault()` | единственная строка | исключение / `null`; больше одной — исключение |
| `Any()` | `true`/`false` | |
| `Count()` | число | |

Продолжение `Program.cs`:

```csharp
// 3. Operators that run the query.
var (first, single, any, count) = Queries.Terminals(context);
Console.WriteLine($"First by price: {first}, Single by name: {single}, Any(Stock == 0): {any}, Count(Price > 20): {count}");
var (none, exception) = Queries.SingleOrDefaultBehaviour(context);
Console.WriteLine($"SingleOrDefault for a missing name: {none ?? "null"}; for six rows: {exception}");
```

```text
First by price: Cards, Single by name: Chess, Any(Stock == 0): True, Count(Price > 20): 4
SingleOrDefault for a missing name: null; for six rows: InvalidOperationException
```

Разбор. `First` после сортировки по цене вернул самый дешёвый товар; `Single` нашёл единственный `Chess`; `Any` ответил, что есть товар без остатка, а `Count` — что цену выше 20 имеют четыре. `SingleOrDefault` вернул `null` для имени, которого нет, но при условии, под которое подходят все шесть строк, выбросил `InvalidOperationException`: «единственный» значит «ровно один». `Any` и `Count` выполняются **в базе** (`EXISTS`, `COUNT`), а не загружают строки. Выбор оператора выражает намерение: `First` — «любой из подходящих, лучше первый по порядку», `Single` — «подходящий обязан быть один, иначе это ошибка данных».

## Отложенное выполнение

Запрос выполняется при перечислении, а не там, где он описан. Файл `Ex03_Deferred.cs` считает отправленные команды SQL с помощью журнала из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#какой-sql-уходит-в-базу):

```csharp
// Example: deferred execution — a query is only a description until it is enumerated.
// Module: entity-framework-core/03-querying-with-linq (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Deferred
{
    // Counts the SQL commands sent while a block runs.
    public static int CountCommands(ShopDatabase db, Action<ShopContext> work)
    {
        int count = 0;
        using ShopContext context = db.CreateContext(_ => count++);
        work(context);
        return count;
    }

    // Building the query sends nothing; enumerating it twice sends two commands.
    public static (int build, int onceEnumerated, int twiceEnumerated) Counts(ShopDatabase db)
    {
        int build = CountCommands(db, c => { IQueryable<Product> q = c.Products.Where(p => p.Price > 10); });
        int once = CountCommands(db, c => { _ = c.Products.Where(p => p.Price > 10).ToList(); });
        int twice = CountCommands(db, c =>
        {
            IQueryable<Product> q = c.Products.Where(p => p.Price > 10);
            _ = q.ToList();
            _ = q.Count();
        });
        return (build, once, twice);
    }

    // The query captures the variable, not its value: changing it before enumeration changes the result.
    public static (int first, int second) ClosureCapturesVariable(ShopContext context)
    {
        decimal limit = 10m;
        IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
        int first = query.Count();
        limit = 40m;
        int second = query.Count();
        return (first, second);
    }

    // Filtering in memory after ToList() loads every row first.
    public static (int rowsLoaded, int result) FilterAfterToList(ShopContext context)
    {
        List<Product> all = context.Products.ToList();
        int result = all.Count(p => p.Price > 20);
        return (all.Count, result);
    }
}
```

Конец `Program.cs`:

```csharp
// 4. Deferred execution.
var (build, once, twice) = Deferred.Counts(db);
Console.WriteLine($"commands: build {build}, enumerate once {once}, enumerate twice {twice}");
var (firstCount, secondCount) = Deferred.ClosureCapturesVariable(context);
Console.WriteLine($"count before and after changing the variable: {firstCount}, {secondCount}");

// 5. Filtering after ToList.
var (loaded, result) = Deferred.FilterAfterToList(context);
Console.WriteLine($"filter after ToList: loaded {loaded} rows to keep {result}");
```

```text
commands: build 0, enumerate once 1, enumerate twice 2
count before and after changing the variable: 5, 2
filter after ToList: loaded 6 rows to keep 4
```

Разбор. Построение запроса не отправило ни одной команды (0). Один `ToList()` отправил одну, а вызов `ToList()` и затем `Count()` на одном и том же `IQueryable` отправил две: **результат не кэшируется**, каждое перечисление идёт в базу заново; если нужно использовать данные повторно, сохраните их в список. Вторая строка показывает, что запрос захватывает **переменную**, а не её значение: `limit` изменили между двумя `Count()`, и ответ стал другим (5 товаров дороже 10 до изменения и 2 дороже 40 после). Последняя строка — типичная ошибка: после `ToList()` фильтр `Where` выполняется уже в памяти, и ради четырёх нужных строк из базы загружены все шесть; на реальной таблице из миллионов строк это превращается в проблему. Фильтруйте **до** `ToList()`.

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Данные нужны только для показа (список, карточка, отчёт) | проекция `Select` в DTO |
| Нужно изменить найденные объекты и сохранить | загрузка сущности, затем [`SaveChanges`](../04-saving-data/basics.ru.md) |
| Нужна ровно одна строка (по ключу или уникальному полю) | `Single` / `SingleOrDefault`, для ключа — `Find` |
| Нужна любая подходящая, лучше первая по порядку | `OrderBy` + `First` / `FirstOrDefault` |
| Проверить, есть ли что-то | `Any`, а не `Count() > 0` и не загрузка списка |
| Посчитать | `Count`, `Sum`, `Average` в базе |
| Запрос слишком сложен для LINQ или нужна особая функция базы | сырой SQL ([модуль 12](../12-raw-sql/basics.ru.md)) |

| Критерий | Запрос в базе (`IQueryable`) | Фильтр в памяти (`IEnumerable` после `ToList`) |
|---|---|---|
| Где выполняется | в базе | в приложении |
| Сколько данных передаётся | только нужное | вся выборка до фильтра |
| Использует индексы | да | нет |
| Допустимые выражения | только переводимые в SQL | любой код C# |
| Повторное использование | запрос каждый раз заново | данные уже в памяти |

Что именно EF Core умеет переводить и что нет, как работают `Contains`, группировка и постраничность — в [продвинутой теории](advanced.ru.md). Связанные данные (товар вместе с заказами) читают способами из [модуля 07](../07-loading-related-data/basics.ru.md). Сам LINQ в памяти — [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md), а язык SQL, в который он превращается, — трек [SQL](../../../sql/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что изменится в SQL <code>CheapInStockSql</code>, если убрать <code>OrderBy</code>?</summary>

Исчезнет строка `ORDER BY`, а порядок строк станет неопределённым: база вернёт их в любом удобном порядке, в SQLite обычно по ключу. Результат `First()` без сортировки поэтому случаен; перед `First` и постраничностью сортировку задают всегда.

</details>

<details>
<summary>2. Сколько команд отправит <code>q.ToList(); q.ToList();</code>, где <code>q = context.Products.Where(...)</code>?</summary>

Две. `IQueryable` не хранит результата, каждое перечисление отправляет команду заново. Если данные нужны дважды, сохраните список в переменную и используйте её.

</details>

<details>
<summary>3. Что вернёт <code>Count(p => p.Price &gt; limit)</code> второй раз, если между вызовами изменить <code>limit</code>?</summary>

Другой результат: лямбда захватывает переменную `limit`, а не её значение на момент создания запроса, и при каждом выполнении читает текущее. В примере `limit` меняли с 10 на 40, и число товаров упало с 5 до 2. Чтобы зафиксировать значение, скопируйте его в отдельную переменную до построения запроса.

</details>

## Типичные ошибки новичков

- ❌ Вызвать `ToList()` и только потом `Where` → ✅ фильтровать до `ToList()`: иначе в память грузится вся таблица (в примере загружено 6 строк, чтобы оставить 4).
- ❌ Перечислять один `IQueryable` несколько раз, думая, что результат кэшируется → ✅ каждый раз новая команда: сохраните результат в список.
- ❌ `First()` без `OrderBy` → ✅ без сортировки «первая» строка не определена.
- ❌ `Single()` там, где допустимо несколько строк → ✅ использовать `First`.
- ❌ Загружать сущности целиком только ради показа → ✅ брать проекцию.
- ❌ `Count() > 0` ради проверки наличия → ✅ `Any()`.

## Итоги

- Запрос LINQ в EF Core — описание (`IQueryable`), которое переводится в SQL и выполняется при перечислении.
- `Where`, `OrderBy`, `Select` превращаются в `WHERE`, `ORDER BY` и список столбцов; значения уходят параметрами.
- Проекция читает меньше данных и не создаёт отслеживаемых объектов, поэтому подходит для чтения «на показ».
- Операторы `ToList`, `First`, `Single`, `Any`, `Count` запускают запрос; `Any` и `Count` выполняются в базе.
- Результат не кэшируется, переменные в запросе читаются при выполнении, а фильтровать нужно до `ToList()`.

**Дальше:** чтение освоено, теперь нужно уметь записывать. [Сохранение данных](../04-saving-data/basics.ru.md) разбирает `Add`, `Update`, `Remove`, `SaveChanges` и массовые операции.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — что переводится, `Contains`, составные запросы, постраничность, группировка
- До этого: [02 · Основы моделирования](../02-modeling-basics/basics.ru.md)
- Следующий модуль: [04 · Сохранение данных](../04-saving-data/basics.ru.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL: SELECT](../../../sql/overview.ru.md)

## Источники

- [Querying Data](https://learn.microsoft.com/en-us/ef/core/querying/)
- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
