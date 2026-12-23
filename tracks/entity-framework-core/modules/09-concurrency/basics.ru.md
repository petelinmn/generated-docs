---
title: "Конкурентность: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, lost-update]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Конкурентность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Сохранение данных](../04-saving-data/basics.ru.md), [08 · Отслеживание изменений](../08-change-tracking/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 08](../08-change-tracking/basics.ru.md) выяснилось: контекст держит копию данных и не знает, что строку изменил другой пользователь. Пока приложение работает с одним пользователем, это незаметно. В веб-сервисе две операции над одной строкой — обычное дело, и без защиты одна из них молча затирает другую. Этот модуль показывает, как EF Core обнаруживает такое столкновение и что делать после этого.

Модуль отвечает на вопросы:

1. **Что такое потерянное обновление** и почему оно опасно.
2. **Что такое оптимистичная конкурентность** и маркер конкурентности.
3. **Как выглядит конфликт** в коде и в SQL.
4. **Как его разрешить**: взять данные из базы, оставить свои или объединить.

После модуля можно защитить изменяемую строку от потерянных обновлений и обработать конфликт. Следующий шаг — [транзакции](../10-transactions/basics.ru.md): как объединить несколько операций так, чтобы они выполнялись целиком или не выполнялись совсем.

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) с пакетом `Microsoft.EntityFrameworkCore.Sqlite`. Модель этого модуля — банковские счета: файл `Bank.cs` ([code/Examples/Bank.cs](code/Examples/Bank.cs)) содержит сущности `Account` и `Ticket`, контекст `BankContext` и класс `BankDatabase`, который создаёт базу в памяти с двумя счетами (`Ada` — 100, `Linus` — 50) и одним билетом. Положите `Bank.cs`, `Ex02_Conflict.cs` и `Ex03_Resolution.cs` рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Каждый пример получает свежую базу.

```csharp
// Model for the concurrency module: accounts guarded by concurrency tokens.
// Module: entity-framework-core/09-concurrency
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Account
{
    public int Id { get; set; }

    public required string Owner { get; set; }

    // A concurrency token: every UPDATE/DELETE adds "AND Balance = <original value>" to its WHERE.
    public decimal Balance { get; set; }

    public string? Note { get; set; }
}

// SQLite has no automatic row version, so this entity keeps its own counter that the application bumps.
public class Ticket
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int Version { get; set; }
}

public class BankContext(DbContextOptions<BankContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
        modelBuilder.Entity<Ticket>().Property(t => t.Version).IsConcurrencyToken();
    }
}

public sealed class BankDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public BankDatabase()
    {
        _connection.Open();
        using BankContext context = CreateContext();
        context.Database.EnsureCreated();
        context.Accounts.AddRange(new Account { Owner = "Ada", Balance = 100m }, new Account { Owner = "Linus", Balance = 50m });
        context.Tickets.Add(new Ticket { Title = "Bug", Version = 1 });
        context.SaveChanges();
    }

    public BankContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<BankContext> builder = new DbContextOptionsBuilder<BankContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new BankContext(builder.Options);
    }

    public decimal BalanceOf(string owner)
    {
        using BankContext context = CreateContext();
        return context.Accounts.Single(a => a.Owner == owner).Balance;
    }

    public void Dispose() => _connection.Dispose();
}
```

## Потерянное обновление

Аналогия: два редактора правят одну статью по копиям файла. Первый добавил абзац и сохранил, второй, не видя этого, исправил опечатку и сохранил свою копию целиком: абзац первого исчез. Так же с данными: два пользователя открыли один счёт с балансом 100; первый добавил 10, второй — 20. Каждый прочитал `100`, первый записал `110`, второй `120`, и второй `UPDATE` затёр первое изменение. Правильный итог — `130`. Такая ошибка называется **потерянным обновлением** (lost update); она не даёт исключений и в логе незаметна.

```mermaid
sequenceDiagram
    participant A as Пользователь A
    participant DB as База
    participant B as Пользователь B
    A->>DB: прочитать баланс (100)
    B->>DB: прочитать баланс (100)
    A->>DB: записать 110
    B->>DB: записать 120 (затирает 110)
```

Есть два подхода. **Пессимистичный**: заблокировать строку на время работы пользователя, остальные ждут. **Оптимистичный**: не блокировать, а при записи проверить, не изменилась ли строка с момента чтения. EF Core из коробки поддерживает второй: блокировки на время работы человека плохо масштабируются, а конфликты в большинстве систем редки.

## Маркер конкурентности

Свойство, по которому EF Core проверяет «строка не менялась», называется **маркером конкурентности** (concurrency token). В `Bank.cs` это `Balance`:

```csharp
modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
// or [ConcurrencyCheck] on the property
```

При обновлении EF Core запоминает значение маркера, прочитанное из базы, и добавляет его в условие `WHERE`. Файл `Ex02_Conflict.cs`:

```csharp
// Example: a lost update that EF Core detects with a concurrency token.
// Module: entity-framework-core/09-concurrency (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Conflict
{
    // Two users load the same account; the second save fails because the balance changed under it.
    public static (string exception, decimal balance) SecondWriterFails(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Account a1 = first.Accounts.Single(a => a.Owner == "Ada");
        Account a2 = second.Accounts.Single(a => a.Owner == "Ada");

        a1.Balance += 10;
        first.SaveChanges();

        a2.Balance += 20;
        string name;
        try
        {
            second.SaveChanges();
            name = "none";
        }
        catch (DbUpdateConcurrencyException)
        {
            name = nameof(DbUpdateConcurrencyException);
        }

        return (name, db.BalanceOf("Ada"));
    }

    // The token joins the WHERE clause: this is how the conflict is noticed.
    public static string UpdateSql(BankDatabase db)
    {
        var log = new List<string>();
        using BankContext context = db.CreateContext(log.Add);
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        ada.Balance += 1;
        log.Clear();
        context.SaveChanges();
        return string.Join(' ', log.Single().Split('\n').Skip(1).Select(l => l.Trim()));
    }

    // The token is checked for every UPDATE of the row: changing only another column conflicts as well.
    public static (bool failed, string? note) NonTokenColumn(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Account a1 = first.Accounts.Single(a => a.Owner == "Ada");
        Account a2 = second.Accounts.Single(a => a.Owner == "Ada");

        a1.Balance += 10;
        first.SaveChanges();

        a2.Note = "vip";
        bool failed = false;
        try
        {
            second.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            failed = true;
        }

        using BankContext fresh = db.CreateContext();
        return (failed, fresh.Accounts.Single(a => a.Owner == "Ada").Note);
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

static BankDatabase Fresh() => new();

using (var db = Fresh()) Console.WriteLine(Conflict.SecondWriterFails(db));
using (var db = Fresh()) Console.WriteLine(Conflict.UpdateSql(db));
using (var db = Fresh()) Console.WriteLine(Conflict.NonTokenColumn(db));
```

```text
(DbUpdateConcurrencyException, 110.0)
Executed DbCommand (0ms) [Parameters=[@p1='?' (DbType = Int32), @p0='?' (DbType = Decimal), @p2='?' (DbType = Decimal)], CommandType='Text', CommandTimeout='30'] UPDATE "Accounts" SET "Balance" = @p0 WHERE "Id" = @p1 AND "Balance" = @p2 RETURNING 1;
(True, )
```

Разбор:

- `(DbUpdateConcurrencyException, 110.0)`. Оба контекста прочитали `100`. Первый записал `110`. Второй попытался записать `120`, но условие `WHERE "Balance" = 100` ничему не соответствует: строка уже содержит `110`. Затронуто **0 строк**, и EF Core бросил `DbUpdateConcurrencyException`. В базе осталось `110` — ничего не потеряно молча.
- Вторая строка показывает команду: `UPDATE "Accounts" SET "Balance" = @p0 WHERE "Id" = @p1 AND "Balance" = @p2`. Параметр `@p2` — исходное значение маркера. Так конфликт обнаруживается: если строку изменил кто-то другой, `WHERE` не находит её.
- `(True, )`: второй автор менял только `Note`, а не `Balance`, но конфликт всё равно возник, и заметка не сохранена (пустая). Маркер входит в `WHERE` **любого** `UPDATE` и `DELETE` этой строки, а не только тех, что меняют сам маркер.

Когда в базе нет подходящего автоматического счётчика версий, маркером можно сделать любое свойство. В SQL Server для этого обычно заводят столбец `rowversion` (`[Timestamp]`), который сервер сам увеличивает при каждой записи; в SQLite такого столбца нет, поэтому в `Bank.cs` сущность `Ticket` хранит собственный счётчик `Version`, который приложение увеличивает вручную (см. [продвинутую теорию](advanced.ru.md)).

## Что делать с исключением

Исключение — не сбой, а штатная ситуация: «данные изменились, пока вы их редактировали». Нужно решить, чьи данные побеждают. Три базовые стратегии (подробности — в [продвинутой теории](advanced.ru.md)):

| Стратегия | Что происходит | Когда |
|---|---|---|
| Победа базы | выбросить свои правки, перечитать строку (`Reload`) | пользователь просто должен увидеть свежие данные и повторить |
| Победа клиента | принять значения базы как исходные и записать свои поверх | последнее слово за пользователем, чужие правки не важны |
| Слияние | применить свою дельту к текущему значению базы | баланс, счётчики: важны обе правки |

Самая простая стратегия, победа базы, из `Ex03_Resolution.cs`:

```csharp
// Simulates a competitor that changes the balance between our read and our write.
static void Competitor(BankDatabase db, decimal delta)
{
    using BankContext other = db.CreateContext();
    other.Accounts.Single(a => a.Owner == "Ada").Balance += delta;
    other.SaveChanges();
}

// Database wins: drop our change and take the current row.
public static decimal DatabaseWins(BankDatabase db)
{
    using BankContext context = db.CreateContext();
    Account ada = context.Accounts.Single(a => a.Owner == "Ada");
    ada.Balance += 20;
    Competitor(db, 10);
    try
    {
        context.SaveChanges();
    }
    catch (DbUpdateConcurrencyException e)
    {
        e.Entries.Single().Reload();
    }

    return ada.Balance;
}
```

```csharp
using (var db = Fresh()) Console.WriteLine(Resolution.DatabaseWins(db));
```

```text
110.0
```

Пока `context` держал счёт со `100` и добавил `20`, конкурент записал `110`. `SaveChanges` бросил исключение, `e.Entries` содержит запись, из-за которой оно возникло, а `Reload` (из [модуля 08](../08-change-tracking/basics.ru.md#перечитать-объект-reload)) заменил значения данными из базы: `110`, наша `+20` отброшена. В реальном приложении после этого показывают пользователю сообщение «данные изменились, повторите».

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Пользователи редактируют одни и те же строки (профиль, документ, заказ) | оптимистичная конкурентность с маркером |
| Баланс, остаток, счётчик: нужна сумма всех изменений | атомарное обновление в SQL (`ExecuteUpdate`) или слияние при повторе |
| Конфликтов почти не бывает | оптимистичная: не блокирует, не тормозит |
| Конфликты постоянны, цена повтора высока | пессимистичные блокировки (`SELECT ... FOR UPDATE`) через [сырой SQL](../12-raw-sql/basics.ru.md) |
| Строка нигде не редактируется конкурентно (справочник) | маркер не нужен |

| Критерий | Оптимистичная (маркер) | Пессимистичная (блокировка) | Атомарный `UPDATE` |
|---|---|---|---|
| Блокирует других | нет | да, на время работы | на время одной команды |
| Обнаруживает конфликт | да, исключением | не возникает, но другие ждут | не возникает |
| Подходит для долгих операций (форма в браузере) | да | нет | нет |
| Нужна обработка | исключение и стратегия | таймауты, взаимные блокировки | не нужна |
| Поддержка в EF Core | встроена | через сырой SQL | `ExecuteUpdate` |

Общий вопрос изоляции транзакций и блокировок — в [модуле 10](../10-transactions/basics.ru.md) и в треке [SQL](../../../sql/overview.ru.md); та же идея «проверить версию при записи» есть в HTTP как заголовки `ETag` и `If-Match`.

## Попробуйте сами

<details>
<summary>1. Что произойдёт, если убрать <code>IsConcurrencyToken()</code> у <code>Balance</code> и повторить <code>SecondWriterFails</code>?</summary>

Исключения не будет: `UPDATE` содержит только `WHERE "Id" = @p1`, затрагивает одну строку, и второй автор молча запишет `120`. Исходный баланс будет затёрт: это и есть потерянное обновление.

</details>

<details>
<summary>2. Первый контекст меняет <code>Note</code>, второй — <code>Balance</code>. Будет ли конфликт?</summary>

Нет. Первый `UPDATE ... SET Note ... WHERE Balance = 100` проходит и не меняет `Balance`, поэтому второй `UPDATE ... SET Balance ... WHERE Balance = 100` тоже находит строку (результат запуска: баланс `105`, конфликта нет). Конфликт возник бы, только если кто-то успел изменить `Balance` до записи второго.

</details>

<details>
<summary>3. Что вернёт <code>Reload</code> в стратегии «победа базы», если строку конкурент удалил?</summary>

Перечитать строку нельзя, её нет: `GetDatabaseValues()` вернёт `null`, а `Reload` для удалённой строки переведёт объект в `Detached`. Поэтому код разбора конфликта должен учитывать «строка удалена» отдельно ([продвинутая теория](advanced.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Не задать маркер и получить потерянные обновления → ✅ добавьте его на изменяемые данные (баланс, версия, строка версии).
- ❌ Ловить исключение и повторять запись «как есть» → ✅ решите, чьи данные побеждают, или перечитайте и применяйте изменение заново.
- ❌ Считать, что маркер защищает только свой столбец → ✅ он проверяется при любом `UPDATE`/`DELETE` строки.
- ❌ Показывать пользователю «ошибка 500» при конфликте → ✅ сообщить, что данные изменились, и предложить повторить.
- ❌ Использовать маркер для счётчиков с высокой нагрузкой → ✅ атомарный `UPDATE` с вычислением в SQL.

## Итоги

- Потерянное обновление — молчаливая потеря чужой правки при одновременном изменении строки.
- Оптимистичная конкурентность не блокирует, а проверяет при записи, что строка не менялась.
- Маркер конкурентности (`IsConcurrencyToken`, `[ConcurrencyCheck]`, `rowversion`) попадает в `WHERE` каждого `UPDATE` и `DELETE` строки.
- Конфликт — `DbUpdateConcurrencyException`: 0 затронутых строк; в базе остаётся результат победившего автора.
- Разрешение — осознанный выбор: победа базы, клиента или слияние.

**Дальше:** сохранение нескольких изменений за раз EF Core уже выполняет в одной транзакции. Как управлять ею самому, объединять несколько `SaveChanges` и выбирать уровень изоляции — в [транзакциях](../10-transactions/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — стратегии разрешения, `rowversion`, повтор
- До этого: [08 · Отслеживание изменений](../08-change-tracking/basics.ru.md)
- Следующий модуль: [10 · Транзакции](../10-transactions/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [C# · Параллелизм (потоки и синхронизация)](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
