---
title: "Consistency and CAP: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 07-consistency-and-cap
part: 2
tags: [consistency, cap, pacelc, isolation, mvcc, write-skew, eventual-consistency]
versions: ".NET 11, C# 15 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Consistency and CAP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Replication and partitioning](../06-replication-and-partitioning/basics.en.md), transactions in general terms · **Time:** ~2 h

## What this module is about

In [module 06](../06-replication-and-partitioning/basics.en.md) a replica of the messenger sometimes returned a stale value. Now the question is wider: two buyers take the last item at the same time; a replica does not yet know about the purchase; the network between nodes broke. What must happen in each case? To decide this and discuss it with colleagues, you need precise words for the guarantees a system gives to readers and writers.

The module answers these questions:

1. **Which consistency models exist** and how they differ: linearizability, causal, session guarantees, eventual.
2. **What the CAP theorem says** and what a system does during a network partition.
3. **Which errors are possible with concurrent transactions** (anomalies) and how the isolation level limits them.

After the module you will be able to name the guarantees a particular operation needs (a purchase and a message feed require different ones), explain why "pick two of three" in CAP is imprecise, and demonstrate a lost update and write skew with an example. The next step is [messaging and events](../08-messaging-and-events/basics.en.md): how services exchange data when "immediate" consistency is unattainable.

## Two different "consistencies"

The word "consistency" means different things in this field, and confusion starts at once:

| Term | What it is about |
|---|---|
| C in ACID | a transaction moves the database from one valid state to another: data rules (constraints) hold |
| C in CAP | **linearizability**: the system behaves as if there were one copy and operations happened one at a time |
| Isolation (I in ACID) | what concurrent transactions see of each other |

Below, C means consistency in the CAP sense (copies do not diverge); isolation is covered separately.

## Consistency models

An analogy: the airport departures board. The strict model is one board that is always current: when a flight is cancelled everyone sees it at once. The weak model is several boards updated in turn: on one a flight is still "on time" while on another it is already "cancelled", and a minute later they converge. The board in the waiting room may lag slightly, but the ticket desk must see exact information.

```mermaid
flowchart LR
    L[Linearizability] --> C[Causal] --> S[Session guarantees] --> E[Eventual]
    L -. stricter, costlier, slower .-> E
```

| Model | Promise |
|---|---|
| Linearizability | after a write completes everyone reads the new value, as if there were one copy |
| Causal | causally related writes are visible in the right order: an answer does not appear before its question |
| Session guarantees | one client sees no contradictions: it does not read its own older value after a newer one |
| Eventual | if there are no new writes, copies will converge someday; no deadline is promised |

The stronger the model, the more coordination between nodes, hence more latency and less availability under failures. That is why consistency is chosen **per operation**: an account balance at debit time needs strict consistency, while a view counter does fine with eventual.

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project:

```bash
dotnet new console -o consistency
cd consistency
```

Place the files `Ex01_Isolation.cs`, `Ex02_Partition.cs` and `Ex03_Sessions.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. Nodes and transactions in the examples are objects in one process, the interleaving of steps is set by the code: this way the anomalies reproduce on every run.

## CAP

The CAP theorem is about nodes that exchange data over a network. Three properties: **C** (consistency, linearizability), **A** (availability: every request to a live node gets a response) and **P** (partition tolerance: the system keeps working when the network splits into parts that cannot see each other). If the network has split the nodes, the system cannot both respond to every request and behave as one copy.

The popular wording "pick two of three" is misleading: network partitions happen on their own, and P cannot be given up. What is actually chosen is the behaviour **during** a partition: refuse part of the requests for the sake of consistency (CP) or respond to everyone while allowing divergence (AP). When the network is intact both consistency and availability are possible; even so there is a choice between latency and consistency (this is what the PACELC theorem adds, [advanced theory](advanced.en.md#pacelc)).

The file `Ex02_Partition.cs` models a cluster of nodes, some of which are cut off:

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

In CP mode a minority node (without a majority of nodes in its group) neither accepts nor returns data, because it cannot be sure of its copy. In AP mode both sides accept writes. This is a simplified model, not a replication protocol. Running the cluster is shown in `Program.cs` after the section on isolation.

## Anomalies of concurrent transactions

A **transaction** is a group of operations executed completely or not at all. When several transactions run in parallel, errors are possible that are called **anomalies**:

| Anomaly | What happens |
|---|---|
| Dirty read | reading someone else's uncommitted data |
| Nonrepeatable read | re-reading the same row gives a different value |
| Phantom read | repeating a query gives a different set of rows |
| Lost update | one change overwrote another |
| Write skew | each transaction checked a rule and wrote its own part, and together they broke it |

The **isolation level** determines which anomalies are allowed. Many databases implement isolation through **MVCC** (multi-version concurrency control): instead of locking, several versions of a row are kept, and each transaction reads a **snapshot** of data as of its start. The file `Ex01_Isolation.cs` is a toy versioned store; the `Snapshot` and `Serializable` levels differ in what is validated at commit.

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

The start of `Program.cs`:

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

Walk-through:

- The reader started its transaction before the write and keeps seeing `5` although the store already holds `4`: the snapshot does not change under its feet (no nonrepeatable read).
- Two buyers read the stock `10` and each wrote `9`. Without protection the second write would overwrite the first, and the stock would be `9` instead of `8` (a lost update). Here the second commit is **rejected** (`False`): the first committer wins, and the second must retry the transaction. The result `stock = 9` is one deduction; the second will be repeated with the correct value.
- Write skew: the rule "at least one operator stays on duty". Each transaction read both rows, saw two people and took its own person off duty: Anna and Boris left at the same time, and **zero** are on duty (`snapshot: (True, True, 0)`). The transactions wrote to different rows, so the write conflict check noticed nothing. At the `Serializable` level the commit also validates what the transaction read: the second is rejected (`False`), and one remains on duty.

The conclusion: "we have transactions" does not mean there are no races: it depends on the isolation level. Critical checks use serializable isolation, atomic operations such as "decrement if above zero", or a version check (like the `ETag` in [module 05](../05-api-design/basics.en.md)).

## CAP and session guarantees in practice

The continuation of `Program.cs`: a network partition in CP and AP clusters.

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

Walk-through:

- CP: nodes 0 and 1 (the majority) keep writing; node 2 in the minority refuses both writes and reads: it does not know whether its copy is current. For a client on that node this is unavailability, but there is no divergence.
- AP: both sides accepted writes (`left` and `right`), and after the connection was restored the values **stayed different**. Restoring the link merged nothing: explicit reconciliation is needed (last write wins, merging, manual resolution, [module 12](../12-consensus-and-coordination/basics.en.md)).

Session guarantees are weaker than linearizability but save from the most unpleasant effects. The file `Ex03_Sessions.cs` implements **monotonic reads**: a client does not go back in time.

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

The end of `Program.cs`:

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

The session remembered version 2; when the next request hit an older replica (version 1), the read was rejected: otherwise the client would see a new value "roll back" to an old one. The application can in that case retry on another replica or on the leader.

## When to use

| Operation | Required guarantee |
|---|---|
| Debiting money, selling the last ticket | linearizability or a serializable transaction |
| "Read your own write" (a profile after saving) | session guarantees |
| A feed, comments | causal: an answer not before its question |
| View counters, recommendations | eventual |
| Reports on yesterday's data | reading from a replica, lag is acceptable |

| System | Typical behaviour |
|---|---|
| A single relational database (PostgreSQL) | strong consistency on the leader; reads from replicas lag |
| Cassandra | tunable: consistency levels per request (the quorums from [module 06](../06-replication-and-partitioning/basics.en.md)) |
| Cache and CDN | eventual: data lives until the TTL expires ([module 03](../03-caching/basics.en.md)) |
| Consensus-based systems (etcd, ZooKeeper) | linearizable writes at the cost of latency ([module 12](../12-consensus-and-coordination/basics.en.md)) |

How transactions and isolation are implemented in a specific DBMS is in the [PostgreSQL transactions module](../../../postgresql/modules/06-transactions/overview.en.md).

## Try it yourself

<details>
<summary>1. In <code>GoOffDuty</code>, let both transactions write the same row (<code>anna</code>) at the <code>Snapshot</code> level. What changes?</summary>

The second commit will be rejected even at `Snapshot`: both transactions wrote one row, and the "first committer wins" rule applies. Write skew appears only when transactions write different rows relying on a shared read.

</details>

<details>
<summary>2. A cluster of 5 nodes, CP mode, the network split into 2 and 3 nodes. Which side keeps working?</summary>

The side with 3 nodes: it has a majority (3 > 5/2). The side with 2 nodes refuses reads and writes. That is why clusters use an odd number of nodes: with 4 nodes a 2+2 split would leave both sides without a majority.

</details>

<details>
<summary>3. Why is "we chose CA" impossible in a distributed system?</summary>

Network partitions are unavoidable (a cable cut, overload, a router fault), so property P is not chosen: it happens. "CA" would mean a system that does not survive a partition, that is, a single node or a cluster that loses either consistency or availability during one: in effect CP or AP.

</details>

## Beginner mistakes

- ❌ "We have transactions, so there are no races" → ✅ it depends on the isolation level: a snapshot allows write skew.
- ❌ "We chose CA" → ✅ partitions happen anyway: choose the behaviour during them.
- ❌ Read, compute and write without protection → ✅ an atomic operation, a version check or a serializable transaction.
- ❌ Treating eventual consistency as "almost instant" → ✅ it promises no deadline; design for minutes and more.
- ❌ Demanding the strongest consistency everywhere → ✅ choose the guarantee per operation: the extra costs latency and availability.
- ❌ Confusing C in ACID and C in CAP → ✅ they are different properties.

## Summary

- Consistency in CAP is linearizability; C in ACID is keeping data rules; isolation is a separate topic.
- Models from strict to weak: linearizability, causal, session guarantees, eventual; stronger costs more.
- During a partition a choice is made: refuse part of the requests (CP) or accept divergence (AP); "pick two of three" is a simplification.
- Concurrent transactions produce anomalies (lost update, write skew); the isolation level determines which are allowed.
- The guarantee is chosen for each operation separately.

**Next:** strict consistency between services is expensive, and more often they talk asynchronously, passing events. How such an exchange works and how not to lose or duplicate a message is in [module 08 · Messaging and events](../08-messaging-and-events/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — PACELC, linearizability, CRDTs
- Before: [06 · Replication and partitioning](../06-replication-and-partitioning/basics.en.md)
- Next module: [08 · Messaging and events](../08-messaging-and-events/basics.en.md)
- Analogue: [Transactions in PostgreSQL](../../../postgresql/modules/06-transactions/overview.en.md)

## Sources

- [PostgreSQL: transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html)
- [Brewer: CAP Twelve Years Later](https://www.infoq.com/articles/cap-twelve-years-later-how-the-rules-have-changed/)
