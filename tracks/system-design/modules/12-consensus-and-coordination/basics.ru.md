---
title: "Консенсус и координация: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 12-consensus-and-coordination
part: 3
tags: [system-design, consensus, raft, leader-election, distributed-lock, fencing-token, logical-clocks]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK), Microsoft.Extensions.TimeProvider.Testing 11.0.1"
status: draft
updated: 2026-12-23
---

# Консенсус и координация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md), [07 · Согласованность и CAP](../07-consistency-and-cap/basics.ru.md), [11 · Архитектурные стили](../11-architecture-styles/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 06](../06-replication-and-partitioning/basics.ru.md) у реплицируемых данных появился лидер: один узел принимает записи, остальные копируют. В [модуле 07](../07-consistency-and-cap/basics.ru.md) выяснилось, что при разделении сети узлы не могут одновременно оставаться доступными и согласованными. Остался вопрос: кто решает, какой узел лидер, и как не допустить двух лидеров сразу? Если два узла считают себя лидерами, данные расходятся; если задачу по расписанию выполняют все экземпляры сервиса, клиент получает три одинаковых письма.

**Консенсус** — это способ, которым группа узлов договаривается об одном значении (например, «лидер — узел 3»), даже если часть узлов или сети отказала. Модуль отвечает на вопросы:

1. **Почему решение принимает большинство** и сколько узлов нужно кластеру.
2. **Как узлы выбирают лидера** в алгоритме Raft.
3. **Почему блокировка с ограниченным сроком (lease) небезопасна** без номера выдачи и как его проверять (fencing token).
4. **Как упорядочивать события без общих часов** (часы Ламport).

После модуля можно выбрать размер кластера, объяснить, почему «лидер по таймеру» без проверки на стороне ресурса опасен, и решить, нужна ли вообще своя координация. Следующий шаг — [event sourcing и CQRS](../13-event-sourcing-and-cqrs/basics.ru.md): как строить модель данных на журнале событий.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект и добавьте пакет с управляемыми часами `FakeTimeProvider`:

```bash
dotnet new console -o consensus
cd consensus
dotnet add package Microsoft.Extensions.TimeProvider.Testing
```

Файлы `Ex01_Election.cs`, `Ex02_Fencing.cs` и `Ex03_LamportClock.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям.

## Большинство

Аналогия: собрание жильцов, где решение принимается, если за него проголосовало больше половины **всех** жильцов, а не только пришедших. Два разных решения не могут набрать больше половины одновременно: любые два «больших» набора людей пересекаются хотя бы в одном человеке, а он голосует один раз.

Это и есть **кворум** — минимальная группа узлов, достаточная для решения. Для кластера из `N` узлов кворум равен `N / 2 + 1` (целочисленное деление). Если кластер разделился сетью на две части, решение сможет принять только та, где есть большинство; в другой части лидера не выберут. Так два лидера в одном терме (периоде выборов) невозможны.

| Узлов | Большинство | Переживает отказов |
|---|---|---|
| 1 | 1 | 0 |
| 3 | 2 | 1 |
| 4 | 3 | 1 |
| 5 | 3 | 2 |
| 7 | 4 | 3 |

Из таблицы следует два вывода. Кластеру нужно **нечётное** число узлов: четвёртый узел увеличивает кворум с двух до трёх, но не добавляет устойчивости к отказам (по-прежнему переживается один). И чем больше узлов, тем дороже каждое решение: нужно дождаться ответа большего числа участников. Поэтому кластеры консенсуса обычно содержат 3, 5 или 7 узлов, а не десятки. Подробнее о кворумах чтения и записи — в [продвинутой теории](advanced.ru.md#термы).

## Выбор лидера в Raft

**Raft** — алгоритм консенсуса, спроектированный так, чтобы его можно было понять. Он используется в etcd (на нём стоит [Kubernetes](../../../kubernetes/modules/02-architecture/overview.ru.md)), Consul и многих других системах. В Raft узел находится в одной из трёх ролей:

- **follower** — ведомый, принимает указания лидера;
- **candidate** — кандидат, просит голоса, чтобы стать лидером;
- **leader** — лидер, принимает записи и посылает ведомым периодические сообщения (heartbeat), что он жив.

```mermaid
stateDiagram-v2
    [*] --> Follower
    Follower --> Candidate: нет heartbeat дольше таймаута
    Candidate --> Leader: получено большинство голосов
    Candidate --> Follower: найден лидер с большим термом
    Candidate --> Candidate: голоса разделились, новая попытка
    Leader --> Follower: увидел больший терм
```

Время делится на **термы** — пронумерованные периоды, в каждом из которых не больше одного лидера. Если ведомый долго не получает heartbeat, он увеличивает терм на единицу, голосует за себя и просит голоса у остальных. Каждый узел голосует в терме не больше одного раза и отдаёт голос только тому кандидату, чей журнал не отстаёт от его собственного (иначе новый лидер мог бы потерять уже зафиксированные записи).

Файл `Ex01_Election.cs` реализует только правило голосования; сети, таймеров и репликации журнала в нём нет, так что это не полный Raft:

```csharp
// Example: the voting rule of Raft leader election (not a full Raft).
// Module: system-design/12-consensus-and-coordination (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Election"
namespace Consensus.Examples;

public sealed class Node(int id, long lastLogTerm = 0, long lastLogIndex = 0)
{
    private int? _votedFor;

    public int Id { get; } = id;
    public long Term { get; private set; }
    public long LastLogTerm { get; } = lastLogTerm;
    public long LastLogIndex { get; } = lastLogIndex;

    public bool RequestVote(long term, int candidate, long candidateLogTerm, long candidateLogIndex)
    {
        if (term < Term) return false;
        if (term > Term) (Term, _votedFor) = (term, null);

        // The log with the later last term wins; with equal terms the longer one.
        bool upToDate = candidateLogTerm > LastLogTerm
            || (candidateLogTerm == LastLogTerm && candidateLogIndex >= LastLogIndex);
        if (!upToDate || (_votedFor is not null && _votedFor != candidate)) return false;

        _votedFor = candidate; // one vote per term
        return true;
    }

    // reachable includes the other nodes only; a majority is counted over the whole cluster.
    public bool StartElection(IEnumerable<Node> reachable, int clusterSize)
    {
        (Term, _votedFor) = (Term + 1, Id);
        int votes = 1 + reachable.Count(n => n.RequestVote(Term, Id, LastLogTerm, LastLogIndex));
        return votes > clusterSize / 2;
    }
}
```

Метод `RequestVote` — ответ узла на просьбу о голосе. Он отказывает кандидату с меньшим термом, а в новом терме сбрасывает свой прежний голос. Метод `StartElection` — действия кандидата: увеличить терм, проголосовать за себя и посчитать голоса. Параметр `reachable` — это узлы, до которых удалось достучаться; большинство считается от размера **всего** кластера, а не от числа доступных. Начало `Program.cs`:

```csharp
using Consensus.Examples;
using Microsoft.Extensions.Time.Testing;

// 1. Leader election in a cluster of five: a majority is three votes.
var minority = Enumerable.Range(0, 5).Select(i => new Node(i)).ToArray();
Console.WriteLine($"candidate with 1 reachable peer (2 of 5 votes): {minority[0].StartElection([minority[1]], 5)}");
var majority = Enumerable.Range(0, 5).Select(i => new Node(i)).ToArray();
Console.WriteLine($"candidate with 2 reachable peers (3 of 5 votes): {majority[2].StartElection([majority[3], majority[4]], 5)}");
Console.WriteLine($"term of the winner: {majority[2].Term}");

// one vote per term: a second candidate in the same term gets nothing from a node that already voted
var trio = Enumerable.Range(0, 3).Select(i => new Node(i)).ToArray();
bool first = trio[2].RequestVote(1, 0, 0, 0);
bool second = trio[2].RequestVote(1, 1, 0, 0);
Console.WriteLine($"node 2 votes for 0: {first}, then for 1 in the same term: {second}");
```

```text
candidate with 1 reachable peer (2 of 5 votes): False
candidate with 2 reachable peers (3 of 5 votes): True
term of the winner: 1
node 2 votes for 0: True, then for 1 in the same term: False
```

Разбор. Кандидату с одним доступным соседом нужно три голоса из пяти, а есть два (свой и соседа), поэтому выборы проиграны (`False`). С двумя соседями голосов три, большинство достигнуто, а терм победителя равен 1: узел увеличил его с нулевого. Последняя пара строк показывает правило «один голос за терм»: узел 2 отдал голос кандидату 0, а второму кандидату в том же терме отказал. Благодаря этому два кандидата не могут одновременно набрать большинство. В настоящем Raft у каждого ведомого случайный таймаут ожидания, чтобы кандидаты редко появлялись одновременно ([продвинутая теория](advanced.ru.md#случайный-таймаут)).

## Блокировка с ограниченным сроком (lease)

Бывает нужно, чтобы работу выполнял только один экземпляр: например, рассылал напоминания. Обычный `lock` в C# действует только в одном процессе, на другом сервере он бесполезен. Распределённая блокировка выдаётся службой координации (etcd, ZooKeeper, Redis, база данных). Чтобы упавший владелец не держал блокировку вечно, ей задают срок — это **lease** («аренда»): по истечении срока блокировку может получить другой клиент.

Здесь есть ловушка. Клиент A получил lease на 10 секунд, затем «уснул» на 11: пауза сборщика мусора, перегруженный сервер, задержка сети. Срок истёк, lease получил клиент B и записал данные. Клиент A просыпается, уверенный, что блокировка ещё его, и записывает свои, устаревшие, данные поверх. Проверка срока перед записью не помогает: пауза может случиться уже после проверки.

```mermaid
sequenceDiagram
    participant A as Клиент A
    participant B as Клиент B
    participant L as Служба lease
    participant S as Хранилище
    A->>L: получить lease
    L-->>A: токен 1
    Note over A: пауза (GC, сеть)
    L-->>L: срок lease истёк
    B->>L: получить lease
    L-->>B: токен 2
    B->>S: запись, токен 2
    S-->>B: принято
    A->>S: запись, токен 1
    S-->>A: отказ: токен меньше
```

Решение — **fencing token** («токен-ограждение»). Служба lease выдаёт с каждой блокировкой номер, который растёт с каждой выдачей. Клиент прикладывает номер к каждой записи, а защищаемое **хранилище** запоминает наибольший виденный номер и отвергает записи с меньшим. Проверка делается на стороне ресурса, потому что только он видит все записи и не зависит от того, знает ли клиент о потерянной блокировке. Файл `Ex02_Fencing.cs`:

```csharp
// Example: a lease alone is not enough; the storage must check fencing tokens.
// Module: system-design/12-consensus-and-coordination (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Fencing"
namespace Consensus.Examples;

// Single process, not thread-safe: it shows the protocol, not a lock service.
public sealed class LeaseService(TimeProvider clock)
{
    private DateTimeOffset _expiresAt;
    private long _token;

    // Returns a token that grows with every successful acquisition, or null if the lease is held.
    public long? TryAcquire(TimeSpan duration)
    {
        DateTimeOffset now = clock.GetUtcNow();
        if (now < _expiresAt) return null;

        _expiresAt = now + duration;
        return ++_token;
    }
}

public sealed class FencedStorage
{
    private long _highestToken;

    public string? Value { get; private set; }

    public bool TryWrite(long token, string value)
    {
        if (token < _highestToken) return false; // a holder from the past

        _highestToken = token;
        Value = value;
        return true;
    }
}
```

`LeaseService` принимает `TimeProvider`, поэтому в примере время можно двигать вручную. `TryAcquire` возвращает `null`, пока lease занят, а иначе выдаёт новый, больший токен. `FencedStorage.TryWrite` отвергает токен, меньший виденного. Продолжение `Program.cs`:

```csharp
// 2. A lease with a fencing token: the paused client cannot overwrite newer data.
var clock = new FakeTimeProvider();
var leases = new LeaseService(clock);
var storage = new FencedStorage();
long? a = leases.TryAcquire(TimeSpan.FromSeconds(10));
Console.WriteLine($"A acquires the lease, token {a}");
Console.WriteLine($"B tries while A holds it: {leases.TryAcquire(TimeSpan.FromSeconds(10))?.ToString() ?? "null"}");
clock.Advance(TimeSpan.FromSeconds(11)); // A is paused, the lease expires
long? b = leases.TryAcquire(TimeSpan.FromSeconds(10));
Console.WriteLine($"B acquires after expiry, token {b}");
Console.WriteLine($"B writes: {storage.TryWrite(b!.Value, "from B")}");
Console.WriteLine($"A wakes up and writes with token {a}: {storage.TryWrite(a!.Value, "from A")}");
Console.WriteLine($"stored value: {storage.Value}");
```

```text
A acquires the lease, token 1
B tries while A holds it: null
B acquires after expiry, token 2
B writes: True
A wakes up and writes with token 1: False
stored value: from B
```

Разбор. Пока lease у A, клиент B получает `null`. После «паузы» в 11 секунд срок истёк, и B получает токен 2 и успешно пишет. Когда A «просыпается» и пытается записать с токеном 1, хранилище, уже видевшее токен 2, отвечает отказом (`False`), и значение остаётся «from B». Без проверки токена запись A затёрла бы данные B. Распределённая блокировка из одного lease без fencing годится лишь для работы, которая безопасна при повторе ([модуль 05](../05-api-design/basics.ru.md), идемпотентность), а для защиты данных нужен токен.

## Логические часы

Часы на разных серверах расходятся, поэтому по временным меткам нельзя надёжно сказать, какое событие случилось раньше. Ответ на этот вопрос обычно не нужен в полном виде: достаточно, чтобы **причина** была раньше **следствия**. Это обеспечивают **часы Ламport** (Lamport clock) — обычный счётчик в каждом узле:

- локальное событие или отправка сообщения увеличивают счётчик на 1;
- при получении сообщения узел ставит счётчик в `max(свой, полученный) + 1`.

Файл `Ex03_LamportClock.cs`:

```csharp
// Example: Lamport clocks order cause before effect without synchronized time.
// Module: system-design/12-consensus-and-coordination (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Lamport"
namespace Consensus.Examples;

public sealed class LamportClock
{
    public long Time { get; private set; }

    public long Tick() => ++Time; // a local event or a send

    public long Receive(long remote) => Time = Math.Max(Time, remote) + 1;
}
```

Конец `Program.cs`:

```csharp
// 3. Lamport clocks: a received message is always later than its send.
var alice = new LamportClock();
var bob = new LamportClock();
for (int i = 0; i < 5; i++) bob.Tick();
long sent = alice.Tick();
long received = bob.Receive(sent);
Console.WriteLine($"alice sends at {sent}, bob (was at 5) receives at {received}");
long reply = bob.Tick();
long back = alice.Receive(reply);
Console.WriteLine($"bob replies at {reply}, alice receives at {back}");
```

```text
alice sends at 1, bob (was at 5) receives at 6
bob replies at 7, alice receives at 8
```

Разбор. Алиса отправила сообщение в момент 1. Счётчик Боба уже равен 5, поэтому получение даёт `max(5, 1) + 1 = 6`: получение позже отправки, хотя «общих часов» нет. Ответ Боба получает метку 7, а Алиса, чей счётчик был 1, при получении переходит на 8. Если событие A привело к событию B, у B метка больше. Обратное неверно: большая метка ещё не означает причинной связи, различать параллельные события умеют векторные часы. Подробнее о времени и порядке — в [треке «Распределённые системы»](../../../distributed-systems/modules/02-time-and-ordering/overview.ru.md).

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| Нужен единственный лидер для группы экземпляров | готовая служба (etcd, ZooKeeper, Consul) или лидерство через [Kubernetes](../../../kubernetes/modules/02-architecture/overview.ru.md) |
| Хранить небольшую критичную конфигурацию с сильной согласованностью | etcd, ZooKeeper (кластер Raft/ZAB) |
| Не допустить двойной обработки одной задачи | идемпотентная обработка ([модуль 05](../05-api-design/basics.ru.md)), а lease — как оптимизация |
| Защитить общий ресурс от «спящего» владельца | lease + fencing token на стороне ресурса |
| Нужна своя реализация консенсуса | почти никогда: использовать готовую библиотеку или систему |
| Данные допускают расхождение и последующее слияние | не консенсус, а репликация без лидера или CRDT ([модуль 07](../07-consistency-and-cap/basics.ru.md)) |

| Подход | Сильные стороны | Слабые стороны |
|---|---|---|
| Кластер консенсуса (Raft, ZAB) | одно решение для всех, переживает отказ меньшинства | недоступен без большинства, задержка на раунд голосования |
| Блокировка в базе данных (`SELECT ... FOR UPDATE`, advisory lock) | уже есть, просто | база становится точкой координации |
| Блокировка в Redis | быстро | при отказе и смене лидера гарантии слабее; [Redis](../../../redis/overview.ru.md) |
| Лидер по таймеру без проверки | не нужна служба | два лидера при паузах и расхождении часов |
| Идемпотентность вместо блокировки | не нужна координация | требует повторяемой операции |

Для сообщений и кластеров брокеров: [Kafka](../../../kafka/modules/13-internals/overview.ru.md) выбирает контроллер и лидеров разделов с помощью Raft (KRaft).

## Попробуйте сами

<details>
<summary>1. Кластер из 6 узлов разделился на группы 3 и 3. Сможет ли какая-нибудь из них выбрать лидера?</summary>

Нет. Большинство из шести — четыре, а в каждой части по три узла. Поэтому шестой узел не добавляет устойчивости по сравнению с пятью: кластер из пяти узлов при разделении 3 + 2 сохранит лидера в большей части.

</details>

<details>
<summary>2. Что произойдёт, если в <code>FencedStorage.TryWrite</code> заменить условие <code>token &lt; _highestToken</code> на <code>token &lt;= _highestToken</code>?</summary>

Повторная запись с тем же токеном перестанет приниматься: даже действующий владелец не сможет записать второй раз под одним lease. Токен получает один владелец, и он должен иметь возможность писать много раз, поэтому условие «меньше» верное, а «меньше или равно» — нет.

</details>

<details>
<summary>3. В какую метку перейдут часы Боба, если у него 10, а сообщение пришло с меткой 3?</summary>

В `max(10, 3) + 1 = 11`. Полученная метка меньше, но счётчик всё равно увеличивается: получение — отдельное событие, и оно должно быть позже всех предыдущих событий Боба.

</details>

## Типичные ошибки новичков

- ❌ `lock` для защиты между серверами → ✅ он действует в одном процессе; нужна служба координации.
- ❌ Чётное число узлов ради надёжности → ✅ нечётное: чётный узел не добавляет устойчивости.
- ❌ Lease без fencing → ✅ токен выдаётся с lease, а проверка — на стороне ресурса.
- ❌ Проверка срока lease непосредственно перед записью → ✅ пауза возможна и после проверки; защищает токен.
- ❌ Свой протокол выбора лидера → ✅ готовая система на проверенном алгоритме.
- ❌ Сравнение временных меток разных серверов для порядка событий → ✅ логические часы или единый источник порядка.

## Итоги

- Консенсус позволяет группе узлов договориться об одном значении, пока доступно большинство.
- Решение принимает большинство `N / 2 + 1` всех узлов: два большинства пересекаются, поэтому два лидера в одном терме невозможны; нечётное число узлов экономнее чётного.
- В Raft лидер выбирается голосованием: кандидат увеличивает терм, просит голоса, каждый узел голосует за терм один раз и только за кандидата с актуальным журналом.
- Lease с ограниченным сроком без fencing token небезопасен: «уснувший» владелец может записать поверх нового; токен проверяет само хранилище.
- Логические часы Ламport упорядочивают причину и следствие без синхронизации времени.
- Собственный консенсус почти никогда не нужен: используйте etcd, ZooKeeper, Consul или возможности платформы.

**Дальше:** лидер определён, но данные можно хранить не только как последнее состояние, а как журнал событий. [Event sourcing и CQRS](../13-event-sourcing-and-cqrs/basics.ru.md) строят модель данных на этой идее.

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — кворумы, случайный таймаут, фиксация записей
- До этого: [11 · Архитектурные стили](../11-architecture-styles/basics.ru.md)
- Следующий модуль: [13 · Event sourcing и CQRS](../13-event-sourcing-and-cqrs/basics.ru.md)
- Аналог: [Распределённые системы · Консенсус и Raft](../../../distributed-systems/modules/08-consensus-and-raft/overview.ru.md)
- Аналог: [Kubernetes · Архитектура](../../../kubernetes/modules/02-architecture/overview.ru.md) (etcd)

## Источники

- [Raft: In Search of an Understandable Consensus Algorithm](https://raft.github.io/raft.pdf)
- [Kleppmann: How to do distributed locking](https://martin.kleppmann.com/2016/02/08/how-to-do-distributed-locking.html)
- [Lamport: Time, Clocks, and the Ordering of Events in a Distributed System](https://lamport.azurewebsites.net/pubs/time-clocks.pdf)
