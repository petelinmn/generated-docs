---
title: "Распределённые транзакции: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, saga, outbox, inbox, idempotency]
versions: ".NET 11, C# 15; Microsoft.Data.Sqlite 11.0.0 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Распределённые транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Сообщения и события](../08-messaging-and-events/basics.ru.md), [09 · Паттерны надёжности](../09-reliability-patterns/basics.ru.md), транзакции · **Время:** ~2 ч

## О чём этот модуль

Сервис заказов записал заказ в свою базу и должен сообщить об этом сервису оплаты. Между этими двумя действиями может случиться что угодно: упасть процесс, оборваться сеть. Результат — заказ без оплаты или оплата без заказа. Внутри одной базы эту проблему решает транзакция ([модуль 07](../07-consistency-and-cap/basics.ru.md)): всё или ничего. Но когда данные лежат в разных сервисах и в брокере, общей транзакции нет.

Модуль отвечает на вопросы:

1. **Почему «сначала в базу, потом в брокер» ломается** (проблема двойной записи).
2. **Как работает двухфазная фиксация** и почему её избегают.
3. **Как довести операцию до конца или отменить её** без общей транзакции: saga, outbox и inbox.

После модуля можно описать, что именно потеряется при сбое в нужной точке, собрать цепочку шагов с компенсациями и гарантировать, что событие опубликуется вместе с изменением данных. Следующий шаг — [архитектурные стили](../11-architecture-styles/basics.ru.md): как разрезать систему на сервисы так, чтобы таких задач было меньше.

## Проблема двойной записи

Аналогия: нотариус и банк. Если клиент сначала оформил договор у нотариуса, а потом пошёл в банк за деньгами и по пути потерялся, договор есть, а денег нет. Два учреждения не делят общую «транзакцию», и между шагами может случиться что угодно.

**Двойная запись** (dual write) — запись одного факта в два места (база и брокер) двумя независимыми операциями. Если сбой между ними, одно место обновлено, а другое нет: при порядке «база, потом брокер» теряется событие, при обратном — публикуется событие о том, чего не произошло.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект с пакетом SQLite — встроенной базой с настоящими транзакциями:

```bash
dotnet new console -o transactions
cd transactions
dotnet add package Microsoft.Data.Sqlite
```

Файлы `Ex01_TwoPhaseCommit.cs`, `Ex02_Saga.cs` и `Ex03_Outbox.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Сбои в примерах задаются явными параметрами (`crashAfterPrepare`, `failBeforeCommit`), чтобы вывод повторялся при каждом запуске.

Начало `Program.cs` — наивная двойная запись:

```csharp
using Transactions.Examples;

// 1. Dual write: the order is saved, the process dies before the event is published.
var orders = new List<int>();
var published = new List<string>();
void PlaceNaively(int id, bool crashBetween)
{
    orders.Add(id);                                  // step 1: the database
    if (crashBetween) return;                        // the process dies here
    published.Add($"OrderPlaced:{id}");              // step 2: the broker
}
PlaceNaively(1, crashBetween: true);
Console.WriteLine($"dual write after a crash: orders = {orders.Count}, events = {published.Count}");
```

```text
dual write after a crash: orders = 1, events = 0
```

Заказ записан, а событие не опубликовано: остальные сервисы о заказе никогда не узнают. Публикация перед записью дала бы обратное: событие есть, заказа нет.

## Двухфазная фиксация

**Двухфазная фиксация** (two-phase commit, 2PC) — классический способ получить общую транзакцию над несколькими участниками. Координатор ведёт две фазы:

1. **Prepare.** Координатор спрашивает всех участников: «Можете зафиксировать?» Каждый проверяет и записывает, что готов, и отвечает «да» или «нет».
2. **Commit или abort.** Если все ответили «да», координатор приказывает фиксировать; если хотя бы один «нет», все откатываются.

Файл `Ex01_TwoPhaseCommit.cs`:

```csharp
// Example: two-phase commit and its blocking window.
// Module: system-design/10-distributed-transactions (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~TwoPhase"
namespace Transactions.Examples;

public enum State { Active, Prepared, Committed, Aborted }

public sealed class Participant(bool canCommit = true)
{
    public State State { get; private set; } = State.Active;

    // Voting yes is a promise: from now on the participant may not decide alone.
    public bool Prepare()
    {
        State = canCommit ? State.Prepared : State.Aborted;
        return canCommit;
    }

    public void Commit() => State = State.Committed;
    public void Abort() => State = State.Aborted;
}

public static class TwoPhaseCommit
{
    // crashAfterPrepare models a coordinator that dies before announcing the decision.
    public static void Run(IReadOnlyList<Participant> participants, bool crashAfterPrepare = false)
    {
        bool all = true;
        foreach (Participant p in participants) all &= p.Prepare();
        if (crashAfterPrepare) return;

        foreach (Participant p in participants)
            if (all) p.Commit();
            else p.Abort();
    }
}
```

Продолжение `Program.cs`:

```csharp
// 2. Two-phase commit.
Participant[] all = [new(), new(), new()];
TwoPhaseCommit.Run(all);
Console.WriteLine("all vote yes:         " + string.Join(", ", all.Select(p => p.State)));
Participant[] oneNo = [new(), new(canCommit: false), new()];
TwoPhaseCommit.Run(oneNo);
Console.WriteLine("one votes no:         " + string.Join(", ", oneNo.Select(p => p.State)));
Participant[] stuck = [new(), new()];
TwoPhaseCommit.Run(stuck, crashAfterPrepare: true);
Console.WriteLine("coordinator crashed:  " + string.Join(", ", stuck.Select(p => p.State)));
```

```text
all vote yes:         Committed, Committed, Committed
one votes no:         Aborted, Aborted, Aborted
coordinator crashed:  Prepared, Prepared
```

Разбор:

- Единогласное «да»: все зафиксировали.
- Один участник сказал «нет»: откатились **все**, включая тех, кто был готов.
- Если координатор упал после фазы prepare, участники остались в состоянии `Prepared`: ответив «да», участник дал обещание и **не вправе решать сам**. Он держит блокировки и ждёт приказа, которого может не быть долго. Это и есть главная слабость 2PC — **блокировка**: сбой одного координатора останавливает работу всех участников.

Поэтому между микросервисами 2PC почти не применяют: он снижает доступность и требует, чтобы все участники его поддерживали (СУБД поддерживают, например [PREPARE TRANSACTION в PostgreSQL](https://www.postgresql.org/docs/current/sql-prepare-transaction.html), а брокеры и внешние API обычно нет). Это модель без журнала и восстановления; рабочие реализации ведут журнал решений на диске.

## Saga

**Saga** заменяет одну большую транзакцию цепочкой **локальных** транзакций, каждая в своём сервисе. Если очередной шаг не удался, уже выполненные шаги отменяются **компенсирующими действиями** в обратном порядке: «отменить резерв товара», «вернуть деньги». Компенсация — не откат, а новое действие, которое видят все; поэтому между шагом и его компенсацией данные успевают увидеть другие.

Файл `Ex02_Saga.cs` — оркестратор: он знает шаги и сам вызывает компенсации. Шаг, у которого нет компенсации, называется **pivot** (точка невозврата, например отправка посылки): после него отменять нельзя, остаётся только довести до конца.

```csharp
// Example: an orchestrated saga with compensations and a pivot step.
// Module: system-design/10-distributed-transactions (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Saga"
namespace Transactions.Examples;

// A step without a compensation is the pivot or comes after it.
public sealed record SagaStep(string Name, Func<Task> Execute, Func<Task>? Compensate = null);

public enum SagaOutcome { Completed, Compensated, NeedsAttention }

// In memory only. A real orchestrator persists its state after every step.
public static class Saga
{
    public static async Task<SagaOutcome> RunAsync(IReadOnlyList<SagaStep> steps, List<string> journal)
    {
        var done = new Stack<SagaStep>();
        bool pastPivot = false;

        foreach (SagaStep step in steps)
        {
            try
            {
                await step.Execute();
                journal.Add(step.Name);
                done.Push(step);
                pastPivot |= step.Compensate is null;
            }
            catch (Exception)
            {
                // After the pivot there is no way back: someone has to finish forward.
                if (pastPivot) return SagaOutcome.NeedsAttention;

                while (done.TryPop(out SagaStep? previous))
                {
                    await previous.Compensate!(); // reverse order
                    journal.Add($"undo {previous.Name}");
                }
                return SagaOutcome.Compensated;
            }
        }
        return SagaOutcome.Completed;
    }
}
```

Продолжение `Program.cs`:

```csharp
// 3. Saga: compensations in reverse order, and a pivot step.
static SagaStep Ok(string name, bool compensable = true) =>
    new(name, () => Task.CompletedTask, compensable ? () => Task.CompletedTask : null);
static SagaStep Fails(string name) =>
    new(name, () => Task.FromException(new InvalidOperationException()), () => Task.CompletedTask);

var journal = new List<string>();
var outcome = await Saga.RunAsync([Ok("order"), Ok("stock"), Fails("payment")], journal);
Console.WriteLine($"saga: {outcome}: {string.Join(" > ", journal)}");

journal = [];
outcome = await Saga.RunAsync([Ok("stock"), Ok("charge", compensable: false), Fails("ship")], journal);
Console.WriteLine($"saga with a pivot: {outcome}: {string.Join(" > ", journal)}");
```

```text
saga: Compensated: order > stock > undo stock > undo order
saga with a pivot: NeedsAttention: stock > charge
```

Разбор:

- Первая сага: заказ создан, товар зарезервирован, оплата не прошла. Оркестратор отменил резерв, затем заказ — в обратном порядке (`undo stock`, `undo order`). Итог — `Compensated`.
- Вторая сага: шаг `charge` (списание денег) без компенсации — pivot. Когда упала отправка (`ship`), откатывать уже нечем, и результат — `NeedsAttention`: нужно повторять шаг до успеха или звать человека.
- Если упадёт сама компенсация, оркестратор остановится: компенсации тоже нужно делать повторяемыми (с повтором и идемпотентностью) — [продвинутая теория](advanced.ru.md#виды-шагов).

В реальной системе оркестратор хранит своё состояние после каждого шага, чтобы пережить перезапуск. Другой вариант — хореография: сервисы реагируют на события друг друга без центра ([продвинутая теория](advanced.ru.md#оркестрация-и-хореография)).

## Outbox и inbox

Saga предполагает, что сообщения о шагах доходят. Как гарантировать, что изменение в базе и событие в брокере произойдут вместе? **Transactional outbox** («исходящие в одной транзакции»): событие записывают в таблицу `outbox` **той же базы, в той же транзакции**, что и изменение данных. Транзакция атомарна, поэтому появляются оба или ни одной записи. Отдельный процесс — **relay** — читает таблицу и публикует события в брокер, помечая их отправленными.

Файл `Ex03_Outbox.cs`:

```csharp
// Example: a transactional outbox on SQLite, a relay and an idempotent inbox.
// Module: system-design/10-distributed-transactions (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Outbox"
using Microsoft.Data.Sqlite;

namespace Transactions.Examples;

public sealed class OrderDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public OrderDatabase()
    {
        _connection.Open();
        Execute("CREATE TABLE orders (id INTEGER PRIMARY KEY)");
        Execute("CREATE TABLE outbox (id INTEGER PRIMARY KEY, payload TEXT NOT NULL, sent INTEGER NOT NULL DEFAULT 0)");
    }

    // The order and its event are committed together or not at all.
    public void PlaceOrder(int orderId, bool failBeforeCommit = false)
    {
        using SqliteTransaction tx = _connection.BeginTransaction();
        Execute("INSERT INTO orders (id) VALUES ($a)", orderId);
        Execute("INSERT INTO outbox (payload) VALUES ($a)", $"OrderPlaced:{orderId}");
        if (failBeforeCommit) throw new InvalidOperationException("Crash"); // dispose rolls back
        tx.Commit();
    }

    // Publish first, mark second: a crash between them causes a duplicate, never a loss.
    public void Relay(Action<long, string> publish, bool crashBeforeMark = false)
    {
        foreach (var (id, payload) in Pending())
        {
            publish(id, payload);
            if (crashBeforeMark) return;
            Execute("UPDATE outbox SET sent = 1 WHERE id = $a", id);
        }
    }

    public long Count(string table)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = $"SELECT count(*) FROM {table}"; // table names are constants of this example
        return (long)command.ExecuteScalar()!;
    }

    private List<(long, string)> Pending()
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = "SELECT id, payload FROM outbox WHERE sent = 0 ORDER BY id";
        using SqliteDataReader reader = command.ExecuteReader();
        var rows = new List<(long, string)>();
        while (reader.Read()) rows.Add((reader.GetInt64(0), reader.GetString(1)));
        return rows;
    }

    private void Execute(string sql, object? a = null)
    {
        using SqliteCommand command = _connection.CreateCommand(); // joins the active transaction
        command.CommandText = sql;
        if (a is not null) command.Parameters.AddWithValue("$a", a);
        command.ExecuteNonQuery();
    }

    public void Dispose() => _connection.Dispose();
}

public sealed class Inbox
{
    private readonly HashSet<long> _seen = [];

    public List<string> Handled { get; } = [];

    // In production the id is stored in the same transaction as the effect.
    public void Receive(long messageId, string payload)
    {
        if (_seen.Add(messageId)) Handled.Add(payload);
    }
}
```

`Relay` сначала публикует, потом помечает: сбой между этими шагами приводит к **дублю**, но не к потере. Получатель защищается **inbox** — таблицей уже обработанных идентификаторов (идемпотентный потребитель из [модуля 08](../08-messaging-and-events/basics.ru.md)). Конец `Program.cs`:

```csharp
// 4. Transactional outbox: the order and its event are atomic; a relay crash causes a duplicate.
using var db = new OrderDatabase();
try { db.PlaceOrder(1, failBeforeCommit: true); } catch (InvalidOperationException) { }
Console.WriteLine($"after a failed commit: orders = {db.Count("orders")}, outbox = {db.Count("outbox")}");

var inbox = new Inbox();
int deliveries = 0;
void Publish(long id, string payload) { deliveries++; inbox.Receive(id, payload); }
db.PlaceOrder(7);
Console.WriteLine($"after a commit:        orders = {db.Count("orders")}, outbox = {db.Count("outbox")}");
db.Relay(Publish, crashBeforeMark: true);
db.Relay(Publish);
db.Relay(Publish);
Console.WriteLine($"deliveries = {deliveries}, handled by the inbox = {inbox.Handled.Count}");
```

```text
after a failed commit: orders = 0, outbox = 0
after a commit:        orders = 1, outbox = 1
deliveries = 2, handled by the inbox = 1
```

Разбор:

- Сбой до фиксации откатил обе записи: нет ни заказа, ни события (`0, 0`).
- Успешная фиксация записала заказ и событие вместе (`1, 1`).
- Relay упал после публикации, не успев пометить событие. Следующий запуск опубликовал его ещё раз (`deliveries = 2`), а третий нашёл пометку и ничего не сделал. Inbox узнал повтор по идентификатору, и событие обработано **один раз** (`handled = 1`).

Схема даёт доставку «не менее одного раза» плюс идемпотентную обработку, то есть ровно один эффект: тот же вывод, что в модуле 08.

## Когда использовать

| Ситуация | Что применить |
|---|---|
| Все данные в одной базе | обычная транзакция |
| Несколько СУБД с поддержкой 2PC, редкая операция, жёсткие требования к атомарности | 2PC, с учётом блокировок |
| Операция через несколько сервисов, допустима промежуточная видимость | saga с компенсациями |
| Нужно опубликовать событие вместе с изменением данных | transactional outbox |
| Получатель может увидеть сообщение дважды | inbox или идемпотентная обработка |
| Нельзя отменить шаг (отправка, платёж у внешнего провайдера) | поставить его последним (pivot), компенсируемые — до него |

| Критерий | 2PC | Saga | Outbox |
|---|---|---|---|
| Изоляция между шагами | да, под блокировками | нет, промежуточные состояния видны | — |
| Доступность | снижается (блокировки) | высокая | высокая |
| Сложность | в протоколе и инфраструктуре | в компенсациях | умеренная |
| Что обеспечивает | атомарность | согласованность в конечном счёте | не терять и не публиковать лишнего |

Готовые реализации саг и outbox есть в библиотеках: [MassTransit](../../../csharp/libraries/masstransit/overview.ru.md). Лучший способ уменьшить число распределённых транзакций — не создавать их: границы сервисов проводят так, чтобы операция целиком жила в одной базе ([модуль 11](../11-architecture-styles/basics.ru.md)).

## Попробуйте сами

<details>
<summary>1. В саге поменяйте местами шаги так, чтобы <code>Fails("payment")</code> стал первым. Что запишет журнал?</summary>

Пустой журнал и итог `Compensated`: до сбоя ни один шаг не выполнен, компенсировать нечего. Поэтому шаги, которые чаще всего отказывают, ставят раньше; компенсируемые и дорогие — позже.

</details>

<details>
<summary>2. Что произойдёт, если в <code>Relay</code> сначала пометить событие, а потом опубликовать?</summary>

Сбой между этими шагами потеряет событие: оно помечено отправленным, но не опубликовано, и никто его не повторит. Порядок «опубликовать, затем пометить» даёт дубль, который inbox поглощает: дубль безопаснее потери.

</details>

<details>
<summary>3. Почему при сбое координатора 2PC участники не могут сами откатиться?</summary>

Ответив «да» в фазе prepare, участник обещал, что зафиксирует по приказу. Координатор мог уже решить «commit» и сообщить части других участников: самовольный откат нарушил бы атомарность. Поэтому участник ждёт решения, удерживая блокировки.

</details>

## Типичные ошибки новичков

- ❌ Вызывать другой сервис внутри открытой транзакции базы → ✅ транзакции короткие и локальные.
- ❌ Считать компенсацию откатом → ✅ это новое действие, видимое всем; продумать промежуточные состояния.
- ❌ Публиковать событие после `Commit` без outbox → ✅ сбой между ними теряет событие.
- ❌ Не продумывать отказ самой компенсации → ✅ повторы, идемпотентность и эскалация к человеку.
- ❌ Ставить некомпенсируемый шаг в начало саги → ✅ pivot как можно позже.
- ❌ Выбирать 2PC между микросервисами «для надёжности» → ✅ он блокирует и снижает доступность.

## Итоги

- Двойная запись в базу и брокер сбоит: между шагами теряется событие или публикуется лишнее.
- 2PC даёт атомарность над несколькими участниками, но блокирует их при отказе координатора и редко применим между сервисами.
- Saga — цепочка локальных транзакций с компенсациями в обратном порядке; шаг без компенсации — pivot, после него идёт только вперёд.
- Transactional outbox пишет событие в ту же транзакцию, что и данные; relay публикует с дублями, inbox делает обработку идемпотентной.
- Меньше распределённых транзакций — меньше проблем: границы сервисов проводят по данным, которые меняются вместе.

**Дальше:** все эти приёмы нужны из-за границ между сервисами. Где такие границы проводить и когда лучше обойтись без них — в [модуле 11 · Архитектурные стили](../11-architecture-styles/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — оркестрация и хореография, виды шагов, аномалии, relay и inbox
- До этого: [09 · Паттерны надёжности](../09-reliability-patterns/basics.ru.md)
- Следующий модуль: [11 · Архитектурные стили](../11-architecture-styles/basics.ru.md)
- Аналог: [MassTransit](../../../csharp/libraries/masstransit/overview.ru.md)

## Источники

- [Паттерн Saga](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [PostgreSQL: PREPARE TRANSACTION](https://www.postgresql.org/docs/current/sql-prepare-transaction.html)
