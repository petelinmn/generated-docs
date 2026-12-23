---
title: "Транзакции: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 10-transactions
part: 2
tags: [ef-core, transactions, begintransaction, commit, rollback, savepoint, unit-of-work]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Сохранение данных](../04-saving-data/basics.ru.md), [09 · Конкурентность](../09-concurrency/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-saving-data/basics.ru.md) каждый `SaveChanges()` выполнялся в одной транзакции, и это обеспечивало «всё или ничего» для одного сохранения. Но реальная операция часто состоит из нескольких шагов: списать товар со склада, создать заказ, обновить баланс. Если эти шаги идут отдельными вызовами, то сбой посередине оставляет данные наполовину изменёнными. Этот модуль показывает, как объединить несколько шагов в одну транзакцию.

Модуль отвечает на вопросы:

1. **Что такое транзакция** и какие гарантии она даёт.
2. **Когда достаточно встроенной** транзакции `SaveChanges`.
3. **Как открыть явную транзакцию** и завершить её (`Commit`, `Rollback`).
4. **Как откатить только часть** (точки сохранения) и как разделить транзакцию между контекстами.

После модуля можно оформить многошаговую операцию так, чтобы она выполнялась целиком или не оставляла следов. Следующий шаг — [продвинутое моделирование](../11-advanced-modeling/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) и модель магазина: [code/Examples/Shop.cs](code/Examples/Shop.cs) (полностью показана в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка); здесь в `ShopDatabase` добавлено лишь свойство `Connection`, нужное продвинутому уровню). Положите `Shop.cs` и `Ex02_Explicit.cs` рядом с `Program.cs`; тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). В тестовых данных 6 товаров; `Robot` стоит `25`, у `Chess` остаток `5`. Каждый пример получает свежую базу.

## Транзакция: всё или ничего

Аналогия: перевод денег между счетами. Списание с одного счёта и зачисление на другой — две операции, но смысл имеют только вместе: если после списания случился сбой, деньги пропадут. **Транзакция** (transaction) объединяет операции так, чтобы они применялись целиком (`Commit`, фиксация) или не применялись вовсе (`Rollback`, откат). Базы данных обещают для транзакций четыре свойства, **ACID**: атомарность (всё или ничего), согласованность (ограничения не нарушены), изолированность (параллельные транзакции не видят чужих промежуточных состояний) и долговечность (после фиксации данные не пропадут).

```mermaid
flowchart LR
    B["BeginTransaction"] --> S1["шаг 1:<br/>SaveChanges"] --> S2["шаг 2:<br/>SaveChanges"] --> C{"успех?"}
    C -- да --> OK["Commit:<br/>изменения видны всем"]
    C -- ошибка --> RB["Rollback:<br/>как будто ничего не было"]
```

## Неявная транзакция

Один вызов `SaveChanges()` уже выполняет все свои команды в одной транзакции: либо все, либо ни одной. Это видно на примере с ошибкой в середине (файл `Ex03_Behavior.cs` из [продвинутой теории](advanced.ru.md)): сохраняются товар `Good` и товар `Bad` с несуществующей категорией. База отвергает второй, и откатывается первый тоже:

```text
(DbUpdateException, 0)
```

Исключение `DbUpdateException`, ни одного добавленного товара. Для одной операции сохранения этого достаточно, явная транзакция не нужна.

## Явная транзакция

Она нужна, когда атомарными должны быть несколько шагов: несколько вызовов `SaveChanges`, массовые команды (`ExecuteUpdate`, `ExecuteDelete`) и сырой SQL. Файл `Ex02_Explicit.cs`:

```csharp
// Example: explicit transactions, savepoints and sharing a transaction.
// Module: entity-framework-core/10-transactions (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Examples;

public static class Explicit
{
    static int ProductCount(ShopDatabase db)
    {
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Count();
    }

    // Two SaveChanges calls in one transaction: Rollback undoes both.
    public static (int duringTransaction, int afterRollback) RollbackUndoesBoth(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "A", CategoryId = 1 });
        context.SaveChanges();
        context.Products.Add(new Product { Name = "B", CategoryId = 1 });
        context.SaveChanges();
        int during = context.Products.Count();
        transaction.Rollback();
        return (during, ProductCount(db));
    }

    public static int CommitKeepsBoth(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "A", CategoryId = 1 });
        context.SaveChanges();
        context.Products.Add(new Product { Name = "B", CategoryId = 1 });
        context.SaveChanges();
        transaction.Commit();
        return ProductCount(db);
    }

    // Disposing without Commit rolls back.
    public static int DisposeWithoutCommit(ShopDatabase db)
    {
        using (ShopContext context = db.CreateContext())
        {
            using var transaction = context.Database.BeginTransaction();
            context.Products.Add(new Product { Name = "A", CategoryId = 1 });
            context.SaveChanges();
        }

        return ProductCount(db);
    }

    // A savepoint undoes only the part after it.
    public static string[] Savepoint(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "Keep", CategoryId = 1 });
        context.SaveChanges();
        transaction.CreateSavepoint("after-keep");
        context.Products.Add(new Product { Name = "Drop", CategoryId = 1 });
        context.SaveChanges();
        transaction.RollbackToSavepoint("after-keep");
        transaction.Commit();
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Where(p => p.Name == "Keep" || p.Name == "Drop").Select(p => p.Name).ToArray();
    }

    // ExecuteUpdate and SaveChanges can share one atomic unit.
    public static (decimal price, int stock) BulkAndTrackedTogether(ShopDatabase db, bool commit)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Where(p => p.Name == "Robot").ExecuteUpdate(s => s.SetProperty(p => p.Price, 1m));
        Product chess = context.Products.Single(p => p.Name == "Chess");
        chess.Stock = 0;
        context.SaveChanges();
        if (commit)
        {
            transaction.Commit();
        }
        else
        {
            transaction.Rollback();
        }

        using ShopContext fresh = db.CreateContext();
        return (fresh.Products.Single(p => p.Name == "Robot").Price, fresh.Products.Single(p => p.Name == "Chess").Stock);
    }

    // Two contexts on one connection take part in the same transaction through UseTransaction.
    public static (int seenByOther, int afterRollback) SharedTransaction(ShopDatabase db)
    {
        using ShopContext first = db.CreateContext();
        using var transaction = first.Database.BeginTransaction();
        first.Products.Add(new Product { Name = "Shared", CategoryId = 1 });
        first.SaveChanges();

        using ShopContext second = db.CreateContext();
        second.Database.UseTransaction(transaction.GetDbTransaction());
        int seen = second.Products.Count(p => p.Name == "Shared");
        transaction.Rollback();
        return (seen, ProductCount(db) - 6);
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh()) Console.WriteLine(Explicit.RollbackUndoesBoth(db));
using (var db = Fresh()) Console.WriteLine(Explicit.CommitKeepsBoth(db));
using (var db = Fresh()) Console.WriteLine(Explicit.DisposeWithoutCommit(db));
```

```text
(8, 6)
8
6
```

Разбор:

- `(8, 6)`: внутри транзакции, после двух `SaveChanges`, запрос внутри неё видит 8 товаров (6 исходных и 2 новых). После `Rollback` новый контекст видит снова 6: откатились **оба** сохранения, хотя каждое по отдельности уже выполнилось.
- `8`: после `Commit` изменения зафиксированы.
- `6`: выход из блока без `Commit` откатывает транзакцию: `Dispose` у неё считает незавершённую транзакцию отменённой. Поэтому в коде `using var transaction` ставят сразу, а `Commit()` вызывают в самом конце успешного пути. Если между ними выброшено исключение, откат произойдёт сам.

Шаблон для кода с обработкой ошибок:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

using var db = new ShopDatabase();
using (var context = db.CreateContext())
{
    using var tx = context.Database.BeginTransaction();
    try
    {
        context.Products.ExecuteUpdate(s => s.SetProperty(p => p.Stock, 0));
        context.Products.Add(new Product { Name = "Bad", CategoryId = 999 });   // no such category
        context.SaveChanges();
        tx.Commit();
    }
    catch (DbUpdateException e)
    {
        Console.WriteLine("failed: " + e.InnerException!.Message);
    }
}

using var check = db.CreateContext();
Console.WriteLine($"stock sum {check.Products.Sum(p => p.Stock)}");
```

```text
failed: SQLite Error 19: 'FOREIGN KEY constraint failed'.
stock sum 152
```

Массовая команда `ExecuteUpdate` обнулила остатки, потом `SaveChanges` упал на внешнем ключе, `Commit` не вызвался, и при выходе из блока транзакция откатилась. Сумма остатков `152` равна исходной (10 + 0 + 7 + 30 + 5 + 100): обнуление отменено. Без явной транзакции `ExecuteUpdate` выполняется сразу и откату вместе с `SaveChanges` не подлежит.

## Массовые команды и SaveChanges вместе

Именно в этом и ценность явной транзакции: `ExecuteUpdate` и изменение отслеживаемой сущности становятся одной атомарной операцией. `BulkAndTrackedTogether` меняет цену `Robot` массовой командой, обнуляет остаток `Chess` через трекер и в конце фиксирует или откатывает:

```csharp
Console.WriteLine(Explicit.BulkAndTrackedTogether(db, commit: true));
Console.WriteLine(Explicit.BulkAndTrackedTogether(db, commit: false));
```

```text
(1.0, 0)
(25.0, 5)
```

С `Commit` цена `1`, остаток `0`; с `Rollback` — прежние `25` и `5`: отмена коснулась и массовой команды, и сохранения сущностей.

## Точки сохранения

**Точка сохранения** (savepoint) — метка внутри транзакции, к которой можно вернуться, не отменяя всю транзакцию. Метод `Savepoint` создаёт точку после товара `Keep`, добавляет `Drop`, откатывается к точке и фиксирует остальное:

```text
Keep
```

Остался только `Keep`: всё, что было после точки, отменено, всё, что до неё, зафиксировано. Точки сохранения нужны для необязательных шагов, чью неудачу можно пережить. Метод `SharedTransaction` показывает другое: два контекста на одном соединении участвуют в одной транзакции через `UseTransaction`, и второй контекст видит данные первого (`(1, 0)`: одна строка видна внутри, и после `Rollback` её нет). Подробнее — в [продвинутой теории](advanced.ru.md).

## Где проводить границы транзакции

Транзакция должна охватывать ровно ту бизнес-операцию, которая обязана быть атомарной, и ничего лишнего. Хорошая граница — один сценарий использования: «оформить заказ» (проверить остаток, уменьшить его, создать заказ). Плохая граница — весь HTTP-запрос или весь рабочий день пользователя: пока транзакция открыта, база удерживает блокировки на изменённых строках, и другие операции ждут. Внутри транзакции не стоит вызывать внешние сервисы, отправлять письма и ждать ввода: их нельзя откатить вместе с базой, а время ожидания растянет блокировки. Сначала готовят данные и вызывают внешние системы, затем быстро открывают транзакцию, выполняют шаги и фиксируют её. Для долгих процессов (форма, которую заполняют минуты) вместо долгой транзакции используют оптимистичную конкурентность из [модуля 09](../09-concurrency/basics.ru.md).

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Одно сохранение (добавить заказ с позициями) | неявная транзакция `SaveChanges`: ничего писать не нужно |
| Несколько `SaveChanges` как одна операция | `BeginTransaction` + `Commit` |
| Массовая команда и изменение сущностей вместе | явная транзакция |
| Часть шагов можно пропустить при ошибке | точки сохранения |
| Два контекста должны работать атомарно | `UseTransaction` на общем соединении |
| Операция охватывает несколько баз или сервисов | не транзакция БД: распределённые схемы (outbox, saga) |

| Критерий | Неявная (`SaveChanges`) | Явная (`BeginTransaction`) | `TransactionScope` |
|---|---|---|---|
| Что покрывает | одно сохранение | любое число шагов | любое число шагов, в том числе разные соединения |
| Код | нет | `using`, `Commit` | `using`, `Complete()` |
| Стоимость | минимальная | небольшая | выше (может перейти в распределённую) |
| Когда брать | по умолчанию | несколько шагов в одной базе | старый код, несколько ресурсов |

Тонкости уровней изоляции и блокировок — в [продвинутой теории](advanced.ru.md) и в материалах по СУБД: [PostgreSQL](../../../postgresql/overview.ru.md), [Microsoft SQL Server](../../../mssql/overview.ru.md). Атомарность между сервисами — тема [проектирования систем](../../../system-design/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что вернёт <code>Explicit.RollbackUndoesBoth</code>, если заменить <code>transaction.Rollback()</code> на <code>transaction.Commit()</code>?</summary>

`(8, 8)`: фиксация делает оба добавленных товара видимыми для нового контекста.

</details>

<details>
<summary>2. Нужна ли явная транзакция, чтобы добавить заказ вместе с тремя позициями?</summary>

Нет. Граф заказа сохраняется одним `SaveChanges`, а он уже работает в транзакции: либо заказ с позициями, либо ничего.

</details>

<details>
<summary>3. Что останется в базе, если в явной транзакции случится исключение до <code>Commit()</code> и обработчика нет?</summary>

Ничего из этой транзакции: при выходе из `using` она откатится. Контекст при этом остаётся в странном состоянии (в нём ещё лежат несохранённые сущности), поэтому после ошибки обычно создают новый контекст.

</details>

## Типичные ошибки новичков

- ❌ Забыть `Commit` → ✅ без него транзакция откатывается при `Dispose`, изменения не сохранятся.
- ❌ Оборачивать один `SaveChanges` в `BeginTransaction` → ✅ он уже атомарен.
- ❌ Держать транзакцию открытой во время HTTP-вызова или ожидания пользователя → ✅ держите её короткой: она держит блокировки.
- ❌ Вызывать `ExecuteUpdate` вне транзакции и ждать отката вместе с `SaveChanges` → ✅ откройте явную транзакцию.
- ❌ Продолжать использовать контекст после неудачной транзакции → ✅ создайте новый.

## Итоги

- Транзакция выполняет несколько операций как одну: `Commit` фиксирует всё, `Rollback` отменяет всё.
- Один `SaveChanges` уже атомарен; явная транзакция нужна для нескольких шагов, в том числе массовых команд.
- Выход из блока без `Commit` откатывает транзакцию.
- Точка сохранения откатывает часть транзакции; `UseTransaction` делит транзакцию между контекстами.
- Транзакции должны быть короткими: они удерживают блокировки.

**Дальше:** до сих пор модель описывалась свойствами и связями. Как описать составные значения (владеемые типы), преобразовать тип при записи (конвертеры значений) и хранить данные без свойства в классе (теневые свойства) — в [продвинутом моделировании](../11-advanced-modeling/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — точки сохранения, изоляция, стратегии повтора
- До этого: [09 · Конкурентность](../09-concurrency/basics.ru.md)
- Следующий модуль: [11 · Продвинутое моделирование](../11-advanced-modeling/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [PostgreSQL — транзакции и изоляция](../../../postgresql/overview.ru.md)
- [Microsoft SQL Server — транзакции и изоляция](../../../mssql/overview.ru.md)

## Источники

- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Saving Data: Basic](https://learn.microsoft.com/en-us/ef/core/saving/basic)
