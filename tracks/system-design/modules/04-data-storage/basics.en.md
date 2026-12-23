---
title: "Data storage: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 04-data-storage
part: 1
tags: [data-storage, sql, nosql, index, query-plan, sqlite]
versions: ".NET 11, C# 15, Microsoft.Data.Sqlite 11.0.0 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Data storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Caching](../03-caching/basics.en.md), SQL basics · **Time:** ~2 h

## What this module is about

The cache from [module 03](../03-caching/basics.en.md) takes part of the reads off the storage, but the data itself, messages, users and chats, still lies somewhere, and almost everything depends on that choice: which queries are fast, which are impossible, what growth costs. Changing the storage later is expensive: queries, transactions and operations all change. So the choice starts not with the name of a database but with questions: what do we read, by which key, in which order and how often do we write.

The module answers these questions:

1. **Which storage models exist** and which tasks each suits.
2. **How to choose a storage from the work scenario** (access patterns).
3. **What an index is**, why it speeds up reading by orders of magnitude and what it pays for that.

After the module you will be able to list the messenger's queries, choose storages for them, see from a query plan whether the database uses an index, and measure the difference. The next step is [API design](../05-api-design/basics.en.md): how a service exposes this data to clients.

## Storage models

An analogy: a home needs different containers for different things. A wardrobe with labelled shelves (a relational database) suits everything that must be found by various attributes; numbered cells (key-value) suit the case when the number is known; a folder archive (a document database) suits when a whole document is needed; a warehouse for bulky items (object storage) suits heavy things found by name. There is no universal container.

```mermaid
flowchart TD
    Q{What access is needed?}
    Q -->|relations, transactions, any queries| R[Relational DB]
    Q -->|by key, very fast| K[Key-value]
    Q -->|a whole nested object| D[Document DB]
    Q -->|huge write stream by key| W[Wide-column]
    Q -->|text search| S[Search index]
    Q -->|large files| O[Object storage]
```

| Model | Strength | Typical use | Examples |
|---|---|---|---|
| Relational | relations between tables, transactions, arbitrary queries | the application's main data | [PostgreSQL](../../../postgresql/overview.en.md), SQL Server |
| Key-value | access by key in fractions of a millisecond | cache, sessions, counters | [Redis](../../../redis/overview.en.md) |
| Document | a nested object is read and written whole | catalogues, profiles | [MongoDB](../../../mongodb/overview.en.md) |
| Wide-column | a huge write stream, data laid out by partition key | events, a message feed | Cassandra |
| Search index | full-text search, filters, aggregations | search over a catalogue and logs | [OpenSearch](../../../opensearch/modules/01-opensearch-basics/overview.en.md) |
| Columnar analytical | fast sums and groupings over billions of rows | reports, analytics | [ClickHouse](../../../clickhouse/overview.en.md) |
| Object storage | large immutable files | media, backups | S3, Azure Blob Storage |

A **transaction** is a group of operations that is executed completely or not at all; more in [module 07](../07-consistency-and-cap/basics.en.md). Unless there is a weighty reason, start with a relational database: it can do almost everything, and its limits appear only at large volumes. Several storages in one system are acceptable (profiles in a database, search in OpenSearch, photos in object storage), but each must be maintained and the data between them kept consistent ([module 10](../10-distributed-transactions/basics.en.md)).

## Access patterns

An **access pattern** describes how an application reads and writes data. A storage is chosen from patterns, not from a technology's popularity. For the messenger:

| Operation | Frequency | What is needed |
|---|---|---|
| The last 20 messages of a chat | very often (read) | fast search by `(chat_id, time)` |
| Add a message | very often (write) | cheap write, order within a chat |
| Find a message by text | rarely | full-text search |
| Upload a photo | sometimes | large files |
| A user profile by id | often | read by key |

The first two operations point to the key `(chat_id, sent_at)`: a relational database with an index or a wide-column storage; the third to a separate search index; the fourth to object storage, with only a link left in the database. A profile by id is classic key-value, or an ordinary table plus a cache.

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project with the SQLite package, an embedded database that needs no server:

```bash
dotnet new console -o storage
cd storage
dotnet add package Microsoft.Data.Sqlite
```

Place the files `Ex02_SecondaryIndex.cs` and `Ex03_QueryPlans.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. SQLite is chosen because the query plan and the way an index works in it are the same in meaning as in server DBMSs, and it starts with one command.

## Indexes

Imagine a table of a million messages and the query "the last 20 messages of chat 7". Without a hint the database has to look through all million rows. An **index** is a separate ordered structure: by a value it finds the needed rows without looking through the whole table (like the subject index at the end of a book). The price of fast reads is slower writes: every write updates all of a table's indexes and takes space.

The file `Ex02_SecondaryIndex.cs` shows the idea on in-memory objects: the table looks up an order by key in a dictionary (`_rows`), while the **secondary index** `_byTotal` keeps "total, id" pairs in sorted form.

```csharp
// Example: a secondary index is a second sorted structure kept in step with the data.
// Module: system-design/04-data-storage (basics)
// Tests: dotnet test --filter "FullyQualifiedName~SecondaryIndex"
namespace DataStorage.Examples;

public sealed record Order(int Id, int CustomerId, decimal Total);

public sealed class OrderTable
{
    private readonly Dictionary<int, Order> _rows = [];                    // primary key
    private readonly SortedSet<(decimal Total, int Id)> _byTotal = [];     // secondary index

    // Every write pays for every index.
    public void Upsert(Order order)
    {
        if (_rows.TryGetValue(order.Id, out Order? old)) _byTotal.Remove((old.Total, old.Id));
        _rows[order.Id] = order;
        _byTotal.Add((order.Total, order.Id));
    }

    public Order? Find(int id) => _rows.GetValueOrDefault(id);

    // The id is part of the index key, so equal totals do not collide.
    public IEnumerable<Order> TotalBetween(decimal min, decimal max) =>
        _byTotal.GetViewBetween((min, int.MinValue), (max, int.MaxValue)).Select(e => _rows[e.Id]);
}
```

`Upsert` shows the price of an index: when an order changes, the old entry is removed from the index and a new one is added. The id is part of the index key so that orders with equal totals do not collide. Thanks to sorting, the range "total from 10 to 250" is read without going through all orders. The start of `Program.cs`:

```csharp
using System.Diagnostics;
using DataStorage.Examples;

// 1. A secondary index: a range query without scanning every order.
var table = new OrderTable();
table.Upsert(new Order(1, 7, 50m));
table.Upsert(new Order(2, 7, 300m));
table.Upsert(new Order(3, 8, 120m));
table.Upsert(new Order(4, 9, 120m));
Console.WriteLine("total 10..250: " + string.Join(", ", table.TotalBetween(10m, 250m).Select(o => o.Id)));
table.Upsert(new Order(2, 7, 200m)); // the order total changed: the index entry moves
Console.WriteLine("total 10..250: " + string.Join(", ", table.TotalBetween(10m, 250m).Select(o => o.Id)));
```

```text
total 10..250: 1, 3, 4
total 10..250: 1, 3, 4, 2
```

Order 2 with 300 did not fall into the range; after its total changed to 200 its index entry moved, and it ended up at the end of the result (the result is ordered by total: 50, 120, 120, 200).

## The query plan

How do you know whether the database uses an index? Request the **query plan**: a description of how the database will execute the query. In SQLite this is `EXPLAIN QUERY PLAN`: the word `SCAN` means looking through the whole table, `SEARCH` means going only to the needed part through an index.

The file `Ex03_QueryPlans.cs` creates an in-memory database with a messages table and can show the plan:

```csharp
// Example: how an index changes the query plan (SQLite, in memory).
// Module: system-design/04-data-storage (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~QueryPlan"
using Microsoft.Data.Sqlite;

namespace DataStorage.Examples;

public sealed class MessagesDb : IDisposable
{
    // The in-memory database lives as long as this connection.
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public MessagesDb()
    {
        _connection.Open();
        Execute("CREATE TABLE messages (id INTEGER PRIMARY KEY, chat_id INTEGER, sent_at INTEGER, body TEXT)");
    }

    public void Execute(string sql)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    // Runs a query that returns one number, such as COUNT(*).
    public long Scalar(string sql)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        return (long)command.ExecuteScalar()!;
    }

    // The wording of the plan may change between SQLite releases: for humans, not for program logic.
    public string Plan(string query)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = "EXPLAIN QUERY PLAN " + query;
        using SqliteDataReader reader = command.ExecuteReader();

        var steps = new List<string>();
        while (reader.Read()) steps.Add(reader.GetString(3));
        return string.Join("; ", steps);
    }

    public void Dispose() => _connection.Dispose();
}
```

The continuation of `Program.cs`:

```csharp
// 2. A query plan before and after an index.
const string Query = "SELECT body FROM messages WHERE chat_id = 1 ORDER BY sent_at DESC LIMIT 20";
using var db = new MessagesDb();
Console.WriteLine("without index: " + db.Plan(Query));
db.Execute("CREATE INDEX ix_chat ON messages (chat_id, sent_at)");
Console.WriteLine("with index:    " + db.Plan(Query));
```

```text
without index: SCAN messages; USE TEMP B-TREE FOR ORDER BY
with index:    SEARCH messages USING INDEX ix_chat (chat_id=?)
```

Walk-through:

- Without an index: `SCAN messages` goes through the whole table, and `USE TEMP B-TREE FOR ORDER BY` additionally sorts what was found in a temporary structure.
- With the composite index `(chat_id, sent_at)`: `SEARCH ... USING INDEX` jumps straight to the messages of the needed chat, already ordered by time, so no sorting is needed.
- The column order in an index matters: equality first (`chat_id`), then ordering (`sent_at`). This index speeds up "the latest messages of a chat" but does not help search by `sent_at` alone.

The plan format changes between SQLite versions: it is meant for humans, and program logic should not rely on it. Now let us measure the gain on a million rows: 100 queries for "the last 20 messages of a chat" without an index and with it. The end of `Program.cs`:

```csharp
// 3. The same index on a million rows: time of 100 queries with and without it.
using var big = new MessagesDb();
big.Execute("""
    WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < 1000000)
    INSERT INTO messages SELECT i, i % 1000, i, 'text' FROM n
    """);
Console.WriteLine("rows: " + big.Scalar("SELECT COUNT(*) FROM messages"));

long Measure()
{
    var sw = Stopwatch.StartNew();
    for (int chat = 0; chat < 100; chat++)
        big.Scalar($"SELECT COUNT(*) FROM (SELECT body FROM messages WHERE chat_id = {chat} ORDER BY sent_at DESC LIMIT 20)");
    return sw.ElapsedMilliseconds;
}
long scan = Measure();
big.Execute("CREATE INDEX ix_chat ON messages (chat_id, sent_at)");
long indexed = Measure();
Console.WriteLine($"100 queries without index: {scan} ms");
Console.WriteLine($"100 queries with index:    {indexed} ms");
```

```text
rows: 1000000
100 queries without index: 6934 ms
100 queries with index:    2 ms
```

Absolute values depend on the computer; the ratio matters: on a million rows queries without an index are three orders of magnitude slower. Each query without an index looked through the whole table (about 70 ms), with the index it took tens of microseconds. Data growth slows a scan linearly, while an index lookup barely slows down: it depends logarithmically on the number of rows.

## When to use

| Situation | Choice |
|---|---|
| Relations, integrity constraints, transactions and varied queries are needed | a relational database (the default) |
| A profile or session is read only by id | key-value, or a table with a cache |
| Data is a whole document of variable shape | a document database |
| A huge write stream and reads by partition key | wide-column |
| Text search with filters | a search index next to the main database |
| Photos, video, backups | object storage + a link in the database |
| Heavy analytics over billions of rows | a columnar analytical database, not the main one |

| Criterion | Relational | Document | Key-value | Wide-column |
|---|---|---|---|---|
| Arbitrary queries | excellent | average | by key only | by partition key |
| Relations and joins | yes | limited | no | no |
| Transactions | full | within a document (usually) | per key | limited |
| Horizontal growth | harder ([module 06](../06-replication-and-partitioning/basics.en.md)) | easier | easier | designed for it |
| Schema change | migrations | flexible | — | rigid by key |

Indexes are needed when a query reads a small part of a large table. For a table of a hundred rows, or a query reading a large share of the rows, an index is not needed: the database would choose a scan itself.

## Try it yourself

<details>
<summary>1. Create an index only on <code>sent_at</code> instead of <code>(chat_id, sent_at)</code> and look at the plan of the same query.</summary>

The plan will be `SCAN messages USING INDEX ix_time`: no sort is needed, but the table is walked in time order and `chat_id` is checked on every row during the walk; this is still a scan (`SCAN`), not a search (`SEARCH`). The column order of a composite index determines which query it speeds up: equality columns first, then ordering columns.

</details>

<details>
<summary>2. What happens to writes if five more indexes are created on the table?</summary>

Each insert and update will refresh six structures instead of one, so writing slows down and disk usage grows. Indexes are created for real queries, and unused ones are dropped.

</details>

<details>
<summary>3. Where should a profile photo be stored: in a column of the users table or separately?</summary>

Separately, in object storage; the table keeps a link. Large values bloat rows and slow down all queries to the table, backups and replication, while object storage is designed precisely for large files and for serving through a CDN.

</details>

## Beginner mistakes

- ❌ Choosing a database by popularity → ✅ by access patterns and consistency requirements.
- ❌ Storing files in rows of the main table → ✅ object storage and a link.
- ❌ Not looking at the query plan → ✅ check on data of realistic volume: on a small table any query is fast.
- ❌ Treating an index as free → ✅ it takes space and slows down writes.
- ❌ Indexing every column → ✅ indexes for specific queries, with column order in mind.
- ❌ Taking several storages "just in case" → ✅ each storage must be maintained and kept consistent with the others.

## Summary

- A storage is chosen by access patterns: what we read, by which key, how often we write.
- A relational database is the default; key-value, document, wide-column, search and object storages solve narrower tasks.
- An index is a separate ordered structure: it speeds up reads but slows down writes and takes space.
- The query plan shows whether the whole table is scanned (`SCAN`) or an index is searched (`SEARCH`).
- On a million rows an index cut 100 queries from seconds to milliseconds.

**Next:** data is now stored and found quickly, and clients and other services must get it through a clear interface. How to design such an interface is in [module 05 · API design](../05-api-design/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — B-tree and LSM, write-ahead log, columnar storage
- Before: [03 · Caching](../03-caching/basics.en.md)
- Next module: [05 · API design](../05-api-design/basics.en.md)
- Analogue: [SQL queries in PostgreSQL](../../../postgresql/modules/02-sql-queries/overview.en.md)

## Sources

- [SQLite: EXPLAIN QUERY PLAN](https://www.sqlite.org/eqp.html)
- [SQLite: Query Planning](https://www.sqlite.org/queryplanner.html)
