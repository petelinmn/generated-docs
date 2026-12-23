---
title: "Репликация и партиционирование: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 06-replication-and-partitioning
part: 2
tags: [replication, partitioning, sharding, quorum, replication-lag, hash-partitioning]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Репликация и партиционирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Хранение данных](../04-data-storage/basics.ru.md), [05 · Проектирование API](../05-api-design/basics.ru.md), транзакции в общих чертах · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-design-process/basics.ru.md) расчёт для мессенджера дал около 7 тысяч записей в секунду и 100 терабайт данных в год. Одна база данных на одном сервере столкнётся с двумя проблемами: когда-нибудь этот сервер откажет, а данные когда-нибудь перестанут на него помещаться. Отказ решает **репликация** — хранение копий данных на нескольких серверах. Объём решает **партиционирование** — деление данных на части, которые лежат на разных серверах.

Модуль отвечает на вопросы:

1. **Как устроена репликация с лидером** и почему реплика может отдавать старое значение (лаг репликации).
2. **Что такое кворум** и когда чтения гарантированно видят последнюю запись.
3. **Как делить данные**: по диапазону или по хэшу, и что происходит при добавлении сервера.

После модуля можно выбрать схему репликации, объяснить, откуда берётся «пропавшее» сохранение, выбрать ключ деления и оценить, сколько данных переедет при добавлении узла. Следующий шаг — [согласованность и CAP](../07-consistency-and-cap/basics.ru.md): какие гарантии можно давать клиентам при такой архитектуре.

## Лидер и реплики

Аналогия: главная бухгалтерская книга и её копии в филиалах. Записи вносят только в главную; копии сверяют с неё по порядку. Если главная сгорела, одну из копий объявляют главной. Читать можно из любой копии, но в только что переписанной копии последней записи ещё нет.

```mermaid
flowchart LR
    C[Клиент] -->|запись| L[(Лидер)]
    L -->|журнал изменений| F1[(Реплика 1)]
    L -->|журнал изменений| F2[(Реплика 2)]
    C -.->|чтение| F1
    C -.->|чтение| F2
```

Запись принимает **лидер** (leader, он же primary или master): он применяет её и добавляет в **журнал изменений**. **Реплики** (followers) получают журнал и применяют записи по порядку. Чтения можно отдавать репликам и так разгружать лидера — полезно, когда чтений намного больше записей, как в расчёте модуля 01.

| Схема | Кто принимает запись | Особенность |
|---|---|---|
| Один лидер | один узел | нет конфликтов записи, но нужен **failover** — выбор нового лидера при отказе |
| Несколько лидеров | несколько узлов | пишут рядом с пользователем, но возникают конфликты |
| Без лидера | клиент пишет сразу в несколько реплик | кворумы и восстановление копий |

Репликация бывает **синхронной** (лидер подтверждает запись, только когда реплика её сохранила: надёжнее, но медленнее и зависит от реплики) и **асинхронной** (лидер подтверждает сразу, реплики догоняют: быстро, но при отказе лидера последние записи могут потеряться). Чаще всего её делают асинхронной, а оговорки разбирают в [продвинутой теории](advanced.ru.md#синхронная-и-асинхронная-репликация).

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o replication
cd replication
```

Файлы `Ex01_ReplicationLag.cs`, `Ex02_Quorum.cs`, `Ex03_Partitioning.cs` и `Ex07_Rebalancing.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты к ним — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Узлы в примерах — объекты в одном процессе: так отставание и отказы задаются явно, а вывод повторяется при каждом запуске.

## Отставание реплики

Файл `Ex01_ReplicationLag.cs` моделирует лидера с журналом и реплику, которая применяет журнал, когда вызывают `Replicate`:

```csharp
// Example: asynchronous replication, lag and read-your-writes.
// Module: system-design/06-replication-and-partitioning (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~ReplicationLag"
namespace Replication.Examples;

public sealed class Leader
{
    private readonly List<(string Key, string Value)> _log = [];
    private readonly Dictionary<string, string> _data = [];

    public IReadOnlyList<(string Key, string Value)> Log => _log;

    // Returns the log position of the write.
    public long Write(string key, string value)
    {
        _log.Add((key, value));
        _data[key] = value;
        return _log.Count;
    }

    public string? Read(string key) => _data.GetValueOrDefault(key);
}

public sealed class Follower(Leader leader)
{
    private readonly Dictionary<string, string> _data = [];

    public long AppliedPosition { get; private set; }

    // Called explicitly, so the lag is under the control of the caller.
    public void Replicate(int maxEntries = int.MaxValue)
    {
        while (AppliedPosition < leader.Log.Count && maxEntries-- > 0)
        {
            var (key, value) = leader.Log[(int)AppliedPosition];
            _data[key] = value;
            AppliedPosition++;
        }
    }

    public string? Read(string key) => _data.GetValueOrDefault(key);
}

public static class Routing
{
    // The client remembers the position of its last write and presents it with reads.
    public static string? ReadYourWrites(Leader leader, Follower follower, string key, long lastWritePosition) =>
        follower.AppliedPosition >= lastWritePosition ? follower.Read(key) : leader.Read(key);
}
```

Лаг (replication lag) здесь под контролем вызывающего: пока `Replicate` не вызван, реплика не знает о новых записях. В реальной системе `Replicate` — это сетевой обмен, и он занимает время. Начало `Program.cs`:

```csharp
using Replication.Examples;

// 1. Replication lag: the follower answers with an old value until it catches up.
var leader = new Leader();
var follower = new Follower(leader);
leader.Write("name", "Anna");
Console.WriteLine($"leader: {leader.Read("name")}, follower: {follower.Read("name") ?? "null"} (not replicated yet)");
follower.Replicate();
Console.WriteLine($"after Replicate: follower: {follower.Read("name")}");

// 2. Read your writes: a client that has just written asks the leader if the follower is behind.
leader.Write("name", "Boris");
Console.WriteLine($"stale read:       {follower.Read("name")}");
long last = leader.Log.Count;
Console.WriteLine($"read-your-writes: {Routing.ReadYourWrites(leader, follower, "name", last)}");
```

```text
leader: Anna, follower: null (not replicated yet)
after Replicate: follower: Anna
stale read:       Anna
read-your-writes: Boris
```

Разбор:

- После записи лидер уже знает `Anna`, а реплика возвращает `null`: журнал ещё не дошёл. Пользователь сохранил профиль, обновил страницу, запрос ушёл на реплику — и он видит прежнее состояние.
- После `Replicate` реплика догнала лидера.
- Вторая запись (`Boris`) снова не доехала, и «обычное» чтение с реплики вернуло устаревшее `Anna`.
- `ReadYourWrites` решает проблему для автора записи: клиент помнит позицию своей последней записи в журнале и приносит её с запросом на чтение. Если реплика дошла до этой позиции, ответ берётся с неё, иначе — с лидера. Автор всегда видит свои изменения, а остальные пользователи по-прежнему читают с реплик.

Эта задержка — не ошибка, а цена асинхронной репликации; какие гарантии можно дать пользователям, разбирает следующий модуль.

## Кворумы

В схеме без лидера клиент пишет сразу в несколько реплик и читает из нескольких. Пусть реплик **N**, запись считается успешной после ответа **W** из них, а читают у **R** реплик. Если **W + R > N**, любое множество читаемых реплик пересекается с любым множеством записанных: среди прочитанных есть хотя бы одна с последним значением, и по номеру версии её можно узнать.

Файл `Ex02_Quorum.cs`:

```csharp
// Example: quorum reads and writes over N replicas.
// Module: system-design/06-replication-and-partitioning (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Quorum"
namespace Replication.Examples;

public sealed class QuorumRegister(int n)
{
    private readonly (long Version, string? Value)[] _replicas = new (long, string?)[n];

    // The caller names the replicas that answered: failures are explicit and repeatable.
    public void Write(long version, string value, params int[] reached)
    {
        foreach (int i in reached)
            if (version > _replicas[i].Version) _replicas[i] = (version, value);
    }

    public (long Version, string? Value) Read(params int[] asked) =>
        asked.Select(i => _replicas[i]).MaxBy(r => r.Version);
}

public static class Quorum
{
    // Every read set shares a replica with every write set.
    public static bool Overlaps(int n, int w, int r) => w + r > n;

    // Number of unavailable replicas that still leaves both operations possible.
    public static int ToleratedFailures(int n, int w, int r) => n - Math.Max(w, r);
}
```

Продолжение `Program.cs`:

```csharp
// 3. Quorums: do read and write sets overlap?
Console.WriteLine($"N=3 W=2 R=2 overlap: {Quorum.Overlaps(3, 2, 2)}, tolerated failures: {Quorum.ToleratedFailures(3, 2, 2)}");
Console.WriteLine($"N=3 W=1 R=1 overlap: {Quorum.Overlaps(3, 1, 1)}");
```

```text
N=3 W=2 R=2 overlap: True, tolerated failures: 1
N=3 W=1 R=1 overlap: False
```

При трёх репликах и `W=R=2` чтение всегда пересекается с записью, и система переживает отказ одной реплики. При `W=R=1` быстрее, но чтение может попасть на реплику без последней записи. Подробности — в [продвинутой теории](advanced.ru.md#кворумы).

## Партиционирование

Репликация копирует *все* данные на каждый узел, поэтому объём она не уменьшает. Когда данные не помещаются на один сервер, их делят на **партиции** (shards, шарды): у каждой своё подмножество, а каждая партиция сама реплицируется.

| Вид | Что делит |
|---|---|
| Горизонтальное (шардирование) | строки: схема одна, у каждого шарда своё подмножество строк |
| Вертикальное | поля одной сущности по характеру использования (частые отдельно от редких) |
| Функциональное | данные по бизнес-областям: пользователи в одной базе, заказы в другой |

Как определить, в какую партицию попадает ключ? Два основных способа. **По диапазону** — каждой партиции своя полоса значений ключа. **По хэшу** — хэш-функция превращает ключ в число, а остаток от деления на число партиций выбирает партицию.

Файл `Ex03_Partitioning.cs`:

```csharp
// Example: range and hash partitioning, hot partitions and key salting.
// Module: system-design/06-replication-and-partitioning (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Partitioning"
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace Replication.Examples;

public static class Partitioning
{
    // upperBounds are exclusive and sorted; keys beyond the last bound go to the last partition.
    public static int ByRange(long key, params long[] upperBounds)
    {
        for (int i = 0; i < upperBounds.Length; i++)
            if (key < upperBounds[i]) return i;
        return upperBounds.Length;
    }

    // A stable hash: every process must route a key the same way.
    public static int ByHash(string key, int partitions)
    {
        uint hash = BinaryPrimitives.ReadUInt32BigEndian(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
        return (int)(hash % (uint)partitions);
    }

    // Splits one hot key into several; readers must then query every bucket.
    public static string Salted(string key, long sequence, int buckets) => $"{key}#{sequence % buckets}";

    public static IEnumerable<string> AllBuckets(string key, int buckets) =>
        Enumerable.Range(0, buckets).Select(i => $"{key}#{i}");

    public static int[] Load(IEnumerable<int> assignments, int partitions)
    {
        int[] load = new int[partitions];
        foreach (int p in assignments) load[p]++;
        return load;
    }
}
```

`ByHash` использует стабильный хэш SHA-256: стандартный `string.GetHashCode()` в .NET случаен для каждого запуска процесса, и два сервера разложили бы один ключ по разным партициям. Продолжение `Program.cs`:

```csharp
// 4. Range partitioning against hash partitioning for sequential keys.
int[] byRange = Partitioning.Load(
    Enumerable.Range(3000, 1000).Select(k => Partitioning.ByRange(k, 1000, 2000, 3000)), 4);
int[] byHash = Partitioning.Load(
    Enumerable.Range(3000, 1000).Select(k => Partitioning.ByHash($"{k}", 4)), 4);
Console.WriteLine("range load: " + string.Join(", ", byRange));
Console.WriteLine("hash load:  " + string.Join(", ", byHash));
```

```text
range load: 0, 0, 0, 1000
hash load:  234, 246, 266, 254
```

Разбор: тысяча новых записей с растущими ключами 3000–3999 при границах диапазонов 1000, 2000, 3000 целиком попала в последнюю партицию: остальные простаивают, а одна перегружена (**горячая партиция**). Хэш распределил те же ключи почти поровну. Цена хэша: запрос «с — по» больше не обращается к одной партиции, его приходится рассылать на все. Диапазоны удобны для запросов по интервалам, но плохи при ключах, которые растут со временем.

## Добавление узла

Когда данных становится больше, добавляют сервер. Если партиция выбирается как `хэш % число_узлов`, то при смене числа узлов почти все ключи меняют место. Файл `Ex07_Rebalancing.cs` показывает альтернативу: **много логических партиций** на немногих узлах. Ключ навсегда принадлежит своей логической партиции, а при добавлении узла переезжают целые партиции, и только нужное количество.

```csharp
// Example: many logical partitions, few nodes: adding a node moves whole partitions and no more than needed.
// Module: system-design/06-replication-and-partitioning (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Rebalancing"
namespace Replication.Examples;

public static class Rebalancing
{
    // assignment[p] = node of logical partition p.
    public static int[] Initial(int partitions, int nodes) => [.. Enumerable.Range(0, partitions).Select(p => p % nodes)];

    public static int[] AddNode(IReadOnlyList<int> assignment, int newNode)
    {
        int[] result = [.. assignment];
        int target = result.Length / (newNode + 1);

        for (int moved = 0; moved < target; moved++)
        {
            // Take from whoever has most, so the old nodes end up even.
            int donor = result.Where(n => n != newNode).CountBy(n => n).MaxBy(g => g.Value).Key;
            result[Array.LastIndexOf(result, donor)] = newNode;
        }
        return result;
    }
}
```

Конец `Program.cs`:

```csharp
// 5. Adding a node: hash % N moves most keys, logical partitions move only what is needed.
string[] keys = [.. Enumerable.Range(0, 10_000).Select(i => $"user:{i}")];
int moved = keys.Count(k => Partitioning.ByHash(k, 4) != Partitioning.ByHash(k, 5));
Console.WriteLine($"hash % N, 4 -> 5 nodes: {moved} of 10000 keys move");
int[] before = Rebalancing.Initial(1024, 4);
int[] after = Rebalancing.AddNode(before, newNode: 4);
int changed = Enumerable.Range(0, 1024).Count(p => before[p] != after[p]);
Console.WriteLine($"1024 logical partitions, 4 -> 5 nodes: {changed} of 1024 partitions move");
```

```text
hash % N, 4 -> 5 nodes: 8076 of 10000 keys move
1024 logical partitions, 4 -> 5 nodes: 204 of 1024 partitions move
```

При переходе с 4 на 5 узлов «хэш по модулю» переместил 81% ключей, а схема с 1024 логическими партициями — около 20% (204 из 1024): ровно столько, чтобы новый узел получил пятую часть. Так устроены, например, Redis Cluster (16 384 слота хэша, которые распределяют по узлам) и OpenSearch (первичные шарды переезжают между узлами); консистентное хэширование из [модуля 02](../02-scalability-and-load-balancing/advanced.ru.md#consistent-hashing) решает ту же задачу другим способом.

## Когда использовать

| Ситуация | Что применить |
|---|---|
| Чтений много, данные умещаются на узел | реплики для чтения |
| Нужна доступность при отказе узла | репликация и автоматический failover |
| Данные или нагрузка записи не умещаются на узел | партиционирование (шардирование) |
| Запросы идут по диапазону времени | партиции по диапазону, но с защитой от горячей последней партиции |
| Ключи — идентификаторы пользователей | партиции по хэшу |
| Нужна защита от удаления или порчи данных | резервные копии: реплика не заменит их |

| Критерий | Репликация | Партиционирование |
|---|---|---|
| Что решает | отказоустойчивость, чтения | объём данных, запись |
| Объём на узле | полный | часть |
| Усложняет | согласованность чтений | запросы через границы партиций, транзакции |
| Начинать с | сразу, почти всегда | когда расчёт показал, что узла мало |

Примеры в других технологиях: репликация и партиционирование в [PostgreSQL](../../../postgresql/modules/11-replication/overview.ru.md) и [Kafka](../../../kafka/modules/07-replication-and-availability/overview.ru.md) устроены по тем же принципам.

## Попробуйте сами

<details>
<summary>1. Вызовите <code>follower.Replicate(1)</code> при двух записях в журнале и прочитайте значение. Что вернёт реплика?</summary>

`Replicate(1)` применит только одну запись из журнала, поэтому реплика покажет состояние после первой записи, а `AppliedPosition` будет равен 1. Параметр `maxEntries` моделирует реплику, которая применяет журнал медленнее, чем лидер его пишет.

</details>

<details>
<summary>2. При <code>N=5</code> какие <code>W</code> и <code>R</code> гарантируют пересечение и сколько отказов выдерживает пара <code>W=3, R=3</code>?</summary>

Условие `W + R > 5`: например, `3+3`. `ToleratedFailures(5, 3, 3)` равен `5 − 3 = 2`: система продолжает читать и писать при двух недоступных репликах.

</details>

<details>
<summary>3. Почему ключ партиции «страна» плох для таблицы пользователей?</summary>

Значений мало (около двухсот), а распределение неравномерно: одна страна может занимать 30% строк, и её партиция станет горячей, а партиций больше числа значений не получить. Ключ должен иметь много различных значений и равномерно использоваться (высокая кардинальность): идентификатор пользователя подходит лучше.

</details>

## Типичные ошибки новичков

- ❌ Считать реплику резервной копией → ✅ нужны обе: реплика повторяет и случайное удаление.
- ❌ Читать с реплики сразу после своей записи → ✅ учитывать лаг: читать у лидера или по позиции (`read-your-writes`).
- ❌ Ключ партиции с малым числом значений (страна, статус) → ✅ высокая кардинальность.
- ❌ Выбирать партицию как `хэш % N` при изменяемом числе узлов → ✅ много логических партиций или консистентное хэширование.
- ❌ Использовать `string.GetHashCode()` для маршрутизации → ✅ стабильный хэш, одинаковый во всех процессах.
- ❌ Шардировать «на будущее» → ✅ сначала оценка нагрузки и объёма ([модуль 01](../01-design-process/basics.ru.md)): шардирование усложняет всё остальное.

## Итоги

- Репликация даёт отказоустойчивость и масштабирует чтения; партиционирование делит данные и масштабирует запись и объём.
- Запись принимает лидер, реплики догоняют по журналу; пока они не догнали, реплика отдаёт устаревшее значение.
- Чтение собственной записи обеспечивает маршрутизация по позиции в журнале.
- При `W + R > N` чтения и записи в кворумах пересекаются.
- Диапазон удобен для интервальных запросов, но порождает горячую партицию при растущих ключах; хэш выравнивает нагрузку, но ломает диапазонные запросы.
- Много логических партиций позволяют добавлять узлы, перемещая лишь необходимую долю данных.

**Дальше:** реплика, отдающая старое значение, — частный случай общего вопроса: какие гарантии читатель получает в распределённой системе, и за какую цену. Это тема [модуля 07 · Согласованность и CAP](../07-consistency-and-cap/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — синхронная репликация, кворумы, горячие ключи, перебалансировка
- До этого: [05 · Проектирование API](../05-api-design/basics.ru.md)
- Следующий модуль: [07 · Согласованность и CAP](../07-consistency-and-cap/basics.ru.md)
- Аналог: [Репликация в Kafka](../../../kafka/modules/07-replication-and-availability/overview.ru.md), [Репликация в PostgreSQL](../../../postgresql/modules/11-replication/overview.ru.md)

## Источники

- [Azure: партиционирование данных](https://learn.microsoft.com/azure/architecture/best-practices/data-partitioning)
- [PostgreSQL: партиционирование таблиц](https://www.postgresql.org/docs/current/ddl-partitioning.html)
