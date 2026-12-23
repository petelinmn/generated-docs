---
title: "Тестирование: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 14-testing
part: 2
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, unit-tests]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · ORM и DbContext](../01-orm-and-dbcontext/basics.ru.md), [10 · Транзакции](../10-transactions/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Код, который работает с базой, ломается не в местах, видимых компилятору: нарушенный уникальный индекс, внешний ключ на несуществующую строку, запрос, который не переводится в SQL. Такие ошибки находят только тесты, которые выполняют код на настоящей базе. Но запускать боевую СУБД на каждый тест медленно и неудобно. Этот модуль показывает, на чём писать тесты EF Core, чтобы они были быстрыми и при этом проверяли то, что важно.

Модуль отвечает на вопросы:

1. **На какой базе тестировать**: InMemory, SQLite или настоящая СУБД.
2. **Что не проверяет провайдер InMemory** и почему на нём не стоит строить тесты.
3. **Как получить чистую базу на каждый тест** бесплатно (SQLite in-memory).
4. **Почему не стоит мокать `DbSet`.**

После модуля можно написать быстрый, изолированный и честный тест кода с EF Core. Следующий шаг — [внутреннее устройство](../15-internals/basics.ru.md): как лямбда в запросе превращается в SQL.

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка). Для тестов — отдельный проект с фреймворком xUnit v3 (стандарт для .NET в этом репозитории) и двумя провайдерами EF Core:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="11.0.0" />
    <PackageReference Include="xunit.v3" Version="4.0.3" />
    <Using Include="Xunit" />
  </ItemGroup>
</Project>
```

Положите в него файлы `Mem.cs` и `Ex02_InMemoryVsSqlite.cs` из [code/Examples/](code/Examples/); тесты репозитория лежат в [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Вспомогательный класс `Mem<TContext>` создаёт базу SQLite в памяти и выдаёт контексты над ней:

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/11-advanced-modeling
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class Mem<TContext> : IDisposable where TContext : DbContext
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");
    readonly Func<DbContextOptions<TContext>, TContext> _factory;

    public Mem(Func<DbContextOptions<TContext>, TContext> factory)
    {
        _factory = factory;
        _connection.Open();
        using TContext context = Create();
        context.Database.EnsureCreated();
    }

    public TContext Create(Action<string>? log = null)
    {
        var builder = new DbContextOptionsBuilder<TContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return _factory(builder.Options);
    }

    // The columns of a table, in order.
    public string[] Columns(string table)
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>($"SELECT name AS \"Value\" FROM pragma_table_info('{table}') ORDER BY cid").ToArray();
    }

    public string[] Tables()
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

## Что тестировать и на чём

Аналогия: репетиция спектакля. Репетиция с картонными декорациями быстра и дешева, но если в день премьеры декорации окажутся настоящими, неприятности обеспечены. Тест на «поддельной» базе проверяет поддельное поведение. Код, использующий EF Core, зависит от базы: ограничений, типов, порядка, транзакций. Варианты от простого к точному:

```mermaid
flowchart LR
    A["Провайдер InMemory<br/>максимум скорости,<br/>минимум достоверности"] --> B["SQLite in-memory<br/>быстро, реальный SQL<br/>и ограничения"] --> C["Контейнер с боевой СУБД<br/>медленнее, ваш диалект"]
```

| Вариант | Скорость | Что проверяет |
|---|---|---|
| Провайдер InMemory | максимальная | только LINQ над коллекцией, ничего реляционного |
| SQLite in-memory | высокая | реальные ограничения, SQL, транзакции, но диалект SQLite |
| Контейнер с боевой СУБД (PostgreSQL, SQL Server) | ниже | поведение именно вашей базы |

Практичный выбор: большинство тестов — на SQLite in-memory, а небольшой набор критичных (специфичные функции, блокировки, тонкости типов) — на контейнере с вашей СУБД.

## Провайдер InMemory не проверяет ограничения

Файл `Ex02_InMemoryVsSqlite.cs` содержит простую модель блога (`User` с уникальным `Email`, `Post` с внешним ключом на пользователя) и три проверки:

```csharp
// Example: what the InMemory provider does not check, and SQLite does.
// Module: entity-framework-core/14-testing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class User
{
    public int Id { get; set; }

    public string Email { get; set; } = "";

    public List<Post> Posts { get; set; } = [];
}

public class Post
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public string Title { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
}

public static class Providers
{
    public static BlogContext InMemory() =>
        new(new DbContextOptionsBuilder<BlogContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    // Each caller owns the returned database and must dispose it.
    public static Mem<BlogContext> Sqlite() => new(o => new BlogContext(o));

    // A unique index: InMemory accepts a duplicate, SQLite rejects it.
    public static (int inMemoryRows, bool sqliteThrows) UniqueIndex()
    {
        using BlogContext memory = InMemory();
        memory.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        memory.SaveChanges();

        using Mem<BlogContext> db = Sqlite();
        using BlogContext sqlite = db.Create();
        sqlite.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        bool throws = Throws<DbUpdateException>(() => sqlite.SaveChanges());
        return (memory.Users.Count(), throws);
    }

    // A foreign key to a missing parent: InMemory accepts it, SQLite rejects it.
    public static (int inMemoryRows, bool sqliteThrows) ForeignKey()
    {
        using BlogContext memory = InMemory();
        memory.Posts.Add(new Post { UserId = 999, Title = "orphan" });
        memory.SaveChanges();

        using Mem<BlogContext> db = Sqlite();
        using BlogContext sqlite = db.Create();
        sqlite.Posts.Add(new Post { UserId = 999, Title = "orphan" });
        bool throws = Throws<DbUpdateException>(() => sqlite.SaveChanges());
        return (memory.Posts.Count(), throws);
    }

    // Relational features do not exist in InMemory: raw SQL and transactions throw.
    public static (bool rawSqlThrows, bool transactionThrows) RelationalFeatures()
    {
        using BlogContext memory = InMemory();
        bool raw = Throws<InvalidOperationException>(() => memory.Database.ExecuteSqlRaw("SELECT 1"));
        bool tx = Throws<InvalidOperationException>(() => memory.Database.BeginTransaction());
        return (raw, tx);
    }

    static bool Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

Console.WriteLine(Providers.UniqueIndex());
Console.WriteLine(Providers.ForeignKey());
Console.WriteLine(Providers.RelationalFeatures());
```

```text
(2, True)
(1, True)
(True, True)
```

Разбор:

- `(2, True)`: на InMemory оба пользователя с одинаковым `Email` **сохранены** (`2`), хотя индекс объявлен уникальным. SQLite же бросил `DbUpdateException` (`True`). Провайдер InMemory — коллекция в памяти: он не знает об индексах и ограничениях.
- `(1, True)`: пост со ссылкой на несуществующего пользователя `999` InMemory принял (`1` строка), а SQLite отверг внешний ключ.
- `(True, True)`: на InMemory не работают `ExecuteSqlRaw` и `BeginTransaction`: оба бросают `InvalidOperationException`. Сырой SQL и транзакции в таких тестах проверить нельзя.

| Проверка | InMemory | SQLite |
|---|---|---|
| Уникальный индекс, дубль | сохранено 2 строки | `DbUpdateException` |
| Внешний ключ на несуществующую строку | сохранена 1 строка | `DbUpdateException` |
| `Database.ExecuteSqlRaw("SELECT 1")` | `InvalidOperationException` | работает |
| `Database.BeginTransaction()` | `InvalidOperationException` | работает |

Вывод: тест на InMemory зелёный, а в проде ошибка. Документация EF Core прямо не рекомендует InMemory для тестов, где важно поведение базы.

## SQLite in-memory

База SQLite в памяти живёт, пока открыто соединение. Откройте одно `SqliteConnection` и передайте его в `UseSqlite(connection)`: каждый новый контекст над ним увидит те же данные.

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();
var options = new DbContextOptionsBuilder<BlogContext>().UseSqlite(connection).Options;
using (var context = new BlogContext(options)) context.Database.EnsureCreated();
```

Эту работу делает `Mem<TContext>`. Закрыли соединение — база исчезла, поэтому каждый тест получает чистую базу бесплатно: тесты не влияют друг на друга и могут идти параллельно. Так выглядят настоящие тесты (xUnit):

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Demo;

public class BlogTests
{
    // Each test gets its own database: no state leaks between tests.
    [Fact]
    public void DuplicateEmailIsRejected()
    {
        using Mem<BlogContext> db = Providers.Sqlite();
        using BlogContext context = db.Create();
        context.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });

        Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public void PostIsSavedForExistingUser()
    {
        using Mem<BlogContext> db = Providers.Sqlite();
        using BlogContext context = db.Create();
        var user = new User { Email = "a@x" };
        context.Users.Add(user);
        context.SaveChanges();
        context.Posts.Add(new Post { UserId = user.Id, Title = "Hello" });
        context.SaveChanges();

        using BlogContext fresh = db.Create();
        Assert.Equal("Hello", fresh.Posts.Single().Title);
    }
}
```

Запуск: `dotnet test` (или `dotnet run` в проекте с `OutputType=Exe`); результат: `Total: 2, Errors: 0, Failed: 0`. Обратите внимание на второй тест: проверка идёт через **новый** контекст `fresh`, чтобы убедиться, что данные действительно записаны в базу, а не взяты из трекера ([модуль 08](../08-change-tracking/basics.ru.md)).

## Тесты на настоящей СУБД

SQLite — компромисс: у неё свои типы (например, `decimal` хранится как текст) и нет многих возможностей серверных баз. Поэтому небольшой набор тестов запускают на той СУБД, что стоит в проде: в контейнере (Docker) с PostgreSQL или SQL Server. Такие тесты медленнее, поэтому их помечают отдельно и пропускают, когда контейнера нет, а базу между тестами очищают или создают заново. Структура теста остаётся той же: меняется только способ получить `DbContextOptions`. Так можно проверить то, что SQLite не воспроизводит: блокировки, `rowversion`, функции базы, особенности типов и коллаций.

## Не мокайте DbSet

Соблазн: заменить `DbSet<T>` мок-объектом со списком в памяти. Это плохая идея. LINQ над списком выполняется иначе, чем SQL: регистр строк, `null`, порядок, трансляция. Запрос, который не переводится в SQL, пройдёт на моке и упадёт в проде. Мок не знает ни об ограничениях, ни о значениях по умолчанию, ни о `SaveChanges`. Репозиторий-обёртку можно подменить на уровне сервиса (тест бизнес-логики), но сам запрос проверяйте на базе.

## Что именно проверять

Не нужно тестировать сам EF Core: что `Add` добавляет, а `SaveChanges` сохраняет, проверили его авторы. Проверяют то, что написали вы. Первое — **запросы**: возвращают ли они то, что ожидается, на данных с граничными случаями (пустая коллекция, `null`, повторы). Второе — **модель**: уникальные индексы, длины, обязательность и связи действительно отвергают плохие данные. Третье — **код записи**: сохраняется ли нужный набор строк и не затрагиваются ли лишние. Четвёртое — **число команд** в критичных местах, чтобы случайный N+1 не прошёл незамеченным ([модуль 13](../13-performance/basics.ru.md)). Подготовка данных идёт через тот же контекст, а чтение результата — через новый.

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Проверить запрос, ограничение, `SaveChanges` | SQLite in-memory |
| Чистая логика сервиса, база не нужна | подмена репозитория интерфейсом (без `DbSet`) |
| Функции конкретной СУБД, блокировки, типы | контейнер с вашей СУБД |
| Быстрая проверка «запрос в принципе переводится» | SQLite in-memory |
| InMemory | почти никогда: только когда достаточно коллекции, и ограничения не важны |

| Критерий | InMemory | SQLite in-memory | Контейнер с СУБД | Мок `DbSet` |
|---|---|---|---|---|
| Скорость | максимальная | высокая | ниже | максимальная |
| Ограничения и ключи | не проверяются | проверяются | проверяются | не проверяются |
| Сырой SQL и транзакции | не работают | работают | работают | не работают |
| Диалект вашей СУБД | нет | нет (SQLite) | да | нет |
| Достоверность | низкая | средняя | высокая | очень низкая |

Общие принципы тестирования — в треке [тестирование](../../../testing/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что произойдёт с тестом <code>DuplicateEmailIsRejected</code>, если заменить SQLite на InMemory?</summary>

Он упадёт: исключения не будет, оба пользователя сохранятся (`UniqueIndex` показывает `2` для InMemory). Поэтому ограничения проверяют только на реляционной базе.

</details>

<details>
<summary>2. Почему во втором тесте результат читается через новый контекст <code>fresh</code>?</summary>

Старый контекст хранит объекты в трекере, и запрос через него может вернуть то, что лежит в памяти, а не то, что записано в базу ([модуль 08](../08-change-tracking/basics.ru.md)). Новый контекст читает прямо из базы.

</details>

<details>
<summary>3. Что произойдёт, если закрыть соединение в <code>Mem</code> между двумя вызовами <code>Create()</code>?</summary>

База SQLite в памяти исчезнет вместе с соединением: следующий контекст увидит пустую базу без таблиц. Поэтому соединение держат открытым всё время жизни теста.

</details>

## Типичные ошибки новичков

- ❌ Тесты на InMemory, зелёные при сломанных ограничениях → ✅ SQLite in-memory или контейнер.
- ❌ Мок `DbSet<T>` вместо базы → ✅ проверяйте запросы на реальной базе.
- ❌ Одна общая база на все тесты → ✅ чистая база на тест (или откат).
- ❌ Проверять результат через тот же контекст, что писал → ✅ новый контекст для чтения.
- ❌ Закрыть соединение SQLite in-memory до конца теста → ✅ держите его открытым, пока нужны данные.
- ❌ Все тесты только на SQLite, хотя в проде другая СУБД → ✅ критичное проверяйте на контейнере.

## Итоги

- Тесты кода с EF Core должны выполняться на реляционной базе: ограничения, SQL и транзакции важны.
- InMemory не проверяет ограничения и не поддерживает сырой SQL и транзакции; не стоит строить на нём тесты.
- SQLite in-memory даёт чистую базу на тест за миллисекунды; особенности вашей СУБД проверяются на контейнере.
- `DbSet` не мокают: запрос нужно проверять на базе.
- Проверку записанного делают через новый контекст.

**Дальше:** тесты и код работают, но как лямбда в запросе становится SQL-командой (деревья выражений, `Expression` вместо `Func`), показывает [внутреннее устройство](../15-internals/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — время, откат транзакции, охранный тест
- До этого: [13 · Производительность](../13-performance/basics.ru.md)
- Следующий модуль: [15 · Внутреннее устройство](../15-internals/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [Тестирование](../../../testing/overview.ru.md)

## Источники

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
