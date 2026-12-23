---
title: "Сырой SQL: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Сырой SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md), [10 · Транзакции](../10-transactions/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

LINQ из [модуля 03](../03-querying-with-linq/basics.ru.md) покрывает большинство запросов, но не все. Иногда нужна оконная функция, подсказка оптимизатору, вызов функции базы или готовый отчётный запрос, который проще написать на SQL, чем выразить в LINQ. EF Core позволяет отправить свой SQL и при этом получить объекты, а не строки. Этот модуль показывает, как делать это безопасно.

Модуль отвечает на вопросы:

1. **Как выполнить свой `SELECT`** и получить сущности (`FromSql`).
2. **Как получить скаляры и произвольные объекты** (`SqlQuery`) и **выполнить команду** (`ExecuteSql`).
3. **Как комбинировать сырой SQL с LINQ.**
4. **Что такое SQL-инъекция** и как EF Core защищает от неё.

После модуля можно писать сырой SQL там, где LINQ не хватает, и не открыть дыру в безопасности. Следующий шаг — [производительность](../13-performance/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) и модель магазина: [code/Examples/Shop.cs](code/Examples/Shop.cs) (полностью показана в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка)). Положите `Shop.cs`, `Ex02_FromSql.cs` и `Ex03_SqlQuery.cs` рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). В тестовых данных 6 товаров с остатками 10, 0, 7, 30, 5 и 100. Каждый пример получает свежую базу.

## Когда LINQ недостаточно

Аналогия: переводчик. LINQ — это перевод ваших запросов на SQL, который EF Core делает за вас. Обычно перевод точен, но у переводчика ограниченный словарь: специфичные функции базы, сложные отчёты, запросы по представлениям (view) и хранимым процедурам он не знает. Тогда можно написать фразу на языке базы самому. Цена: SQL привязан к конкретной СУБД, а ответственность за безопасность и корректность лежит на авторе.

```mermaid
flowchart LR
    L["LINQ"] -- "переводит EF Core" --> SQL["SQL"]
    R["Свой SQL:<br/>FromSql / SqlQuery / ExecuteSql"] --> SQL
    SQL --> DB[("База")]
    DB --> O["Сущности, DTO, скаляры, число строк"]
```

| Метод | Что возвращает | Для чего |
|---|---|---|
| `FromSql` | `IQueryable<T>` сущностей | свой `SELECT`, результат — отслеживаемые сущности |
| `Database.SqlQuery<T>` | `IQueryable<T>` любых типов | скаляры и DTO, не обязательно сущности |
| `Database.ExecuteSql` | число затронутых строк | `UPDATE`, `DELETE`, `INSERT`, вызов процедуры |

## FromSql

Файл `Ex02_FromSql.cs`:

```csharp
// Example: FromSql, parameters, composition and SQL injection.
// Module: entity-framework-core/12-raw-sql (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class FromSqlExamples
{
    static string OneLine(string message) => string.Join(' ', message.Split('\n').Skip(1).Select(l => l.Trim()));

    // An interpolated string becomes a parameter, not a part of the SQL text.
    public static (string[] names, string sql) Interpolated(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        int min = 7;
        string[] names = context.Products.FromSql($"SELECT * FROM Products WHERE Stock >= {min}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        return (names, OneLine(log.Single()));
    }

    // Gotcha: SQLite stores decimal as TEXT; in raw SQL the comparison is textual ('5' >= '30'), unlike in LINQ.
    public static (string[] rawSql, string[] linq) DecimalComparesAsText(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        decimal min = 30m;
        string[] raw = context.Products.FromSql($"SELECT * FROM Products WHERE Price >= {min}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        string[] linq = context.Products.Where(p => p.Price >= min).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        return (raw, linq);
    }

    // The result of FromSql is composable: LINQ wraps it as a subquery.
    public static string Composed(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        _ = context.Products.FromSql($"SELECT * FROM Products").Where(p => p.Stock > 0).OrderBy(p => p.Price).ToList();
        return OneLine(log.Single());
    }

    // Include works on top of FromSql when the SQL returns all entity columns.
    public static int WithInclude(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.FromSql($"SELECT * FROM Products").Include(p => p.Category).Count(p => p.Category!.Name == "Toys");
    }

    // Concatenation is injectable: the quote breaks out of the literal and the filter is gone.
    public static (int injected, int parameterized) Injection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        string evil = "x' OR '1'='1";
#pragma warning disable EF1002
        int injected = context.Products.FromSqlRaw("SELECT * FROM Products WHERE Name = '" + evil + "'").Count();
#pragma warning restore EF1002
        int safe = context.Products.FromSql($"SELECT * FROM Products WHERE Name = {evil}").Count();
        return (injected, safe);
    }

    // FromSqlRaw with explicit parameters is the safe non-interpolated form.
    public static string[] RawWithParameter(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products
            .FromSqlRaw("SELECT * FROM Products WHERE CategoryId = @category", new SqliteParameter("@category", 1))
            .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
    }

    // A query that skips a column the entity needs fails at materialization.
    public static string MissingColumn(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        try
        {
            _ = context.Products.FromSql($"SELECT Id, Name FROM Products").ToList();
            return "ok";
        }
        catch (Exception e)
        {
            return e.GetType().Name;
        }
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh())
{
    var (names, sql) = FromSqlExamples.Interpolated(db);
    Console.WriteLine($"[{string.Join(", ", names)}]\n{sql}");
}
```

```text
[C# in Depth, Cards, Puzzle, Robot]
Executed DbCommand (1ms) [Parameters=[p0='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30'] SELECT "e"."Name" FROM ( SELECT * FROM Products WHERE Stock >= @p0 ) AS "e" ORDER BY "e"."Name"
```

Разбор. В метод передана **интерполированная строка** `$"... {min}"`, но EF Core не склеивает её в текст: `FromSql` принимает особый тип (`FormattableString`), видит значение `min` отдельно и превращает его в параметр `@p0`. Вторая строка вывода — отправленная команда: `Stock >= @p0`, значение передано параметром. Поэтому запись с `$` в `FromSql` безопасна. Результат — четыре товара с остатком не меньше 7.

## Составление с LINQ

Результат `FromSql` — обычный `IQueryable`. EF Core оборачивает ваш SQL в подзапрос и добавляет остальное:

```csharp
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.Composed(db));
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.WithInclude(db));
```

```text
Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30'] SELECT "e"."Id", "e"."CategoryId", "e"."Name", "e"."Price", "e"."Stock" FROM ( SELECT * FROM Products ) AS "e" WHERE "e"."Stock" > 0 ORDER BY "e"."Price" COLLATE EF_DECIMAL
2
```

Ваш `SELECT * FROM Products` стал подзапросом, а `Where` и `OrderBy` из LINQ применены поверх. `WithInclude` вернул `2`: `Include(p => p.Category)` работает над `FromSql` (в базе два товара из категории Toys), при условии, что SQL возвращает **все столбцы** сущности. Если столбцов не хватает, материализация падает:

```csharp
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.MissingColumn(db));
```

```text
InvalidOperationException
```

В `SELECT Id, Name FROM Products` нет `Price`, `Stock` и `CategoryId`, и EF Core не может заполнить объект. Ограничения составления: сырой SQL должен быть запросом `SELECT` (вызов хранимой процедуры составлять нельзя), имена столбцов должны совпадать со свойствами, а `ORDER BY` внутри подзапроса документацией не гарантируется, поэтому сортировку делают в LINQ.

## Ловушка типов: decimal в SQLite

Сырой SQL работает по правилам самой базы, а не по правилам LINQ. В SQLite нет типа `decimal`: цены хранятся как `TEXT`, и в сыром SQL сравнение идёт как строк.

```csharp
using (var db = Fresh())
{
    var (raw, linq) = FromSqlExamples.DecimalComparesAsText(db);
    Console.WriteLine($"raw [{string.Join(", ", raw)}] linq [{string.Join(", ", linq)}]");
}
```

```text
raw [C# in Depth, Cards, Chess, EF Core in Action] linq [C# in Depth, Chess, EF Core in Action]
```

В запросе `Price >= 30` сырой SQL включил `Cards` (цена `5`): как строка `'5'` больше `'30'`. LINQ-версия правильно не включила: EF Core переводит сравнение чисел для SQLite по-своему (так же, как `COLLATE EF_DECIMAL` в `ORDER BY` выше). Это особенность SQLite, в SQL Server и PostgreSQL тип `decimal` настоящий. Вывод общий: при переходе на сырой SQL проверяйте семантику типов на своей СУБД.

## Скаляры, DTO и команды

`FromSql` возвращает сущности. Для остального служит `context.Database`: `SqlQuery<T>` возвращает значения любых типов (скаляры и DTO), `ExecuteSql` — число затронутых строк. Файл `Ex03_SqlQuery.cs`:

```csharp
// Example: SqlQuery for scalars and DTOs, ExecuteSql for commands.
// Module: entity-framework-core/12-raw-sql (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

// A DTO that is not an entity: columns are matched by name.
public record CategoryTotal(string Category, decimal Total);

public static class SqlQueryExamples
{
    // Scalars must be returned in a column named Value.
    public static int[] Scalars(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<int>($"SELECT Stock AS Value FROM Products ORDER BY Id").ToArray();
    }

    public static CategoryTotal[] Dto(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CategoryTotal>($"""
            SELECT c.Name AS Category, SUM(p.Price * p.Stock) AS Total
            FROM Products p JOIN Categories c ON c.Id = p.CategoryId
            GROUP BY c.Name ORDER BY c.Name
            """).ToArray();
    }

    // The DTO query is composable as well.
    public static string[] DtoComposed(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CategoryTotal>($"SELECT c.Name AS Category, 1.0 AS Total FROM Categories c")
            .Where(t => t.Category != "Toys").OrderBy(t => t.Category).Select(t => t.Category).ToArray();
    }

    // ExecuteSql sends a command and returns the number of affected rows; the tracker knows nothing about it.
    public static (int rows, decimal tracked, decimal inDatabase) ExecuteSqlVsTracker(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        int rows = context.Database.ExecuteSql($"UPDATE Products SET Price = Price + 1 WHERE CategoryId = {robot.CategoryId}");
        decimal inDb = context.Database.SqlQuery<decimal>($"SELECT Price AS Value FROM Products WHERE Id = {robot.Id}").Single();
        return (rows, robot.Price, inDb);
    }

    // Dynamic identifiers cannot be parameters: validate against a whitelist.
    public static string SafeOrder(ShopDatabase db, string column)
    {
        string[] allowed = ["Name", "Stock"];
        if (!allowed.Contains(column))
        {
            throw new ArgumentException("column is not allowed", nameof(column));
        }

        using ShopContext context = db.CreateContext();
#pragma warning disable EF1002
        return context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First().Name;
#pragma warning restore EF1002
    }
}
```

```csharp
using (var db = Fresh()) Console.WriteLine(string.Join(",", SqlQueryExamples.Scalars(db)));
using (var db = Fresh()) Console.WriteLine(string.Join(" | ", SqlQueryExamples.Dto(db)));
using (var db = Fresh()) Console.WriteLine(SqlQueryExamples.ExecuteSqlVsTracker(db));
```

```text
10,0,7,30,5,100
CategoryTotal { Category = Books, Total = 450.0 } | CategoryTotal { Category = Games, Total = 650.0 } | CategoryTotal { Category = Toys, Total = 535.0 }
(2, 25.0, 26.0)
```

Разбор:

- `10,0,7,30,5,100` — остатки шести товаров. Для скаляров столбец должен называться `Value` (`SELECT Stock AS Value`).
- Строка с `CategoryTotal` — DTO: произвольный класс, не сущность. Столбцы результата сопоставляются со свойствами по имени. Так удобно получать отчёты по нескольким таблицам.
- `(2, 25.0, 26.0)` — `ExecuteSql` затронул 2 строки (две игрушки). Но объект `robot`, загруженный до команды, хранит цену `25.0`, а в базе уже `26.0`. Трекер ничего не знает о сыром SQL: данные в памяти устарели ([модуль 08](../08-change-tracking/basics.ru.md)). Если после команды нужны свежие данные, их перечитывают (`Reload`).

## SQL-инъекция

Это главный риск сырого SQL. **SQL-инъекция** (SQL injection) — внедрение чужого SQL через пользовательский ввод: если значение склеивается в текст запроса, ввод может «разорвать» строковый литерал и изменить смысл команды.

```csharp
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.Injection(db));
```

```text
(6, 0)
```

Ввод `x' OR '1'='1` при конкатенации в `FromSqlRaw("... WHERE Name = '" + evil + "'")` превратил условие в «всегда истина» и вернул **все 6 строк**. Интерполяция в `FromSql($"... {evil}")` отправила значение параметром и вернула `0` строк: товара с таким именем нет. Правило: **значения — только параметрами**. Если нужен `FromSqlRaw`, передавайте параметры явно:

```csharp
using (var db = Fresh()) Console.WriteLine(string.Join(", ", FromSqlExamples.RawWithParameter(db)));
```

```text
C# in Depth, EF Core in Action
```

Параметр `@category` с `SqliteParameter` — безопасная форма без интерполяции. Опасная ловушка: `FromSqlRaw($"...{x}")` выглядит как интерполяция, но `$` склеивает строку ещё до вызова. Компилятор предупредит анализатором `EF1002`; предупреждение нельзя подавлять, не убедившись, что значение не из ввода. Имена столбцов и таблиц параметром передать нельзя, их проверяют по белому списку, как в `SafeOrder` выше ([продвинутая теория](advanced.ru.md)).

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Запрос выражается в LINQ | LINQ (переносимость, проверка компилятором) |
| Оконные функции, `CTE`, специфика СУБД | `FromSql` / `SqlQuery` |
| Отчёт по нескольким таблицам в DTO | `SqlQuery<T>` или проекция LINQ |
| Массовое изменение по условию | `ExecuteUpdate`/`ExecuteDelete`; сложнее — `ExecuteSql` |
| Вызов хранимой процедуры | `FromSql("EXEC ...")` / `ExecuteSql` (не составляется) |
| Нужна максимальная скорость и полный контроль над SQL | Dapper рядом с EF Core |

| Критерий | LINQ | `FromSql` / `SqlQuery` | Dapper |
|---|---|---|---|
| Переносимость между СУБД | да | нет | нет |
| Проверка на этапе компиляции | да | нет (строка) | нет |
| Отслеживание изменений | да | только `FromSql` с сущностями | нет |
| Безопасность по умолчанию | да | при интерполяции `FromSql` | параметры вручную |
| Возможности SQL | ограничены переводом | любые | любые |

Подробнее о запросах — в треке [SQL](../../../sql/overview.ru.md), об SQL-инъекциях — в треке [безопасность приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что вернёт <code>Injection</code>, если заменить <code>FromSqlRaw</code> на <code>FromSql</code> с интерполяцией в первой строке?</summary>

`(0, 0)`: значение уйдёт параметром, поэтому поиск по имени `x' OR '1'='1` не найдёт ничего. Опасность создаёт именно конкатенация.

</details>

<details>
<summary>2. Почему <code>SqlQuery&lt;int&gt;("SELECT Stock FROM Products")</code> не сработает?</summary>

Для скаляров EF Core ожидает столбец `Value`: нужно `SELECT Stock AS Value ...`. Для DTO столбцы сопоставляются со свойствами класса по имени.

</details>

<details>
<summary>3. Сохранится ли <code>ExecuteSql</code>-изменение, если затем вызвать <code>SaveChanges()</code> без изменений в трекере?</summary>

Изменение уже в базе: `ExecuteSql` выполняется сразу, отдельной командой, и `SaveChanges` для него не нужен. Но без явной транзакции команду нельзя откатить вместе с `SaveChanges` ([модуль 10](../10-transactions/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ `FromSqlRaw($"... {x}")` или конкатенация значений → ✅ `FromSql($"... {x}")` или явные параметры.
- ❌ `SELECT *` в `FromSql` с лишними или недостающими столбцами → ✅ перечислите все столбцы сущности.
- ❌ Ожидать, что `ORDER BY` в сыром SQL переживёт составление → ✅ сортируйте в LINQ.
- ❌ Подставлять имя столбца или таблицы параметром → ✅ белый список допустимых имён.
- ❌ Считать, что трекер видит результат `ExecuteSql` → ✅ перечитайте данные или откройте новый контекст.
- ❌ Использовать сырой SQL там, где хватает LINQ → ✅ он привязывает код к СУБД и обходит проверку компилятора.

## Итоги

- Сырой SQL подключается через `FromSql` (сущности), `SqlQuery<T>` (скаляры и DTO) и `ExecuteSql` (команды).
- Интерполированная строка в `FromSql` превращается в параметры; значения нельзя склеивать в текст.
- Результат `FromSql` составляется с LINQ как подзапрос, но должен возвращать все столбцы сущности.
- Сырой SQL работает по правилам СУБД, а `ExecuteSql` невидим для трекера.
- Имена столбцов и таблиц проверяются белым списком, а не параметрами.

**Дальше:** когда запросы работают, встаёт вопрос скорости: [производительность](../13-performance/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — `SqlQuery`, `ExecuteSql`, идентификаторы, хранимые процедуры
- До этого: [11 · Продвинутое моделирование](../11-advanced-modeling/basics.ru.md)
- Следующий модуль: [13 · Производительность](../13-performance/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL](../../../sql/overview.ru.md)

## Источники

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Querying: raw SQL and parameters](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries#passing-parameters)
