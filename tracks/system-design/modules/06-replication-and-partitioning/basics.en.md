---
title: "Replication and partitioning: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 06-replication-and-partitioning
part: 2
tags: [replication, partitioning, sharding, quorum, replication-lag, hash-partitioning]
versions: ".NET 11, C# 15 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Replication and partitioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Data storage](../04-data-storage/basics.en.md), [05 · API design](../05-api-design/basics.en.md), transactions in general terms · **Time:** ~2 h

## What this module is about

In [module 01](../01-design-process/basics.en.md) the calculation for the messenger gave about 7 thousand writes per second and 100 terabytes of data per year. A single database on a single server faces two problems: that server will fail someday, and the data will someday stop fitting on it. Failure is answered by **replication**: keeping copies of data on several servers. Volume is answered by **partitioning**: splitting data into parts that live on different servers.

The module answers these questions:

1. **How leader-based replication works** and why a replica may return an old value (replication lag).
2. **What a quorum is** and when reads are guaranteed to see the latest write.
3. **How to split data**: by range or by hash, and what happens when a server is added.

After the module you will be able to choose a replication scheme, explain where a "lost" save comes from, choose a partition key and estimate how much data moves when a node is added. The next step is [consistency and CAP](../07-consistency-and-cap/basics.en.md): which guarantees can be given to clients under such an architecture.

## Leader and replicas

An analogy: the main ledger and its copies in branches. Entries are made only in the main one; the copies are reconciled with it in order. If the main ledger burns, one of the copies is declared the main one. You can read from any copy, but a copy that has just been rewritten does not yet contain the latest entry.

```mermaid
flowchart LR
    C[Client] -->|write| L[(Leader)]
    L -->|change log| F1[(Replica 1)]
    L -->|change log| F2[(Replica 2)]
    C -.->|read| F1
    C -.->|read| F2
```

A write is accepted by the **leader** (also called primary or master): it applies it and appends it to the **change log**. **Replicas** (followers) receive the log and apply the entries in order. Reads can be served by replicas, which relieves the leader: useful when there are far more reads than writes, as in the module 01 calculation.

| Scheme | Who accepts writes | Feature |
|---|---|---|
| One leader | one node | no write conflicts, but a **failover** (choosing a new leader on failure) is needed |
| Several leaders | several nodes | writes happen near the user, but conflicts arise |
| Leaderless | the client writes to several replicas at once | quorums and repair of copies |

Replication can be **synchronous** (the leader confirms a write only when a replica has stored it: more reliable but slower and dependent on the replica) or **asynchronous** (the leader confirms at once and replicas catch up: fast, but if the leader fails the latest writes may be lost). It is most often asynchronous, and the caveats are covered in the [advanced theory](advanced.en.md#synchronous-and-asynchronous-replication).

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project:

```bash
dotnet new console -o replication
cd replication
```

Place the files `Ex01_ReplicationLag.cs`, `Ex02_Quorum.cs`, `Ex03_Partitioning.cs` and `Ex07_Rebalancing.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. The nodes in the examples are objects in one process: this way lag and failures are set explicitly and the output repeats on every run.

## Replica lag

The file `Ex01_ReplicationLag.cs` models a leader with a log and a replica that applies the log when `Replicate` is called:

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

The lag (replication lag) is here under the caller's control: until `Replicate` is called, the replica knows nothing about new writes. In a real system `Replicate` is a network exchange and takes time. The start of `Program.cs`:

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

Walk-through:

- After the write the leader already knows `Anna`, while the replica returns `null`: the log has not arrived yet. A user saved a profile, refreshed the page, the request went to a replica, and they see the old state.
- After `Replicate` the replica caught up with the leader.
- The second write (`Boris`) did not arrive again, and an "ordinary" read from the replica returned the stale `Anna`.
- `ReadYourWrites` solves the problem for the author of the write: the client remembers the log position of its latest write and brings it with the read request. If the replica has reached that position, the answer is taken from it, otherwise from the leader. The author always sees their changes, while other users keep reading from replicas.

This delay is not a bug but the price of asynchronous replication; which guarantees can be given to users is covered in the next module.

## Quorums

In a leaderless scheme the client writes to several replicas at once and reads from several. Let there be **N** replicas, a write is successful after **W** of them respond, and **R** replicas are read. If **W + R > N**, any set of replicas read overlaps any set written: among those read there is at least one with the latest value, and it can be recognised by version number.

The file `Ex02_Quorum.cs`:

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

The continuation of `Program.cs`:

```csharp
// 3. Quorums: do read and write sets overlap?
Console.WriteLine($"N=3 W=2 R=2 overlap: {Quorum.Overlaps(3, 2, 2)}, tolerated failures: {Quorum.ToleratedFailures(3, 2, 2)}");
Console.WriteLine($"N=3 W=1 R=1 overlap: {Quorum.Overlaps(3, 1, 1)}");
```

```text
N=3 W=2 R=2 overlap: True, tolerated failures: 1
N=3 W=1 R=1 overlap: False
```

With three replicas and `W=R=2` a read always overlaps a write, and the system survives the failure of one replica. With `W=R=1` it is faster, but a read may hit a replica without the latest write. Details are in the [advanced theory](advanced.en.md#quorums).

## Partitioning

Replication copies *all* the data to every node, so it does not reduce volume. When data does not fit on one server, it is split into **partitions** (shards): each has its own subset, and each partition is itself replicated.

| Kind | What it splits |
|---|---|
| Horizontal (sharding) | rows: one schema, each shard has its own subset of rows |
| Vertical | fields of one entity by usage pattern (frequent apart from rare) |
| Functional | data by business area: users in one database, orders in another |

How is the partition for a key determined? Two main ways. **By range**: each partition has its own band of key values. **By hash**: a hash function turns a key into a number, and the remainder of division by the partition count picks the partition.

The file `Ex03_Partitioning.cs`:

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

`ByHash` uses the stable SHA-256 hash: the standard `string.GetHashCode()` in .NET is random per process run, and two servers would put the same key into different partitions. The continuation of `Program.cs`:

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

Walk-through: a thousand new records with growing keys 3000–3999 with range bounds 1000, 2000, 3000 all landed in the last partition: the others idle while one is overloaded (a **hot partition**). The hash spread the same keys almost evenly. The price of hashing: a "from – to" query no longer touches one partition, it must be sent to all of them. Ranges are convenient for interval queries but bad for keys that grow over time.

## Adding a node

When data grows, a server is added. If the partition is chosen as `hash % node_count`, then when the node count changes almost all keys change place. The file `Ex07_Rebalancing.cs` shows an alternative: **many logical partitions** on few nodes. A key belongs to its logical partition forever, and when a node is added whole partitions move, and only the needed number.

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

The end of `Program.cs`:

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

Going from 4 to 5 nodes, "hash modulo" moved 81% of keys, while the scheme with 1024 logical partitions moved about 20% (204 of 1024): exactly enough for the new node to get a fifth. Redis Cluster (16,384 hash slots distributed among nodes) and OpenSearch (primary shards move between nodes) are built this way; the consistent hashing from [module 02](../02-scalability-and-load-balancing/advanced.en.md#consistent-hashing) solves the same task in a different way.

## When to use

| Situation | What to apply |
|---|---|
| Many reads, data fits on a node | read replicas |
| Availability on node failure is needed | replication and automatic failover |
| Data or write load does not fit on a node | partitioning (sharding) |
| Queries go by a time range | range partitions, but with protection against a hot last partition |
| Keys are user identifiers | hash partitions |
| Protection from deletion or corruption of data is needed | backups: a replica does not replace them |

| Criterion | Replication | Partitioning |
|---|---|---|
| What it solves | fault tolerance, reads | data volume, writes |
| Volume per node | full | a part |
| Complicates | read consistency | queries across partition boundaries, transactions |
| Start with | at once, almost always | when the calculation showed one node is not enough |

Examples in other technologies: replication and partitioning in [PostgreSQL](../../../postgresql/modules/11-replication/overview.en.md) and [Kafka](../../../kafka/modules/07-replication-and-availability/overview.en.md) follow the same principles.

## Try it yourself

<details>
<summary>1. Call <code>follower.Replicate(1)</code> with two entries in the log and read the value. What does the replica return?</summary>

`Replicate(1)` applies only one entry of the log, so the replica shows the state after the first write and `AppliedPosition` equals 1. The `maxEntries` parameter models a replica that applies the log more slowly than the leader writes it.

</details>

<details>
<summary>2. With <code>N=5</code>, which <code>W</code> and <code>R</code> guarantee overlap, and how many failures does the pair <code>W=3, R=3</code> tolerate?</summary>

The condition is `W + R > 5`: for example `3+3`. `ToleratedFailures(5, 3, 3)` equals `5 − 3 = 2`: the system keeps reading and writing with two unavailable replicas.

</details>

<details>
<summary>3. Why is "country" a bad partition key for a users table?</summary>

There are few values (about two hundred) and the distribution is uneven: one country may hold 30% of the rows, its partition becomes hot, and you cannot get more partitions than values. A key must have many distinct values and be used evenly (high cardinality): a user identifier is better.

</details>

## Beginner mistakes

- ❌ Treating a replica as a backup → ✅ both are needed: a replica repeats an accidental deletion too.
- ❌ Reading from a replica right after your own write → ✅ account for lag: read from the leader or by position (`read-your-writes`).
- ❌ A partition key with few values (country, status) → ✅ high cardinality.
- ❌ Choosing the partition as `hash % N` with a changing node count → ✅ many logical partitions or consistent hashing.
- ❌ Using `string.GetHashCode()` for routing → ✅ a stable hash, the same in all processes.
- ❌ Sharding "for the future" → ✅ estimate load and volume first ([module 01](../01-design-process/basics.en.md)): sharding complicates everything else.

## Summary

- Replication gives fault tolerance and scales reads; partitioning splits data and scales writes and volume.
- The leader accepts writes, replicas catch up by the log; until they do, a replica returns a stale value.
- Reading one's own write is ensured by routing by log position.
- With `W + R > N` the read and write quorums overlap.
- A range suits interval queries but creates a hot partition for growing keys; a hash evens out the load but breaks range queries.
- Many logical partitions let nodes be added while moving only the necessary share of data.

**Next:** a replica returning an old value is a special case of a general question: which guarantees does a reader get in a distributed system, and at what price. That is the topic of [module 07 · Consistency and CAP](../07-consistency-and-cap/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — synchronous replication, quorums, hot keys, rebalancing
- Before: [05 · API design](../05-api-design/basics.en.md)
- Next module: [07 · Consistency and CAP](../07-consistency-and-cap/basics.en.md)
- Analogue: [Replication in Kafka](../../../kafka/modules/07-replication-and-availability/overview.en.md), [Replication in PostgreSQL](../../../postgresql/modules/11-replication/overview.en.md)

## Sources

- [Azure: data partitioning](https://learn.microsoft.com/azure/architecture/best-practices/data-partitioning)
- [PostgreSQL: table partitioning](https://www.postgresql.org/docs/current/ddl-partitioning.html)
