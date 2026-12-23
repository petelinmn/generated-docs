---
title: "Consensus and coordination: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 12-consensus-and-coordination
part: 3
tags: [system-design, consensus, raft, leader-election, distributed-lock, fencing-token, logical-clocks]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK), Microsoft.Extensions.TimeProvider.Testing 11.0.1"
status: draft
updated: 2026-12-23
---

# Consensus and coordination: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Replication and partitioning](../06-replication-and-partitioning/basics.en.md), [07 · Consistency and CAP](../07-consistency-and-cap/basics.en.md), [11 · Architecture styles](../11-architecture-styles/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 06](../06-replication-and-partitioning/basics.en.md) replicated data got a leader: one node accepts writes and the others copy them. [Module 07](../07-consistency-and-cap/basics.en.md) showed that during a network partition nodes cannot stay both available and consistent. One question remains: who decides which node is the leader, and how to avoid having two leaders at once? If two nodes both consider themselves leader, the data diverges; if every instance of a service runs a scheduled job, the customer receives three identical emails.

**Consensus** is the way a group of nodes agrees on a single value (for example, "the leader is node 3") even when some nodes or network links fail. The module answers these questions:

1. **Why a majority makes the decision** and how many nodes a cluster needs.
2. **How nodes elect a leader** in the Raft algorithm.
3. **Why a time-limited lock (lease) is unsafe** without an issue number, and how to check it (a fencing token).
4. **How to order events without a shared clock** (Lamport clocks).

After the module you can choose a cluster size, explain why a "leader by timer" without a check on the resource side is dangerous, and decide whether you need your own coordination at all. The next step is [event sourcing and CQRS](../13-event-sourcing-and-cqrs/basics.en.md): building a data model on an event log.

## Preparation

A .NET SDK is required (the track targets .NET 11; the examples were verified on .NET 10). Create a console project and add the package with the controllable clock `FakeTimeProvider`:

```bash
dotnet new console -o consensus
cd consensus
dotnet add package Microsoft.Extensions.TimeProvider.Testing
```

Put the files `Ex01_Election.cs`, `Ex02_Fencing.cs` and `Ex03_LamportClock.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts.

## Majority

An analogy: a residents' meeting where a decision passes if more than half of **all** residents vote for it, not just of those who came. Two different decisions cannot both get more than half: any two "large" groups of people overlap in at least one person, and that person votes once.

This is a **quorum**: the smallest group of nodes sufficient for a decision. For a cluster of `N` nodes the quorum is `N / 2 + 1` (integer division). If the network splits the cluster in two, only the part that holds a majority can decide; the other part cannot elect a leader. That is why two leaders in one term (an election period) are impossible.

| Nodes | Majority | Failures tolerated |
|---|---|---|
| 1 | 1 | 0 |
| 3 | 2 | 1 |
| 4 | 3 | 1 |
| 5 | 3 | 2 |
| 7 | 4 | 3 |

Two conclusions follow from the table. A cluster needs an **odd** number of nodes: a fourth node raises the quorum from two to three but adds no failure tolerance (still one failure). And the more nodes, the more expensive each decision: more participants must answer. That is why consensus clusters usually have 3, 5 or 7 nodes, not dozens. Quorums for reads and writes are covered in the [advanced theory](advanced.en.md#terms).

## Leader election in Raft

**Raft** is a consensus algorithm designed to be understandable. It is used in etcd (which [Kubernetes](../../../kubernetes/modules/02-architecture/overview.en.md) is built on), Consul and many other systems. In Raft a node is in one of three roles:

- **follower**: accepts the leader's instructions;
- **candidate**: asks for votes to become leader;
- **leader**: accepts writes and periodically sends followers a message (heartbeat) saying it is alive.

```mermaid
stateDiagram-v2
    [*] --> Follower
    Follower --> Candidate: no heartbeat for longer than the timeout
    Candidate --> Leader: majority of votes received
    Candidate --> Follower: found a leader with a higher term
    Candidate --> Candidate: votes split, retry
    Leader --> Follower: saw a higher term
```

Time is divided into **terms**: numbered periods, each with at most one leader. If a follower gets no heartbeat for a long time, it increments the term by one, votes for itself and asks the others for votes. Each node votes at most once per term and gives its vote only to a candidate whose log is not behind its own (otherwise a new leader could lose entries that are already committed).

The file `Ex01_Election.cs` implements only the voting rule; it has no network, timers or log replication, so it is not full Raft:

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

`RequestVote` is a node's answer to a request for a vote. It refuses a candidate with a lower term, and on a newer term it resets its previous vote. `StartElection` is the candidate's side: increment the term, vote for itself and count votes. The `reachable` parameter holds the nodes that could be contacted; the majority is counted against the size of the **whole** cluster, not the number of reachable nodes. The beginning of `Program.cs`:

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

Walk-through. A candidate with one reachable neighbor needs three votes of five but has two (its own and the neighbor's), so it loses the election (`False`). With two neighbors it has three votes, the majority is reached, and the winner's term is 1: the node incremented it from zero. The last pair of lines shows the "one vote per term" rule: node 2 gave its vote to candidate 0 and refused a second candidate in the same term. This is why two candidates cannot both win a majority. In real Raft each follower has a randomized waiting timeout so that candidates rarely appear at the same moment ([advanced theory](advanced.en.md#randomized-timeout)).

## Time-limited lock (lease)

Sometimes only one instance should do a piece of work, for example send reminders. An ordinary C# `lock` works only inside one process and is useless on another server. A distributed lock is issued by a coordination service (etcd, ZooKeeper, Redis, a database). So that a crashed owner does not hold the lock forever, the lock gets an expiry: this is a **lease**. After it expires, another client may take the lock.

There is a trap. Client A gets a 10-second lease and then "falls asleep" for 11: a garbage-collection pause, an overloaded server, a network delay. The lease expires, client B acquires it and writes data. Client A wakes up, sure that the lock is still its own, and writes its stale data on top. Checking the expiry just before the write does not help: the pause can happen after the check.

```mermaid
sequenceDiagram
    participant A as Client A
    participant B as Client B
    participant L as Lease service
    participant S as Storage
    A->>L: acquire lease
    L-->>A: token 1
    Note over A: pause (GC, network)
    L-->>L: lease expired
    B->>L: acquire lease
    L-->>B: token 2
    B->>S: write, token 2
    S-->>B: accepted
    A->>S: write, token 1
    S-->>A: rejected: token is lower
```

The solution is a **fencing token**. The lease service issues a number with each lock, and the number grows with every issue. The client attaches the number to every write, and the protected **storage** remembers the highest number seen and rejects writes with a lower one. The check is done on the resource side because only the resource sees all writes and does not depend on the client knowing it lost the lock. The file `Ex02_Fencing.cs`:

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

`LeaseService` takes a `TimeProvider`, so the example can move time by hand. `TryAcquire` returns `null` while the lease is held and otherwise issues a new, higher token. `FencedStorage.TryWrite` rejects a token lower than the one seen. The continuation of `Program.cs`:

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

Walk-through. While A holds the lease, B gets `null`. After the 11-second "pause" the lease has expired, and B gets token 2 and writes successfully. When A "wakes up" and tries to write with token 1, the storage, which has already seen token 2, refuses (`False`), and the value stays "from B". Without the token check A's write would have overwritten B's data. A distributed lock built from a lease alone, without fencing, is suitable only for work that is safe to repeat ([module 05](../05-api-design/basics.en.md), idempotency); protecting data requires the token.

## Logical clocks

Clocks on different servers drift apart, so timestamps cannot reliably tell which event happened first. Usually the full answer is not needed: it is enough that a **cause** comes before its **effect**. **Lamport clocks** provide this with a plain counter in each node:

- a local event or sending a message increments the counter by 1;
- on receiving a message the node sets its counter to `max(own, received) + 1`.

The file `Ex03_LamportClock.cs`:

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

The end of `Program.cs`:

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

Walk-through. Alice sent a message at time 1. Bob's counter is already 5, so receiving gives `max(5, 1) + 1 = 6`: the receive is later than the send although there is no shared clock. Bob's reply gets stamp 7, and Alice, whose counter was 1, jumps to 8 on receipt. If event A caused event B, B has the larger stamp. The converse is false: a larger stamp does not imply a causal link; vector clocks can tell concurrent events apart. More on time and ordering in the [Distributed Systems track](../../../distributed-systems/modules/02-time-and-ordering/overview.en.md).

## When to use

| Situation | What to choose |
|---|---|
| A single leader is needed for a group of instances | a ready service (etcd, ZooKeeper, Consul) or leadership through [Kubernetes](../../../kubernetes/modules/02-architecture/overview.en.md) |
| Store small critical configuration with strong consistency | etcd, ZooKeeper (a Raft/ZAB cluster) |
| Prevent double processing of one task | idempotent handling ([module 05](../05-api-design/basics.en.md)); a lease is an optimization |
| Protect a shared resource from a "sleeping" owner | lease + fencing token on the resource side |
| You want your own consensus implementation | almost never: use a ready library or system |
| Data may diverge and be merged later | not consensus but leaderless replication or CRDTs ([module 07](../07-consistency-and-cap/basics.en.md)) |

| Approach | Strengths | Weaknesses |
|---|---|---|
| Consensus cluster (Raft, ZAB) | one decision for everyone, survives a minority failure | unavailable without a majority, a voting round adds latency |
| Lock in a database (`SELECT ... FOR UPDATE`, advisory lock) | already there, simple | the database becomes a coordination point |
| Lock in Redis | fast | weaker guarantees on failover; [Redis](../../../redis/overview.en.md) |
| Leader by timer without a check | no service needed | two leaders under pauses and clock drift |
| Idempotency instead of a lock | no coordination needed | requires a repeatable operation |

For messaging and broker clusters: [Kafka](../../../kafka/modules/13-internals/overview.en.md) elects the controller and partition leaders with Raft (KRaft).

## Try it yourself

<details>
<summary>1. A cluster of 6 nodes is split into groups of 3 and 3. Can either group elect a leader?</summary>

No. The majority of six is four, and each part has three nodes. So a sixth node adds no tolerance compared with five: a cluster of five split 3 + 2 keeps its leader in the larger part.

</details>

<details>
<summary>2. What happens if the condition <code>token &lt; _highestToken</code> in <code>FencedStorage.TryWrite</code> is replaced with <code>token &lt;= _highestToken</code>?</summary>

A repeated write with the same token would no longer be accepted: even the current owner could not write a second time under one lease. One owner holds a token and must be able to write many times, so "less than" is correct and "less than or equal" is not.

</details>

<details>
<summary>3. What stamp will Bob's clock move to if it is 10 and the message arrived with stamp 3?</summary>

To `max(10, 3) + 1 = 11`. The received stamp is lower, but the counter still grows: receiving is a separate event and must be later than all of Bob's earlier events.

</details>

## Common beginner mistakes

- ❌ `lock` to protect between servers → ✅ it works within one process; use a coordination service.
- ❌ An even number of nodes for extra reliability → ✅ an odd number: the extra node adds no tolerance.
- ❌ A lease without fencing → ✅ the token is issued with the lease and checked on the resource side.
- ❌ Checking the lease expiry right before the write → ✅ a pause is possible after the check; the token protects.
- ❌ A homemade leader election protocol → ✅ a ready system on a proven algorithm.
- ❌ Comparing timestamps from different servers to order events → ✅ logical clocks or a single source of order.

## Summary

- Consensus lets a group of nodes agree on one value as long as a majority is available.
- A majority of `N / 2 + 1` of all nodes decides: two majorities overlap, so two leaders in one term are impossible; an odd node count is cheaper than an even one.
- In Raft the leader is chosen by voting: a candidate increments the term and asks for votes, each node votes once per term and only for a candidate with an up-to-date log.
- A time-limited lease without a fencing token is unsafe: a "sleeping" owner can write over a new one; the storage itself checks the token.
- Lamport logical clocks order cause and effect without clock synchronization.
- Your own consensus is almost never needed: use etcd, ZooKeeper, Consul or platform features.

**Next:** the leader is chosen, but data can be stored not only as the latest state but as a log of events. [Event sourcing and CQRS](../13-event-sourcing-and-cqrs/basics.en.md) build a data model on that idea.

## Related materials

- Next level: [advanced theory](advanced.en.md): quorums, randomized timeout, committing entries
- Before: [11 · Architecture styles](../11-architecture-styles/basics.en.md)
- Next module: [13 · Event sourcing and CQRS](../13-event-sourcing-and-cqrs/basics.en.md)
- Analog: [Distributed Systems · Consensus and Raft](../../../distributed-systems/modules/08-consensus-and-raft/overview.en.md)
- Analog: [Kubernetes · Architecture](../../../kubernetes/modules/02-architecture/overview.en.md) (etcd)

## Sources

- [Raft: In Search of an Understandable Consensus Algorithm](https://raft.github.io/raft.pdf)
- [Kleppmann: How to do distributed locking](https://martin.kleppmann.com/2016/02/08/how-to-do-distributed-locking.html)
- [Lamport: Time, Clocks, and the Ordering of Events in a Distributed System](https://lamport.azurewebsites.net/pubs/time-clocks.pdf)
