---
title: "Event sourcing и CQRS: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 13-event-sourcing-and-cqrs
part: 3
tags: [system-design, event-sourcing, cqrs, event-store, projection, aggregate, optimistic-concurrency]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Event sourcing и CQRS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Сообщения и события](../08-messaging-and-events/basics.ru.md), [10 · Распределённые транзакции](../10-distributed-transactions/basics.ru.md), `record` в C# · **Время:** ~2 ч

## О чём этот модуль

До сих пор данные хранились как **текущее состояние**: строка в таблице с балансом 70. Любое обновление затирает прошлое, и ответить на вопросы «как получилось 70?», «каким баланс был вчера?», «кто и когда это изменил?» можно, только если об этом заранее позаботились отдельным журналом аудита. В [модуле 08](../08-messaging-and-events/basics.ru.md) уже появился журнал событий как способ передачи данных между сервисами, а [модуль 10](../10-distributed-transactions/basics.ru.md) показал, как событие записывают вместе с изменением состояния. **Event sourcing** идёт дальше: события становятся единственным источником истины, а состояние из них вычисляется. **CQRS** (Command Query Responsibility Segregation) разделяет запись и чтение на две модели.

Модуль отвечает на вопросы:

1. **Как хранить события и получать из них состояние** (агрегат, `Apply`, `Replay`).
2. **Как защитить поток от конфликтующих записей** (версия потока и оптимистичная конкурентность).
3. **Как построить удобную для запросов модель чтения** (проекция, контрольная точка) и что такое eventual consistency между сторонами.
4. **Когда это нужно, а когда — лишняя сложность.**

После модуля можно описать счёт как поток событий, проверить правила при команде, обработать конфликт версий и построить проекцию. Следующий шаг — [наблюдаемость и SLO](../14-observability-and-slo/basics.ru.md): как узнать, что система работает.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o eventsourcing
cd eventsourcing
```

Файлы `Ex01_EventStore.cs` и `Ex02_Projection.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Сквозной пример модуля — банковский счёт: два вида событий, `Deposited` (внесли) и `Withdrawn` (сняли).

## Состояние как свёртка событий

Аналогия: банковская выписка. Баланс на карточке — результат всех операций, а выписка хранит сами операции и никогда не стирает их; ошибочное списание исправляют новой записью-возвратом, а не ластиком. **Event sourcing** делает так же: вместо «баланс = 70» хранится «внесли 100», «сняли 30». Текущее состояние получают, применяя события по порядку от пустого состояния, — операцию **свёртки** (fold, aggregate в LINQ). Из тех же событий можно получить состояние на любой момент прошлого, просто остановившись раньше.

```mermaid
flowchart LR
    C[Команда: снять 25] --> A[Агрегат: проверка правил]
    A -->|решение| E[Событие Withdrawn 25]
    E --> S[(Event store)]
    S -->|события потока| R[Replay: свёртка]
    R --> A
    S -->|все события| P[Проекция]
    P --> Q[(Модель чтения)]
    U[Запрос: баланс] --> Q
```

Важные термины:

- **Событие** — неизменяемый факт, который уже произошёл, имя в прошедшем времени: `Deposited`, а не `Deposit`. Событие нельзя отклонить или исправить: его можно только компенсировать новым.
- **Поток (stream)** — упорядоченная последовательность событий одного объекта, например счёта `acc-1`.
- **Агрегат** — объект, внутри которого соблюдаются правила (инварианты): «нельзя снять больше, чем на счёте». В примере это record `Account`, его состояние — баланс и версия.
- **Команда** — просьба что-то сделать, которая может быть отклонена. Результат принятой команды — событие.

Файл `Ex01_EventStore.cs` содержит события, хранилище и агрегат целиком:

```csharp
// Example: an append-only event store with optimistic concurrency and an aggregate.
// Module: system-design/13-event-sourcing-and-cqrs (basics)
// Tests: dotnet test --filter "FullyQualifiedName~EventStore"
namespace EventSourcing.Examples;

public abstract record AccountEvent;
public sealed record Deposited(decimal Amount) : AccountEvent;
public sealed record Withdrawn(decimal Amount) : AccountEvent;

public sealed record Stored(long Position, string Stream, AccountEvent Event);

// Not thread-safe: a real store makes the version check and the append one atomic operation.
public sealed class EventStore
{
    private readonly List<Stored> _log = [];

    public IReadOnlyList<Stored> Log => _log;

    public IReadOnlyList<AccountEvent> Read(string stream) =>
        [.. _log.Where(s => s.Stream == stream).Select(s => s.Event)];

    public bool TryAppend(string stream, int expectedVersion, params AccountEvent[] events)
    {
        if (Read(stream).Count != expectedVersion) return false; // someone else wrote first

        foreach (AccountEvent e in events) _log.Add(new Stored(_log.Count + 1, stream, e));
        return true;
    }
}

public sealed record Account(decimal Balance, int Version)
{
    public static readonly Account Empty = new(0, 0);

    // Apply states facts: it never rejects an event that already happened.
    public Account Apply(AccountEvent e) => e switch
    {
        Deposited d => new(Balance + d.Amount, Version + 1),
        Withdrawn w => new(Balance - w.Amount, Version + 1),
        _ => throw new InvalidOperationException($"Unknown event {e.GetType().Name}"),
    };

    public static Account Replay(IEnumerable<AccountEvent> events, Account? from = null) =>
        events.Aggregate(from ?? Empty, (state, e) => state.Apply(e));

    // Decide checks the rules and produces a new event.
    public AccountEvent Withdraw(decimal amount) =>
        amount <= Balance ? new Withdrawn(amount) : throw new InvalidOperationException("Insufficient funds.");
}
```

Важное разделение: метод `Withdraw` **решает** (проверяет правило и создаёт событие, а при нехватке средств выбрасывает исключение), а метод `Apply` лишь **применяет** факт и никогда его не отклоняет. Если проверять правила в `Apply`, то при пересборке состояния из старых событий агрегат начнёт отвергать то, что реально произошло. Начало `Program.cs`:

```csharp
using EventSourcing.Examples;

// 1. The aggregate's state is a fold over its events.
var store = new EventStore();
store.TryAppend("acc-1", 0, new Deposited(100), new Withdrawn(30), new Deposited(5));
var events = store.Read("acc-1");
Account now = Account.Replay(events);
Console.WriteLine($"current: balance {now.Balance}, version {now.Version}");
Account past = Account.Replay(events.Take(2));
Console.WriteLine($"after two events: balance {past.Balance}, version {past.Version}");

// 2. A command checks the rules and produces an event; Apply never rejects it.
try { now.Withdraw(500); }
catch (InvalidOperationException ex) { Console.WriteLine($"rejected command: {ex.Message}"); }
AccountEvent decided = now.Withdraw(25);
Console.WriteLine($"decided: {decided}");
```

```text
current: balance 75, version 3
after two events: balance 70, version 2
rejected command: Insufficient funds.
decided: Withdrawn { Amount = 25 }
```

Разбор. Три события дают баланс 100 − 30 + 5 = 75 и версию 3 (версия равна числу применённых событий). Если взять только первые два, получится прошлое состояние: 70 и версия 2, и это «путешествие во времени» без отдельного хранилища истории. Команда снять 500 отклонена на стадии решения, в журнал ничего не попало. Команда снять 25 приняла форму события `Withdrawn { Amount = 25 }`, пока ещё не записанного.

## Версия потока и конфликты записи

Два обработчика одновременно прочитали счёт (версия 3) и оба решили снять деньги. Если записать оба решения, правило могло быть нарушено: каждое проверяло баланс, не зная о другом. Защита — **оптимистичная конкурентность**: при записи клиент сообщает, какую версию потока он видел (`expectedVersion`), а хранилище добавляет события, только если версия не изменилась. Проигравший получает отказ, перечитывает поток и повторяет решение на свежем состоянии. Слово «оптимистичная» значит, что блокировок нет: конфликт обнаруживается при записи.

Метод `TryAppend` в `Ex01_EventStore.cs` сверяет число событий потока с ожидаемой версией. В примере хранилище находится в памяти и не потокобезопасно; настоящее хранилище делает проверку и добавление одной атомарной операцией. Продолжение `Program.cs`:

```csharp
// 3. Optimistic concurrency: two writers read version 3, the second one loses.
Console.WriteLine($"first writer appends at version {now.Version}: {store.TryAppend("acc-1", now.Version, decided)}");
Console.WriteLine($"second writer, same version: {store.TryAppend("acc-1", now.Version, new Withdrawn(80))}");
Console.WriteLine($"balance after reread: {Account.Replay(store.Read("acc-1")).Balance}");
```

```text
first writer appends at version 3: True
second writer, same version: False
balance after reread: 50
```

Разбор. Первый писатель добавил событие на версии 3 (`True`). Второй пришёл с той же версией 3, но поток уже вырос до 4 событий, поэтому получил `False`. Баланс после перечитывания равен 75 − 25 = 50, снятие на 80 не попало в журнал. Теперь второй писатель обязан заново принять решение: на балансе 50 снять 80 уже нельзя. Это аналог условного обновления `If-Match` из [модуля 05](../05-api-design/basics.ru.md).

## CQRS и модель чтения

Журнал событий удобен для записи и восстановления одного агрегата, но неудобен для запросов вроде «покажи балансы всех счетов». **CQRS** разделяет два пути: команды изменяют состояние через агрегат, а запросы читают отдельную **модель чтения**, форма которой подобрана под экран или отчёт. Её строит **проекция**: обработчик, который читает события по порядку и обновляет, например, таблицу балансов. Моделей чтения может быть несколько, под разные запросы, и любую можно полностью пересобрать из журнала.

Проекция запоминает **контрольную точку** (checkpoint) — позицию последнего обработанного события. Брокеры доставляют сообщения как минимум один раз ([модуль 08](../08-messaging-and-events/basics.ru.md)), поэтому событие может прийти повторно; проекция по позиции отличает повтор и пропускает его. Файл `Ex02_Projection.cs`:

```csharp
// Example: a read model built from events, with a checkpoint.
// Module: system-design/13-event-sourcing-and-cqrs (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Projection"
namespace EventSourcing.Examples;

public sealed class BalanceProjection
{
    private readonly Dictionary<string, decimal> _balances = [];

    public long Checkpoint { get; private set; }

    public decimal BalanceOf(string account) => _balances.GetValueOrDefault(account);

    // In a database the checkpoint and the read model are updated in one transaction.
    public void Handle(Stored stored)
    {
        if (stored.Position <= Checkpoint) return; // redelivery

        decimal delta = stored.Event switch
        {
            Deposited d => d.Amount,
            Withdrawn w => -w.Amount,
            _ => 0, // a projection may ignore events it does not need
        };
        _balances[stored.Stream] = BalanceOf(stored.Stream) + delta;
        Checkpoint = stored.Position;
    }

    public void CatchUp(IReadOnlyList<Stored> log)
    {
        foreach (Stored stored in log) Handle(stored);
    }
}
```

В примере проекция строит баланс по каждому потоку. Событие `Stored` хранит позицию в общем журнале; при обработке проекция пропускает всё, что не новее контрольной точки, а неизвестные ей события игнорирует. В базе данных контрольную точку и модель чтения обновляют в одной транзакции, иначе после сбоя они разойдутся. Конец `Program.cs`:

```csharp
// 4. A read model fed from the global log; a redelivery is ignored.
store.TryAppend("acc-2", 0, new Deposited(40));
var projection = new BalanceProjection();
projection.CatchUp(store.Log);
Console.WriteLine($"projection: acc-1={projection.BalanceOf("acc-1")}, acc-2={projection.BalanceOf("acc-2")}, checkpoint {projection.Checkpoint}");
projection.Handle(store.Log[0]);
Console.WriteLine($"after redelivery of position 1: acc-1={projection.BalanceOf("acc-1")}");

// 5. The read side lags until it catches up.
store.TryAppend("acc-2", 1, new Deposited(10));
Console.WriteLine($"write done, read model still says acc-2={projection.BalanceOf("acc-2")}");
projection.CatchUp(store.Log);
Console.WriteLine($"after catch-up acc-2={projection.BalanceOf("acc-2")}, checkpoint {projection.Checkpoint}");
```

```text
projection: acc-1=50, acc-2=40, checkpoint 5
after redelivery of position 1: acc-1=50
write done, read model still says acc-2=40
after catch-up acc-2=50, checkpoint 6
```

Разбор. В общем журнале пять событий (четыре на `acc-1` и одно на `acc-2`), контрольная точка проекции равна 5, баланс `acc-1` равен 50. Повторная доставка события 1 ничего не меняет: его позиция не больше контрольной точки. Следующие две строки показывают главную цену CQRS: запись в журнал уже выполнена, но модель чтения ещё показывает 40, пока проекция не догонит журнал (`CatchUp`), после чего 50 и контрольная точка 6. Это **согласованность в конечном счёте** ([модуль 07](../07-consistency-and-cap/basics.ru.md)): читатель сразу после записи может увидеть старое. Интерфейс должен это учитывать: например, показывать результат команды из ответа на неё, а не ждать обновления списка.

CQRS можно применять и без event sourcing: например, команды пишут в обычные таблицы, а запросы читают из денормализованных представлений. Event sourcing без CQRS почти не встречается, потому что журнал неудобно читать для запросов. Снимки состояния, версионирование событий и удаление персональных данных разобраны в [продвинутой теории](advanced.ru.md#снимки).

## Когда использовать

| Ситуация | Подходит ли |
|---|---|
| Нужны полная история и аудит («кто и что менял») | подходит: журнал и есть история |
| Предметная область описывается событиями: счета, заказы, логистика | подходит |
| Нужно строить несколько разных моделей чтения из одних данных | подходит |
| Нужно восстановить состояние на момент в прошлом или повторить расчёт | подходит |
| Простой CRUD без сложных правил | не подходит, лучше таблица со строкой состояния |
| Требуется мгновенная согласованность чтения после записи везде | не подходит: проекции отстают |
| Команда не знакома с подходом, сроки жёсткие | не подходит: высокая цена обучения |
| Нужно удалять данные по закону (GDPR) без сложностей | осторожно: журнал неизменяем ([продвинутая теория](advanced.ru.md#персональные-данные)) |

| Критерий | Состояние в таблице | Таблица + журнал аудита | Event sourcing |
|---|---|---|---|
| Простота | высокая | средняя | низкая |
| История изменений | нет | отдельно, может разойтись с данными | неотъемлемая |
| Состояние в прошлом | нет | трудно | свёртка до нужного события |
| Чтение | прямое | прямое | через проекции, с задержкой |
| Исправление ошибок | перезапись | перезапись | компенсирующее событие |
| Миграции схемы | `ALTER TABLE` | `ALTER TABLE` | версии событий |

Аналоги: журнал в [Kafka](../../../kafka/overview.ru.md) может служить хранилищем событий, но не даёт проверки версии потока из коробки; о CQRS внутри одного приложения — [Архитектура приложений на C#](../../../csharp/modules/21-architecture/overview.ru.md). Про общую идею журнала — [Распределённые системы](../../../distributed-systems/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что изменится в выводе, если в первой записи убрать событие <code>Deposited(5)</code>?</summary>

Версия станет 2, баланс 70. Команда `Withdraw(25)` отработает так же, а первый писатель должен сообщать версию 2, а не 3: ожидаемая версия всегда равна числу событий потока, которое писатель видел.

</details>

<details>
<summary>2. Что произойдёт, если перенести проверку <code>amount &lt;= Balance</code> из <code>Withdraw</code> в <code>Apply</code>?</summary>

При пересборке состояния агрегат начнёт выбрасывать исключение на событиях, которые уже случились (например, если правило позже изменилось). Состояние не удастся восстановить из журнала вообще. Поэтому правила проверяются при принятии решения, а `Apply` только констатирует факт.

</details>

<details>
<summary>3. Что случится, если проекция обработает событие и упадёт до сохранения контрольной точки?</summary>

После перезапуска она прочитает старую контрольную точку и получит событие повторно, применив его второй раз: баланс удвоит изменение. Поэтому в базе данных контрольную точку и модель чтения обновляют в одной транзакции (или операция должна быть идемпотентной, [модуль 05](../05-api-design/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Событие `AccountUpdated` со всем состоянием → ✅ событие с намерением и смыслом: `Deposited`, `Withdrawn`.
- ❌ Проверка правил в `Apply` → ✅ правила проверяются при принятии решения, `Apply` лишь констатирует факт.
- ❌ Исправлять или удалять старые события → ✅ добавить компенсирующее событие.
- ❌ Ждать, что модель чтения обновится мгновенно → ✅ учитывать задержку в интерфейсе и в тестах.
- ❌ Запись без проверки версии потока → ✅ оптимистичная конкурентность при каждой записи.
- ❌ Event sourcing для простого CRUD → ✅ применять там, где история и события — часть предметной области.

## Итоги

- Event sourcing хранит неизменяемые события, а состояние вычисляет как свёртку; из тех же событий можно получить состояние в прошлом.
- Команда проверяет правила и порождает событие; `Apply` только применяет факт и никогда его не отклоняет.
- Версия потока при записи даёт оптимистичную конкурентность: проигравший перечитывает поток и решает заново.
- CQRS разделяет запись и чтение; модель чтения строит проекция с контрольной точкой, поэтому она отстаёт от записи (согласованность в конечном счёте).
- Событие может прийти повторно, проекция пропускает его по позиции.
- Подход оправдан там, где важны история и несколько моделей чтения, и избыточен для простого CRUD.

**Дальше:** событийная система состоит из многих частей, и о её здоровье нужно узнавать по данным, а не по догадкам. [Наблюдаемость и SLO](../14-observability-and-slo/basics.ru.md) показывают, как измерять надёжность.

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — проекции, снимки, версии событий, персональные данные
- До этого: [12 · Консенсус и координация](../12-consensus-and-coordination/basics.ru.md)
- Следующий модуль: [14 · Наблюдаемость и SLO](../14-observability-and-slo/basics.ru.md)
- Аналог: [Архитектура приложений на C#](../../../csharp/modules/21-architecture/overview.ru.md)
- Аналог: [Kafka](../../../kafka/overview.ru.md) как журнал событий

## Источники

- [Паттерн Event Sourcing](https://learn.microsoft.com/azure/architecture/patterns/event-sourcing)
- [Паттерн CQRS](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
