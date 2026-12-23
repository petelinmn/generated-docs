---
title: "Согласованность и CAP: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 07-consistency-and-cap
part: 2
tags: [consistency, cap, pacelc, isolation, mvcc, write-skew, eventual-consistency]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Согласованность и CAP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md), транзакции в общих чертах · **Время:** ~2 ч

## О чём этот модуль

В [модуле 06](../06-replication-and-partitioning/basics.ru.md) реплика мессенджера иногда отдавала устаревшее значение. Теперь вопрос шире: двое покупателей одновременно берут последний товар; реплика ещё не знает о покупке; сеть между узлами оборвалась. Что должно произойти в каждом случае? Чтобы это решить и обсудить с коллегами, нужны точные слова для гарантий, которые система даёт читателям и писателям.

Модуль отвечает на вопросы:

1. **Какие бывают модели согласованности** и чем они отличаются: линеаризуемость, причинная, сессионные гарантии, eventual.
2. **Что говорит теорема CAP** и что делает система при разделении сети.
3. **Какие ошибки возможны при параллельных транзакциях** (аномалии) и как их ограничивает уровень изоляции.

После модуля можно назвать гарантии, которые нужны конкретной операции (покупка и лента сообщений требуют разного), объяснить, почему «выбрать два из трёх» в CAP неточно, и показать на примере потерянное обновление и write skew. Следующий шаг — [сообщения и события](../08-messaging-and-events/basics.ru.md): как сервисы обмениваются данными, когда согласованность «сразу» недостижима.

## Две разные «согласованности»

Слово «согласованность» (consistency) означает в этой области разное, и путаница начинается сразу:

| Термин | О чём |
|---|---|
| C в ACID | транзакция переводит базу из одного допустимого состояния в другое: правила данных (ограничения) соблюдены |
| C в CAP | **линеаризуемость**: система ведёт себя так, будто копия одна и операции происходят по очереди |
| Изоляция (I в ACID) | что параллельные транзакции видят друг о друге |

Дальше C — это согласованность в смысле CAP (копии не расходятся); изоляция разбирается отдельно.

## Модели согласованности

Аналогия: табло в аэропорту. Строгая модель — одно табло, которое всегда актуально: когда рейс отменили, все видят это сразу. Слабая — несколько табло, которые обновляются по очереди: на одном рейс ещё «по расписанию», хотя на другом уже «отменён», и через минуту они сойдутся. Табло в зале ожидания может быть чуть позже, а касса обязана видеть точную информацию.

```mermaid
flowchart LR
    L[Линеаризуемость] --> C[Причинная] --> S[Сессионные гарантии] --> E[Eventual]
    L -. строже, дороже, медленнее .-> E
```

| Модель | Обещание |
|---|---|
| Линеаризуемость | после завершения записи все читают новое значение, как будто копия одна |
| Причинная | причинно связанные записи видны в правильном порядке: ответ не появится раньше вопроса |
| Сессионные гарантии | один клиент не видит противоречий: не читает своё старое после нового |
| Eventual (в конечном счёте) | если новых записей нет, копии когда-нибудь сойдутся; срок не обещан |

Чем сильнее модель, тем больше координации между узлами, а значит, больше задержка и меньше доступность при отказах. Поэтому согласованность выбирают **для конкретной операции**: баланс счёта при списании нуждается в строгой, счётчик просмотров — вполне обойдётся eventual.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o consistency
cd consistency
```

Файлы `Ex01_Isolation.cs`, `Ex02_Partition.cs` и `Ex03_Sessions.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты к ним — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Узлы и транзакции в примерах — объекты в одном процессе, чередование шагов задаёт код: так аномалии воспроизводятся при каждом запуске.

## CAP

Теорема CAP говорит об узлах, которые обмениваются данными по сети. Три свойства: **C** (consistency — линеаризуемость), **A** (availability — каждый запрос к живому узлу получает ответ) и **P** (partition tolerance — система продолжает работать при разделении сети на части, которые не видят друг друга). Если сеть разделила узлы, система не может одновременно отвечать на каждый запрос и вести себя как одна копия.

Популярная формулировка «выберите два из трёх» вводит в заблуждение: разделения сети случаются сами, отказаться от P нельзя. На самом деле выбирают поведение **во время** разделения: отказывать части запросов ради согласованности (CP) или отвечать всем, допуская расхождение (AP). Когда сеть цела, можно иметь и согласованность, и доступность; при этом всё равно выбирают между задержкой и согласованностью (это уточняет теорема PACELC, [продвинутая теория](advanced.ru.md#pacelc)).

Файл `Ex02_Partition.cs` моделирует кластер из узлов, часть которых отрезана:

```csharp
// Example: what a cluster does during a network partition: refuse (CP) or diverge (AP).
// Module: system-design/07-consistency-and-cap (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Partition"
namespace Consistency.Examples;

public enum Mode { Cp, Ap }

public sealed class Cluster(int size, Mode mode)
{
    private readonly string?[] _values = new string?[size];
    private int[] _group = new int[size]; // nodes with the same group number can talk

    public void Split(params int[] isolated)
    {
        _group = new int[size];
        foreach (int node in isolated) _group[node] = 1;
    }

    public void Heal() => _group = new int[size];

    private int[] Reachable(int node) => [.. Enumerable.Range(0, size).Where(i => _group[i] == _group[node])];

    private bool HasMajority(int node) => Reachable(node).Length > size / 2;

    public bool TryWrite(int node, string value)
    {
        if (mode == Mode.Cp && !HasMajority(node)) return false;

        foreach (int i in Reachable(node)) _values[i] = value;
        return true;
    }

    // A CP node without a majority cannot know whether its copy is current.
    public bool TryRead(int node, out string? value)
    {
        value = null;
        if (mode == Mode.Cp && !HasMajority(node)) return false;

        value = _values[node];
        return true;
    }
}
```

В режиме CP узел меньшинства (без большинства узлов в своей группе) не принимает и не отдаёт данные, потому что не может быть уверен в своей копии. В режиме AP принимают записи обе стороны. Это упрощённая модель, а не протокол репликации. Запуск кластера показан в `Program.cs` после раздела об изоляции.

## Аномалии параллельных транзакций

**Транзакция** — группа операций, которая выполняется целиком или не выполняется вообще. Когда параллельно идут несколько транзакций, возможны ошибки, которые называют **аномалиями**:

| Аномалия | Что происходит |
|---|---|
| Dirty read | чтение чужих незафиксированных данных |
| Nonrepeatable read | повторное чтение той же строки дало другое значение |
| Phantom read | повторный запрос дал другой набор строк |
| Lost update | одно изменение затёрло другое |
| Write skew | каждая транзакция проверила правило и записала своё, а вместе они его нарушили |

**Уровень изоляции** определяет, какие аномалии допустимы. Многие базы реализуют изоляцию через **MVCC** (multi-version concurrency control): вместо блокировки хранится несколько версий строки, и каждая транзакция читает **снимок** (snapshot) данных на момент своего начала. Файл `Ex01_Isolation.cs` — игрушечное хранилище с версиями; уровни `Snapshot` и `Serializable` различаются тем, что проверяется при фиксации.

```csharp
// Example: a toy multi-version store with snapshot and serializable isolation.
// Module: system-design/07-consistency-and-cap (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Isolation"
namespace Consistency.Examples;

public enum Isolation { Snapshot, Serializable }

// Not thread-safe: transactions are interleaved explicitly by the caller, which keeps anomalies repeatable.
public sealed class MvccStore
{
    private readonly Dictionary<string, List<(long CommittedAt, int Value)>> _versions = [];
    private long _clock;

    public Transaction Begin(Isolation isolation = Isolation.Snapshot) => new(this, _clock, isolation);

    public int Read(string key, long asOf = long.MaxValue) =>
        _versions.TryGetValue(key, out var list) ? list.LastOrDefault(v => v.CommittedAt <= asOf).Value : 0;

    private bool ChangedSince(string key, long snapshot) =>
        _versions.TryGetValue(key, out var list) && list[^1].CommittedAt > snapshot;

    public sealed class Transaction(MvccStore store, long snapshot, Isolation isolation)
    {
        private readonly Dictionary<string, int> _writes = [];
        private readonly HashSet<string> _reads = [];

        public int Read(string key)
        {
            _reads.Add(key);
            return _writes.TryGetValue(key, out int own) ? own : store.Read(key, snapshot);
        }

        public void Write(string key, int value) => _writes[key] = value;

        public bool TryCommit()
        {
            // First committer wins on the same key. Serializable also validates what was read.
            IEnumerable<string> mustBeUnchanged = isolation == Isolation.Serializable
                ? _writes.Keys.Union(_reads)
                : _writes.Keys;
            if (_writes.Count > 0 && mustBeUnchanged.Any(k => store.ChangedSince(k, snapshot))) return false;

            long commit = ++store._clock;
            foreach (var (key, value) in _writes)
            {
                if (!store._versions.TryGetValue(key, out var list)) store._versions[key] = list = [];
                list.Add((commit, value));
            }
            return true;
        }
    }
}
```

Начало `Program.cs`:

```csharp
using Consistency.Examples;

static MvccStore Seeded(params (string Key, int Value)[] rows)
{
    var store = new MvccStore();
    var tx = store.Begin();
    foreach (var (key, value) in rows) tx.Write(key, value);
    tx.TryCommit();
    return store;
}

// 1. A snapshot: a transaction does not see commits made after it started.
var store = Seeded(("stock", 5));
var reader = store.Begin();
var writer = store.Begin();
writer.Write("stock", 4);
writer.TryCommit();
Console.WriteLine($"reader sees {reader.Read("stock")}, the store holds {store.Read("stock")}");

// 2. Lost update: two buyers decrement the same row; the second commit is refused.
store = Seeded(("stock", 10));
var a = store.Begin();
var b = store.Begin();
a.Write("stock", a.Read("stock") - 1);
b.Write("stock", b.Read("stock") - 1);
Console.WriteLine($"first commit: {a.TryCommit()}, second commit: {b.TryCommit()}, stock = {store.Read("stock")}");

// 3. Write skew: rule "at least one operator stays on duty".
static (bool, bool, int) GoOffDuty(Isolation isolation)
{
    var s = Seeded(("anna", 1), ("boris", 1));
    var x = s.Begin(isolation);
    var y = s.Begin(isolation);
    if (x.Read("anna") + x.Read("boris") >= 2) x.Write("anna", 0);
    if (y.Read("anna") + y.Read("boris") >= 2) y.Write("boris", 0);
    return (x.TryCommit(), y.TryCommit(), s.Read("anna") + s.Read("boris"));
}
Console.WriteLine("snapshot:     " + GoOffDuty(Isolation.Snapshot) + " on duty at the end");
Console.WriteLine("serializable: " + GoOffDuty(Isolation.Serializable) + " on duty at the end");
```

```text
reader sees 5, the store holds 4
first commit: True, second commit: False, stock = 9
snapshot:     (True, True, 0) on duty at the end
serializable: (True, False, 1) on duty at the end
```

Разбор:

- Читатель начал транзакцию до записи и продолжает видеть `5`, хотя в хранилище уже `4`: снимок не меняется под ногами (нет nonrepeatable read).
- Два покупателя прочитали остаток `10` и каждый записал `9`. Без защиты второй запись затёрла бы первую, и остаток стал бы `9` вместо `8` (потерянное обновление). Здесь вторая фиксация **отклонена** (`False`): побеждает первый зафиксировавший, второму нужно повторить транзакцию. В результате `stock = 9` — одно списание, второе будет повторено с корректным значением.
- Write skew: правило «на дежурстве остаётся хотя бы один оператор». Каждая транзакция прочитала обе строки, увидела двоих и сняла с дежурства своего: Анна и Борис ушли одновременно, и на дежурстве **ноль** (`snapshot: (True, True, 0)`). Транзакции писали в разные строки, поэтому конфликт записей не заметил. На уровне `Serializable` при фиксации проверяется и то, что транзакция читала: вторая отклонена (`False`), и на дежурстве остался один.

Вывод: «у нас есть транзакции» не означает, что гонок нет — зависит от уровня изоляции. Для критичных проверок используют сериализуемую изоляцию, атомарные операции вида «уменьши, если больше нуля» или проверку версии (как `ETag` в [модуле 05](../05-api-design/basics.ru.md)).

## CAP и сессионные гарантии на практике

Продолжение `Program.cs`: разделение сети в CP- и AP-кластерах.

```csharp
// 4. CAP: a network partition isolates node 2 from nodes 0 and 1.
var cp = new Cluster(3, Mode.Cp);
cp.TryWrite(0, "v1");
cp.Split(2);
Console.WriteLine($"CP: majority writes: {cp.TryWrite(0, "v2")}, minority writes: {cp.TryWrite(2, "other")}, minority reads: {cp.TryRead(2, out _)}");

var ap = new Cluster(3, Mode.Ap);
ap.Split(2);
ap.TryWrite(0, "left");
ap.TryWrite(2, "right");
ap.Heal();
ap.TryRead(0, out string? v0);
ap.TryRead(2, out string? v2);
Console.WriteLine($"AP after healing: node 0 = {v0}, node 2 = {v2}");
```

```text
CP: majority writes: True, minority writes: False, minority reads: False
AP after healing: node 0 = left, node 2 = right
```

Разбор:

- CP: узлы 0 и 1 (большинство) продолжают писать; узел 2 в меньшинстве отказывает и в записи, и в чтении: он не знает, актуальна ли его копия. Для клиента на этом узле это недоступность, зато расхождения нет.
- AP: обе стороны принимали записи (`left` и `right`), и после восстановления связи значения **остались разными**. Связь сама ничего не склеила: нужна явная сверка (последняя запись побеждает, слияние, ручной разбор — [модуль 12](../12-consensus-and-coordination/basics.ru.md)).

Сессионные гарантии слабее линеаризуемости, но спасают от самых неприятных эффектов. Файл `Ex03_Sessions.cs` реализует **монотонные чтения**: клиент не возвращается в прошлое.

```csharp
// Example: monotonic reads: a client never goes back in time.
// Module: system-design/07-consistency-and-cap (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Session"
namespace Consistency.Examples;

public sealed record Replica(long Version, string Value);

public sealed class Session
{
    private long _seen;

    // Returns null when the replica is older than what this client has already observed.
    public string? Read(Replica replica)
    {
        if (replica.Version < _seen) return null;
        _seen = replica.Version;
        return replica.Value;
    }
}
```

Конец `Program.cs`:

```csharp
// 5. Monotonic reads: a session never goes back in time.
var session = new Session();
Console.WriteLine("fresh replica: " + session.Read(new Replica(2, "new")));
Console.WriteLine("stale replica: " + (session.Read(new Replica(1, "old")) ?? "refused"));
```

```text
fresh replica: new
stale replica: refused
```

Сессия запомнила версию 2; когда следующий запрос попал на более старую реплику (версия 1), чтение отклонено: клиент иначе увидел бы, как новое значение «откатилось» на старое. Приложение может в этом случае повторить запрос на другую реплику или на лидера.

## Когда использовать

| Операция | Нужная гарантия |
|---|---|
| Списание денег, продажа последнего билета | линеаризуемость или сериализуемая транзакция |
| «Прочитай свою запись» (профиль после сохранения) | сессионные гарантии |
| Лента, комментарии | причинная: ответ не раньше вопроса |
| Счётчики просмотров, рекомендации | eventual |
| Отчёты по вчерашним данным | чтение с реплики, отставание допустимо |

| Система | Типичное поведение |
|---|---|
| Одиночная реляционная база (PostgreSQL) | сильная согласованность на лидере; чтения с реплик отстают |
| Cassandra | настраиваемая: уровни согласованности на запрос (кворумы из [модуля 06](../06-replication-and-partitioning/basics.ru.md)) |
| Кэш и CDN | eventual: данные живут до истечения TTL ([модуль 03](../03-caching/basics.ru.md)) |
| Системы на консенсусе (etcd, ZooKeeper) | линеаризуемые записи за счёт задержки ([модуль 12](../12-consensus-and-coordination/basics.ru.md)) |

Как транзакции и изоляция устроены в конкретной СУБД — в [модуле о транзакциях PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. В <code>GoOffDuty</code> пусть обе транзакции пишут одну и ту же строку (<code>anna</code>) на уровне <code>Snapshot</code>. Что изменится?</summary>

Вторая фиксация будет отклонена даже на `Snapshot`: обе транзакции записали одну строку, срабатывает правило «побеждает первый зафиксировавший». Write skew появляется только тогда, когда транзакции пишут разные строки, опираясь на общее прочитанное.

</details>

<details>
<summary>2. Кластер из 5 узлов, режим CP, сеть разделилась на 2 и 3 узла. Какая сторона продолжит работать?</summary>

Сторона из 3 узлов: у неё большинство (3 > 5/2). Сторона из 2 узлов отказывает на чтение и запись. Поэтому кластеры берут нечётное число узлов: при 4 узлах разделение 2+2 оставило бы без большинства обе стороны.

</details>

<details>
<summary>3. Почему «мы выбрали CA» не бывает в распределённой системе?</summary>

Разделения сети неизбежны (обрыв кабеля, перегрузка, сбой маршрутизатора), поэтому свойство P не выбирают: оно происходит. «CA» означает систему, которая не переживёт разделение, то есть один узел или кластер, который при разделении теряет либо согласованность, либо доступность — по сути CP или AP.

</details>

## Типичные ошибки новичков

- ❌ «У нас транзакции, значит гонок нет» → ✅ зависит от уровня изоляции: снимок допускает write skew.
- ❌ «Мы выбрали CA» → ✅ разделения всё равно случаются: выбирают поведение при них.
- ❌ Прочитать, посчитать и записать без защиты → ✅ атомарная операция, проверка версии или сериализуемая транзакция.
- ❌ Считать eventual consistency «почти мгновенной» → ✅ срока она не обещает; проектируйте для минут и более.
- ❌ Требовать сильнейшую согласованность везде → ✅ выбирать гарантию под операцию: лишнее стоит задержки и доступности.
- ❌ Путать C в ACID и C в CAP → ✅ это разные свойства.

## Итоги

- Согласованность в CAP — линеаризуемость; C в ACID — соблюдение правил данных; изоляция — отдельная тема.
- Модели от строгой к слабой: линеаризуемость, причинная, сессионные гарантии, eventual; сильнее — дороже.
- При разделении сети выбирают: отказать части запросов (CP) или принять расхождение (AP); «выбрать два из трёх» упрощение.
- Параллельные транзакции порождают аномалии (потерянное обновление, write skew); уровень изоляции определяет, какие из них допустимы.
- Гарантию выбирают для каждой операции отдельно.

**Дальше:** строгая согласованность между сервисами дорога, и чаще они общаются асинхронно, передавая события. Как устроен такой обмен и как не потерять и не задвоить сообщение — в [модуле 08 · Сообщения и события](../08-messaging-and-events/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — PACELC, линеаризуемость, CRDT
- До этого: [06 · Репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md)
- Следующий модуль: [08 · Сообщения и события](../08-messaging-and-events/basics.ru.md)
- Аналог: [Транзакции в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)

## Источники

- [PostgreSQL: изоляция транзакций](https://www.postgresql.org/docs/current/transaction-iso.html)
- [Brewer: CAP Twelve Years Later](https://www.infoq.com/articles/cap-twelve-years-later-how-the-rules-have-changed/)
