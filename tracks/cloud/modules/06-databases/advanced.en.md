---
title: "06 · Databases: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# 06 · Databases: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Scaling Cosmos DB and surviving failures.

## The partition key

Items with the same key value form a logical partition; logical partitions are spread over physical ones. Limits: 20 GB per logical partition and 10,000 RU/s per physical one (which stores up to 50 GB). A model spreading 1000 writes over four partitions:

```csharp
// 1000 writes: each has a user, a country and a date.
var writes = Enumerable.Range(0, 1000)
    .Select(i => (User: $"user-{i}", Country: i % 10 < 8 ? "DE" : "FR", Date: "2026-12-07"));

Show("by user", writes.Select(w => w.User));
Show("by country", writes.Select(w => w.Country));
Show("by date", writes.Select(w => w.Date));

void Show(string label, IEnumerable<string> keys)
{
    var load = new int[4];
    foreach (var key in keys) load[Partition(key, load.Length)]++;
    Console.WriteLine($"{label,-11} busiest partition takes {load.Max() / 10.0:0}% of writes");
}

// A stable hash: string.GetHashCode differs between runs.
static int Partition(string key, int count) =>
    (int)(BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(key))) % (uint)count);
```

```text
by user     busiest partition takes 26% of writes
by country  busiest partition takes 100% of writes
by date     busiest partition takes 100% of writes
```

Country has only two values, and here both landed in one partition. A key with many values and even load scales; a country and especially the current date do not. The key cannot be changed in place: data is moved to a new container.

## Request units

A request unit (RU) is an abstract price of an operation. A point read of a 1 KB item costs 1 RU; writes and queries cost more.

| Throughput mode | Billing |
|---|---|
| Provisioned | for assigned RU/s hourly, in steps of 100 |
| Autoscale | throughput follows load within set bounds |
| Serverless | for consumed RUs |

Budget arithmetic (the query price here is chosen for illustration):

```csharp
const int provisioned = 400; // RU per second
var costs = new Dictionary<string, int> { ["point read"] = 1, ["query across partitions"] = 50 };
foreach (var (operation, cost) in costs)
    Console.WriteLine($"{operation}: up to {provisioned / cost} per second, the rest get 429");
```

```text
point read: up to 400 per second, the rest get 429
query across partitions: up to 8 per second, the rest get 429
```

A query without the partition key visits all partitions and grows dearer as data grows. Measure the real cost of a query rather than guessing.

## Consistency levels

| Level (strongest to weakest) | Guarantee in plain words |
|---|---|
| Strong | the latest committed write is read |
| Bounded staleness | lag is bounded by versions or time |
| Session | a client sees its own writes within a session |
| Consistent prefix | writes appear in order without gaps (for transactional batches) |
| Eventual | replicas converge eventually, order not guaranteed |

Reads at Strong and Bounded staleness cost about twice the RUs. Choose the weakest level under which the application still behaves correctly.

> ⚠️ Check: The plain-word guarantees are simplified; see the documentation for the exact wording.

## Transient errors

Cloud databases reconfigure, patch and fail over; a connection sometimes drops. Azure SQL reports it with codes such as `40613` ("database not currently available, retry later") and `40501` ("service busy"). The recommendation: wait 5 seconds first, then grow exponentially, at most 60. A model:

```csharp
var attempt = 0;
var result = await WithRetry(() =>
{
    // The first connections to a paused serverless database fail with 40613.
    if (++attempt < 4) throw new TransientException(40613);
    return Task.FromResult("connected");
});
Console.WriteLine($"{result} on attempt {attempt}");

static async Task<T> WithRetry<T>(Func<Task<T>> action, int maxAttempts = 6)
{
    var delay = TimeSpan.FromSeconds(5);
    for (var i = 1; ; i++)
    {
        try { return await action(); }
        catch (TransientException e) when (i < maxAttempts)
        {
            Console.WriteLine($"error {e.Number}, next try in {delay.TotalSeconds} s");
            await Task.Delay(delay / 1000); // shortened for the demo
            delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 60));
        }
    }
}

sealed class TransientException(int number) : Exception { public int Number => number; }
```

```text
error 40613, next try in 5 s
error 40613, next try in 10 s
error 40613, next try in 20 s
connected on attempt 4
```

The first connection to a paused serverless database gets the same `40613`: auto-pause (by default after 60 idle minutes in General Purpose) saves money, but the first access must be able to retry. In code use what exists: EF Core and SqlClient retry strategies or the [Polly](../../../csharp/libraries/polly/overview.en.md) library.

Retry the whole transaction, not one command of it. If the outcome of a commit is unknown, retrying without idempotency may perform the operation twice.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Consistency](../../../system-design/modules/07-consistency-and-cap/overview.en.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.en.md)

## Sources

- [Cosmos DB consistency levels](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
- [Request units](https://learn.microsoft.com/en-us/azure/cosmos-db/request-units)
- [Partitioning](https://learn.microsoft.com/en-us/azure/cosmos-db/partitioning-overview)
- [Cosmos DB limits](https://learn.microsoft.com/en-us/azure/cosmos-db/concepts-limits)
- [vCore service tiers](https://learn.microsoft.com/en-us/azure/azure-sql/database/service-tiers-sql-database-vcore)
- [Serverless compute](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-overview)
- [Common connection errors](https://learn.microsoft.com/en-us/azure/azure-sql/database/troubleshoot-common-errors-issues)
- [Automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [PostgreSQL flexible server](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/overview)
