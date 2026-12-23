---
title: "ORM и DbContext: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext, dbset, sqlite]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# ORM и DbContext: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [C#](../../../csharp/overview.ru.md), [LINQ](../../../csharp/modules/07-linq/overview.ru.md), основы [SQL](../../../sql/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Приложению на C# нужно хранить данные, а реляционная база хранит строки в таблицах, не объекты. Переводить между ними вручную (писать `SELECT`, читать результат построчно, раскладывать значения по свойствам, склеивать `INSERT`) долго и ошибочно. Эта задача называется **несоответствием объектной и реляционной моделей** (object-relational impedance mismatch): у объектов есть ссылки, наследование и коллекции, а у таблиц — строки, столбцы и внешние ключи. **ORM** (object-relational mapper) берёт перевод на себя. В .NET стандартный ORM от Microsoft — **Entity Framework Core** (EF Core).

От читателя требуется знание C# и LINQ ([LINQ](../../../csharp/modules/07-linq/overview.ru.md)) и самых основ SQL. Модуль отвечает на вопросы:

1. **Что делает ORM** и из каких частей состоит EF Core.
2. **Как описать сущность и контекст** и подключить базу.
3. **Как записать и прочитать данные** и почему запись происходит не там, где вызван `Add`.
4. **Какой SQL уходит в базу** и как это увидеть.
5. **Сколько живёт контекст.**

После модуля можно создать проект с EF Core, записать и прочитать объекты через SQLite, посмотреть сгенерированный SQL и схему. Сквозной пример всего трека — магазин (`ShopContext`): в этом модуле клиенты, дальше заказы и связи. Следующий шаг — [основы моделирования](../02-modeling-basics/basics.ru.md): как управлять тем, во что превращаются классы.

## Подготовка

Нужен .NET SDK (материал трека рассчитан на EF Core 11 и .NET 11, примеры проверены на EF Core 10 и .NET 10). Создайте консольный проект и добавьте провайдер SQLite, база которого живёт в памяти и не требует установки сервера:

```bash
dotnet new console -o shop
cd shop
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

Файлы `Ex01_FirstContext.cs` и `Ex02_Options.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). `Program.cs` собирается по частям.

## Что делает ORM

Аналогия: переводчик между двумя языками. Программа говорит на языке объектов («возьми клиентов с именем Ada»), база — на языке SQL. Переводчик в обе стороны превращает вопросы в `SELECT`, а строки результата — в объекты. EF Core состоит из нескольких слоёв:

```mermaid
flowchart LR
    A["Код C#<br/>LINQ, объекты"] --> C["DbContext<br/>модель, запросы,<br/>отслеживание изменений"]
    C --> P["Провайдер<br/>SQLite / PostgreSQL /<br/>SQL Server"]
    P --> D[("База данных")]
```

- **Сущность (entity)** — обычный класс C#, представляющий строку таблицы: `Customer` — строку таблицы клиентов.
- **`DbContext`** — главный класс: точка входа для запросов и записи. Он хранит **модель** (какие сущности и как отображены на таблицы), отслеживает изменения объектов и отправляет их в базу.
- **`DbSet<T>`** — свойство контекста для одного типа сущности: набор объектов, который читают запросами LINQ и в который добавляют новые.
- **Провайдер** — подключаемая часть, знающая диалект конкретной базы. Код приложения почти не меняется при переходе с SQLite на PostgreSQL или SQL Server.
- **Отслеживание изменений (change tracking)** — контекст запоминает загруженные объекты и сам вычисляет, какие `INSERT`, `UPDATE` и `DELETE` нужны ([модуль 08](../08-change-tracking/basics.ru.md)).

Что это даёт: типизированные запросы (LINQ проверяется компилятором, опечатка в имени свойства не доживёт до запуска), единая модель (классы описывают схему, а [миграции](../06-migrations/basics.ru.md) приводят базу в соответствие с ней) и переносимость между базами. Цена — нужно понимать, какой SQL генерируется: ORM не отменяет знания SQL ([SQL](../../../sql/overview.ru.md)).

## Первый DbContext

Нужны три вещи: класс сущности, класс контекста и настройки подключения. Файл `Ex01_FirstContext.cs` содержит их все и метод, который выполняет полный цикл «записать — прочитать»:

```csharp
// Example: the smallest working EF Core program — an entity, a DbContext and a round trip through SQLite.
// Module: entity-framework-core/01-orm-and-dbcontext (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Email { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    // Each DbSet<T> is an entry point for queries and a table in the model.
    public DbSet<Customer> Customers => Set<Customer>();
}

public static class FirstContext
{
    // An in-memory SQLite database lives only as long as its connection stays open.
    public static SqliteConnection OpenInMemory()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    public static ShopContext Create(SqliteConnection connection)
    {
        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .Options;
        return new ShopContext(options);
    }

    public static List<string> RoundTrip()
    {
        using SqliteConnection connection = OpenInMemory();

        using (ShopContext context = Create(connection))
        {
            context.Database.EnsureCreated();
            context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
            context.Customers.Add(new Customer { Name = "Linus" });
            context.SaveChanges();
        }

        // A new context instance: nothing is cached, the data really comes from the database.
        using ShopContext reader = Create(connection);
        return reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
    }
}
```

- У `Customer` свойство `Id` EF Core считает первичным ключом **по соглашению** (convention): ключом считается свойство `Id` или `<Класс>Id`. Признак `required` у `Name` и тип `string?` у `Email` определяют, будет ли столбец обязательным (`NOT NULL`) или допускающим `NULL`.
- `ShopContext` наследует `DbContext` и объявляет `DbSet<Customer>`. Параметры (провайдер, строка подключения) контекст получает в конструкторе через `DbContextOptions<ShopContext>`, поэтому он не знает, с какой базой работает.
- `OpenInMemory` открывает соединение с базой SQLite в памяти. Такая база живёт, пока открыто соединение, поэтому его держат открытым и передают в `UseSqlite`.
- `Create` собирает настройки через `DbContextOptionsBuilder` и вызывает `UseSqlite`.

`RoundTrip` вызывает `EnsureCreated()`, который создаёт схему, если базы ещё нет: это удобно для примеров и тестов, а в реальных приложениях схему ведут миграциями ([модуль 06](../06-migrations/basics.ru.md)). Следующий код выводит состояние сущности на каждом шаге. Начало `Program.cs`:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

// 1. Add only marks the object in memory; SaveChanges writes it.
using var connection = FirstContext.OpenInMemory();
using (ShopContext context = FirstContext.Create(connection))
{
    context.Database.EnsureCreated();

    var ada = new Customer { Name = "Ada", Email = "ada@example.com" };
    Console.WriteLine($"before Add: {context.Entry(ada).State}");
    context.Customers.Add(ada);
    Console.WriteLine($"after Add: {context.Entry(ada).State}, Id = {ada.Id}");
    context.Customers.Add(new Customer { Name = "Linus" });
    int rows = context.SaveChanges();
    Console.WriteLine($"SaveChanges wrote {rows} rows, Id = {ada.Id}, state {context.Entry(ada).State}");
}

// 2. A new context reads from the database, not from memory.
using (ShopContext reader = FirstContext.Create(connection))
{
    List<string> names = reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
    Console.WriteLine($"names: {string.Join(", ", names)}");
}
```

```text
before Add: Detached
after Add: Added, Id = 0
SaveChanges wrote 2 rows, Id = 1, state Unchanged
names: Ada, Linus
```

Разбор. Новый объект неизвестен контексту: состояние `Detached` («не отслеживается»). `Add` лишь помечает его как `Added` («новый») в памяти контекста, в базу ничего не уходит, и `Id` остаётся нулём. `SaveChanges()` отправляет накопленные изменения **в одной транзакции**, возвращает число затронутых строк (2) и записывает в объект ключ, выданный базой (`Id = 1`); состояние становится `Unchanged` (совпадает с базой). Второй контекст создан заново и читает из базы: имена `Ada` и `Linus` действительно сохранены.

## Какой SQL уходит в базу

Ни один запрос LINQ не выполняется в C#: EF Core переводит его в SQL. Увидеть этот SQL можно тремя способами; файл `Ex02_Options.cs` показывает их все:

```csharp
// Example: looking at what EF Core sends to the database — ToQueryString, LogTo and the generated schema.
// Module: entity-framework-core/01-orm-and-dbcontext (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class Diagnostics
{
    // ToQueryString shows the SQL without running the query.
    public static string QuerySql(ShopContext context, string name) =>
        context.Customers.Where(c => c.Name == name).ToQueryString();

    // LogTo receives every log message; the filter keeps only executed commands.
    public static ShopContext CreateLogged(SqliteConnection connection, List<string> log)
    {
        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .LogTo(log.Add, [RelationalEventId.CommandExecuted])
            .Options;
        return new ShopContext(options);
    }

    public static List<string> CapturedCommands()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        var log = new List<string>();
        using ShopContext context = CreateLogged(connection, log);

        context.Database.EnsureCreated();
        log.Clear(); // drop the CREATE TABLE commands, keep the demo short

        context.Customers.Add(new Customer { Name = "Ada" });
        context.SaveChanges();
        _ = context.Customers.Count();

        // A message is "info: <time> <event> ...", then the SQL on the following lines: keep only the SQL.
        return log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
    }

    // The script EF Core would run for the current model.
    public static string CreateScript()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        using ShopContext context = FirstContext.Create(connection);
        return context.Database.GenerateCreateScript();
    }
}
```

- `ToQueryString()` показывает SQL запроса, не выполняя его;
- `GenerateCreateScript()` показывает схему, которую создаст `EnsureCreated`;
- `LogTo` в настройках отправляет каждое событие журнала в метод, а фильтр `RelationalEventId.CommandExecuted` оставляет только выполненные команды.

Продолжение `Program.cs`:

```csharp
// 3. The SQL behind a query, without running it.
using (ShopContext context = FirstContext.Create(connection))
{
    Console.WriteLine(Diagnostics.QuerySql(context, "Ada"));
}

// 4. The schema EF Core creates for the model.
Console.WriteLine(Diagnostics.CreateScript());

// 5. The commands EF Core really executes.
foreach (string sql in Diagnostics.CapturedCommands()) Console.WriteLine($"executed: {sql}");
```

```text
.param set @name 'Ada'

SELECT "c"."Id", "c"."Email", "c"."Name"
FROM "Customers" AS "c"
WHERE "c"."Name" = @name
CREATE TABLE "Customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Customers" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NULL
);

executed: Executed DbCommand (0ms) [Parameters=[@p0='?', @p1='?' (Size = 3)], CommandType='Text', CommandTimeout='30'] INSERT INTO "Customers" ("Email", "Name") VALUES (@p0, @p1) RETURNING "Id";
executed: Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30'] SELECT COUNT(*) FROM "Customers" AS "c"
```

Разбор. Значение `"Ada"` не вставлено в текст запроса, а передано **параметром** `@name`: это защита от SQL-инъекций и условие для кэширования планов в базе. Имя таблицы `Customers` взято из имени свойства `DbSet`, а не из имени класса. Схема показывает, как сработали соглашения: `Id` стал автоинкрементным ключом, `required` дал `NOT NULL`, а `string?` — `NULL`. Из журнала видно, что `SaveChanges` отправил один `INSERT` и вернул выданный ключ (`RETURNING "Id"`), а `Count()` превратился в `SELECT COUNT(*)`, то есть подсчёт выполнился в базе, а не в памяти (параметры в журнале скрыты как `'?'`: значения по умолчанию не пишутся в журнал, чтобы не раскрыть данные).

## Контекст живёт недолго

`DbContext` — лёгкий объект: его создают на **одну единицу работы** (запрос веб-приложения, одну операцию) и сразу освобождают через `using`. Он хранит отслеживаемые объекты и поэтому не должен жить долго: объекты накапливаются, данные устаревают, а сам класс **не потокобезопасен**. Не храните контекст в поле долгоживущего объекта и не делайте один контекст на всё приложение. В веб-приложении контекст регистрируют в контейнере внедрения зависимостей (`AddDbContext`) со временем жизни «на запрос». Фабрики и пулы контекстов разобраны в [продвинутой теории](advanced.ru.md).

## Когда использовать

| Ситуация | Что подходит |
|---|---|
| Типичное приложение: создание, чтение, изменение и удаление сущностей | EF Core |
| Модель данных часто меняется, схема ведётся из кода | EF Core с миграциями |
| Нужно разрабатывать под разные базы данных | EF Core: меняется провайдер |
| Сложный отчёт или тяжёлый запрос, критичный к производительности | сырой SQL ([модуль 12](../12-raw-sql/basics.ru.md)) или Dapper рядом с EF Core |
| Нужен полный контроль над SQL, простое отображение результата | Dapper, ADO.NET |
| Миллионы строк массовой загрузки | специальные средства базы (`COPY`, `SqlBulkCopy`) |

| Критерий | ADO.NET | Dapper | EF Core |
|---|---|---|---|
| Контроль над SQL | полный | полный | ограничен, возможен сырой SQL |
| Объём кода для типового CRUD | большой | средний | малый |
| Отслеживание изменений | нет | нет | есть |
| Типизированные запросы | нет | нет (строки SQL) | LINQ |
| Миграции схемы | нет | нет | есть |
| Накладные расходы | минимальные | малые | больше |
| Переносимость между базами | нет | частично | через провайдеры |

Подробнее о соседнем инструменте — [Dapper](../../../csharp/libraries/dapper/overview.ru.md); общий обзор EF Core в рамках языка — [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md); сам SQL — трек [SQL](../../../sql/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что выведут первые две строки, если убрать вызов <code>context.Customers.Add(ada)</code>, а <code>SaveChanges</code> оставить?</summary>

`before Add: Detached` останется, а `after Add` покажет `Detached`: объект контексту не передан. `SaveChanges` запишет только второго клиента (1 строка), и Ада в базу не попадёт. Контекст знает только о том, что ему передали или что он загрузил.

</details>

<details>
<summary>2. Что случится, если в <code>OpenInMemory</code> не вызывать <code>connection.Open()</code> и использовать <code>DataSource=:memory:</code>?</summary>

EF Core откроет закрытое соединение сам и закроет после каждой операции, а база в памяти исчезнет вместе с ним. Уже `SaveChanges` после `EnsureCreated` завершится ошибкой `SQLite Error 1: 'no such table: Customers'`: таблицу создали в базе, которой больше нет. Поэтому открытое соединение держат до конца работы.

</details>

<details>
<summary>3. Как изменится схема, если сделать свойство <code>Email</code> типом <code>string</code> без вопросительного знака?</summary>

Столбец станет `"Email" TEXT NOT NULL`: при включённых nullable-контекстах `string` без `?` означает обязательное значение. Запись `Linus` без почты тогда нарушит ограничение, и `SaveChanges` завершится ошибкой.

</details>

## Типичные ошибки новичков

- ❌ Забыть `SaveChanges()` → ✅ `Add` и изменения свойств остаются в памяти, пока не вызван `SaveChanges`.
- ❌ `DataSource=:memory:` со строкой подключения и без открытого соединения → ✅ откройте одно `SqliteConnection` и передайте в `UseSqlite`; иначе `SQLite Error 1: 'no such table'`.
- ❌ Ожидать, что таблица называется как класс → ✅ имя берётся из свойства `DbSet`: `DbSet<Item> Clients` даст таблицу `Clients`.
- ❌ Один статический контекст на всё приложение → ✅ контекст на единицу работы.
- ❌ Применять `EnsureCreated` вместе с миграциями → ✅ выбрать одно из двух.
- ❌ Не смотреть на SQL → ✅ проверять `ToQueryString()` и журнал: ORM скрывает, но не отменяет SQL.

## Итоги

- ORM переводит между объектами C# и строками таблиц; в EF Core это `DbContext` с моделью и отслеживанием изменений, `DbSet<T>` для сущностей и провайдер для конкретной базы.
- Сущность — обычный класс; ключ, обязательность и имена таблицы и столбцов определяют соглашения.
- `Add` меняет состояние объекта в памяти, а запись в одной транзакции выполняет `SaveChanges`.
- LINQ превращается в параметризованный SQL, который можно посмотреть через `ToQueryString`, `GenerateCreateScript` и журнал.
- `DbContext` живёт на одну единицу работы и не потокобезопасен.

**Дальше:** контекст использует соглашения, но часто их недостаточно. [Основы моделирования](../02-modeling-basics/basics.ru.md) показывают, как настроить ключи, свойства и столбцы через атрибуты и Fluent API.

## Связанные материалы

- Обзор модуля: [ORM и DbContext](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — настройка, время жизни, фабрики и пулы
- Следующий модуль: [02 · Основы моделирования](../02-modeling-basics/basics.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md) — то же в одном модуле
- [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md) — язык запросов
- [SQL: основы](../../../sql/overview.ru.md)

## Источники

- [Getting Started with EF Core](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Logging, Events, and Diagnostics](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/)
