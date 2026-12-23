---
title: "Design process and estimation: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 01-design-process
part: 1
tags: [system-design, capacity-estimation, slo, availability, latency, percentiles]
versions: ".NET 11, C# 15 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Design process and estimation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic C# · **Time:** ~2 h

## What this module is about

The task "build a messenger" does not define a system. A messenger for a hundred people is one process and one database. A messenger for ten million users means queues, sharding and several data centres. The numbers make the difference, so design starts not with a diagram but with questions and a calculation.

This module opens the track. It introduces the language all the other modules use: requirements, load, availability, service quality targets. The messenger from this module is the track's running example: the following modules add load balancing, caching, storage and queues to it.

The module answers these questions:

1. **In what order a system is designed** and what belongs in the requirements.
2. **How to estimate load and data volume** "on a napkin" and what conclusions follow.
3. **How service quality is measured and promised**: SLI, SLO, SLA and availability in "nines".

After the module you will be able to calculate requests per second, storage size and peak traffic from a product description, estimate the number of concurrently processed requests and say how much downtime a "three nines" target allows. The next step is [scaling and load balancing](../02-scalability-and-load-balancing/basics.en.md): how to cope with the load the calculation revealed.

## The design order

An analogy: before building a house an architect asks how many people will live there, what the budget is and how many floors there will be, and only then draws. A design without these questions is guesswork.

```mermaid
flowchart LR
    R[1. Requirements] --> E[2. Estimates]
    E --> A[3. API and data model]
    A --> H[4. High-level diagram]
    H --> B[5. Bottlenecks]
    B --> T[6. Trade-offs]
    B -. load has grown .-> E
```

1. **Requirements.** *Functional* ones say what the system does: send a message, read the history. *Non-functional* ones say how well: latency, availability, data volume, security, budget. State explicitly what is *not* in scope: for example, video calls in the messenger.
2. **Estimates.** Requests per second, storage size, traffic. They decide whether one server is enough.
3. **API and data model.** Which operations the client gets and which entities are stored.
4. **High-level diagram.** Client, load balancer, services, storage, queues.
5. **Bottlenecks.** What breaks first as load grows and what to do about it.
6. **Trade-offs.** What was chosen, what was rejected and why. Every choice costs something: faster means more expensive or less consistent.

The steps are not strictly sequential: an estimate may show that a requirement is unrealistic, and you return to step one (the dashed arrow).

## Preparation

A .NET SDK is required. The track's code targets .NET 11; the examples of this module use only features available in .NET 10 as well, and were run on it. Create a console project and place two files from the sections below next to each other: `CapacityEstimator.cs` and `Availability.cs`.

```bash
dotnet new console -o design-process
cd design-process
```

Leave `design-process.csproj` as the command created it (change `TargetFramework` if needed). All the code of the module lives in one namespace, `DesignProcess.Examples`; the `Program.cs` file that runs the calculations is given at the end, in the section on availability. The finished files are in [code/Examples/](code/Examples/), the tests for them in [code/Tests/](code/Tests/); `dotnet test` in the `code/` folder runs them.

## Back-of-the-envelope estimates

A back-of-the-envelope estimate is a quick calculation of orders of magnitude, not an exact forecast. Remember a little: a day has 86,400 seconds (about 10⁵), so **a million requests a day is about 12 requests per second**. Peak load is obtained by multiplying the average by a peak factor: this is an assumption, and it must be said aloud ("the peak is three times the average").

An example for the messenger: 10 million daily active users (DAU), each sends 20 messages; one message takes 500 bytes; there are five times more reads than writes; messages are kept for a year in three copies (replicas are copies of data on different servers for reliability).

The file `CapacityEstimator.cs`:

```csharp
// Example: back-of-the-envelope capacity estimation.
// Module: system-design/01-design-process (basics)
// Tests: dotnet test --filter "FullyQualifiedName~CapacityEstimate"
namespace DesignProcess.Examples;

public sealed record Workload(
    long DailyActiveUsers,
    double WritesPerUserPerDay,
    double ReadsPerWrite,
    int BytesPerWrite,
    double PeakFactor,
    int RetentionDays,
    int ReplicationFactor);

public sealed record Capacity(
    double AverageWriteQps,
    double PeakWriteQps,
    double PeakReadQps,
    long StorageBytes,
    double PeakEgressBytesPerSecond);

public static class CapacityEstimator
{
    private const int SecondsPerDay = 86_400;

    public static Capacity Estimate(Workload w)
    {
        double writesPerDay = w.DailyActiveUsers * w.WritesPerUserPerDay;
        double averageWriteQps = writesPerDay / SecondsPerDay;
        double peakWriteQps = averageWriteQps * w.PeakFactor;
        double peakReadQps = peakWriteQps * w.ReadsPerWrite;

        // Replicas multiply disk usage, not the incoming traffic.
        long storage = (long)(writesPerDay * w.BytesPerWrite * w.RetentionDays * w.ReplicationFactor);

        return new Capacity(averageWriteQps, peakWriteQps, peakReadQps, storage, peakReadQps * w.BytesPerWrite);
    }

    // Little's law: items in the system = arrival rate * time in the system.
    public static double InFlight(double requestsPerSecond, TimeSpan latency) =>
        requestsPerSecond * latency.TotalSeconds;
}
```

The file `Program.cs` for this calculation:

```csharp
using DesignProcess.Examples;

var chat = new Workload(
    DailyActiveUsers: 10_000_000, WritesPerUserPerDay: 20, ReadsPerWrite: 5,
    BytesPerWrite: 500, PeakFactor: 3, RetentionDays: 365, ReplicationFactor: 3);
var c = CapacityEstimator.Estimate(chat);
Console.WriteLine($"average write: {c.AverageWriteQps:F0} /s");
Console.WriteLine($"peak write:    {c.PeakWriteQps:F0} /s");
Console.WriteLine($"peak read:     {c.PeakReadQps:F0} /s");
Console.WriteLine($"storage/year:  {c.StorageBytes / 1e12:F1} TB");
Console.WriteLine($"peak egress:   {c.PeakEgressBytesPerSecond / 1e6:F1} MB/s");
```

Output:

```text
average write: 2315 /s
peak write:    6944 /s
peak read:     34722 /s
storage/year:  109.5 TB
peak egress:   17.4 MB/s
```

Walk-through:

- Messages per day: 10 million × 20 = 200 million; dividing by 86,400 seconds gives 2,315 writes per second on average (`average write`).
- The peak is three times higher: 6,944 writes per second; reads are five times more frequent: 34,722 reads per second. This is the load to design for, not the average.
- Storage: 200 million messages × 500 bytes × 365 days × 3 copies = 109.5 TB. Replicas multiply disk usage but not incoming traffic: the code says so in a comment.
- Peak outgoing traffic of 17.4 MB/s is small by network standards, so the channel will not be the bottleneck.

The conclusions matter more than the digits. 100 TB will not fit on one ordinary database server, so **sharding** (splitting data across several servers, [module 06](../06-replication-and-partitioning/basics.en.md)) will be needed. Reads are five times more frequent than writes, so a cache ([module 03](../03-caching/basics.en.md)) and read replicas make sense. And 7 thousand writes per second is no longer a learning database on a laptop. Every figure leads to a decision, and that is the point of the calculation.

## Little's law

Little's law ties three quantities together: the number of requests simultaneously in the system equals the arrival rate multiplied by the average processing time. The `InFlight` method in `CapacityEstimator.cs` is one line:

```csharp
Console.WriteLine($"in flight:     {CapacityEstimator.InFlight(2000, TimeSpan.FromMilliseconds(200)):F0}");
```

```text
in flight:     400
```

At 2,000 requests per second and a latency of 200 ms, 400 requests are processed at once. The practical use: this is the size of the database connection pool and the number of threads or instances needed to keep queues from forming. If latency doubles (the database slows down), the number of requests "in flight" also doubles at the same load: this is how a small problem turns into pool exhaustion.

## SLI, SLO and SLA

Three abbreviations that are easy to mix up:

| Term | What it is | Example for the messenger |
|---|---|---|
| SLI (service level indicator) | a measured quality indicator | the share of messages delivered within 1 second |
| SLO (service level objective) | the target value of an SLI, an internal goal | 99.9% over 30 days |
| SLA (service level agreement) | a contract with a client with consequences for a breach | compensation if availability falls below 99.5% |

An SLO is usually stricter than the SLA: the team notices a problem while the contract is not yet breached. The difference between 100% and the SLO is called the **error budget**: the share of requests that are *allowed* to fail. While the budget is not exhausted the team ships new features; when it is spent too fast, priority shifts to reliability.

## Availability

Availability is the share of time a service works. It is usually expressed in "nines"; below is the permitted downtime for a 30-day window and for a year:

| Target | Permitted downtime per 30 days | Per 365 days |
|---|---|---|
| 99% ("two nines") | 432 min | 5,256 min |
| 99.9% | 43.2 min | 525.6 min |
| 99.99% | 4.32 min | 52.56 min |
| 99.999% | 0.43 min | 5.26 min |

Each extra nine cuts the permitted downtime tenfold and costs noticeably more: in four minutes a month a person cannot even notice a failure and intervene, so switching must be automatic.

How the availability of a system is composed from parts. If a request needs *all* components (a chain), availabilities multiply: the longer the chain, the worse the result. If *any* replica is enough, the failure probabilities multiply: redundancy raises availability, but only when failures are independent (two replicas in one rack with one power supply fail together).

The file `Availability.cs`:

```csharp
// Example: availability arithmetic.
// Module: system-design/01-design-process (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Availability"
namespace DesignProcess.Examples;

public static class Availability
{
    // All components are required: probabilities multiply.
    public static double Serial(params double[] parts) => parts.Aggregate(1.0, (acc, a) => acc * a);

    // Any one replica is enough. Valid only when failures are independent.
    public static double Parallel(params double[] replicas) =>
        1.0 - replicas.Aggregate(1.0, (acc, a) => acc * (1.0 - a));

    // At least k of n independent replicas must be up (for example, a majority quorum).
    public static double AtLeast(int k, int n, double replica)
    {
        double total = 0, ways = 1; // ways = C(n, i)
        for (int i = 0; i <= n; i++)
        {
            if (i >= k) total += ways * Math.Pow(replica, i) * Math.Pow(1 - replica, n - i);
            ways = ways * (n - i) / (i + 1);
        }
        return total;
    }

    public static TimeSpan AllowedDowntime(double slo, TimeSpan window) =>
        TimeSpan.FromSeconds(window.TotalSeconds * (1.0 - slo));

    // Share of the error budget already spent; above 1.0 the SLO is broken.
    public static double BudgetSpent(double slo, long totalRequests, long failedRequests) =>
        failedRequests / (totalRequests * (1.0 - slo));
}
```

The `AtLeast` method computes "at least k of n are needed" (for example, a majority with a quorum, [module 06](../06-replication-and-partitioning/basics.en.md)); `AllowedDowntime` turns an SLO into minutes, and `BudgetSpent` gives the share of the error budget used. Extend `Program.cs`:

```csharp
Console.WriteLine($"serial 3x99.9: {Availability.Serial(0.999, 0.999, 0.999):P3}");
Console.WriteLine($"parallel 2x99: {Availability.Parallel(0.99, 0.99):P3}");
foreach (var slo in new[] { 0.99, 0.999, 0.9999, 0.99999 })
    Console.WriteLine($"{slo:P3}: {Availability.AllowedDowntime(slo, TimeSpan.FromDays(30)).TotalMinutes:F2} min / 30 d");
Console.WriteLine($"budget spent:  {Availability.BudgetSpent(0.999, 1_000_000, 600):P0}");
Console.WriteLine($"budget spent:  {Availability.BudgetSpent(0.999, 1_000_000, 1500):P0}");
```

```text
serial 3x99.9: 99.700%
parallel 2x99: 99.990%
99.000%: 432.00 min / 30 d
99.900%: 43.20 min / 30 d
99.990%: 4.32 min / 30 d
99.999%: 0.43 min / 30 d
budget spent:  60%
budget spent:  150%
```

Walk-through:

- Three dependencies of 99.9% needed at once give **99.70%**: each dependency "eats" part of the availability, so a microservice chain of ten links at 99.9% gives about 99%.
- Two independent replicas of 99% give **99.99%**: the probability that both fail is 1% × 1% = 0.01%.
- The lines with minutes repeat the table: its figures were computed by the same method.
- Out of a million requests an SLO of 99.9% allows 1,000 failures. Six hundred errors is 60% of the budget; fifteen hundred is 150%: the SLO is broken.

## When to use

Calculations and quality targets are needed at the start of any project, but the depth depends on the task.

| Situation | What to do |
|---|---|
| A new service, load unknown | a back-of-the-envelope estimate with explicit assumptions, then measurement on a prototype |
| Choosing between "one server" and "a cluster" | calculate peak load and data volume; a cluster is justified only if the calculation does not fit on one node |
| A service delivered to a client under a contract | define SLI, SLO and SLA and measure them instead of guessing |
| An internal script or prototype | common sense is enough; SLOs are excessive |
| Load already exists and is measured | take real metrics instead of estimates: the calculation is for where data is missing |

| Approach | When it fits | Drawback |
|---|---|---|
| Back-of-the-envelope estimate | at the idea stage and in interviews, an order of magnitude is needed | accurate to a factor of 2–3 |
| Load test | a prototype exists, real limits are needed | needs a working system and time |
| Production monitoring | the system runs, capacity planning is needed | does not help at the design stage |
| Modelling (queueing theory) | behaviour near the load limit must be understood | needs assumptions about the request flow; see the [advanced theory](advanced.en.md) |

## Try it yourself

<details>
<summary>1. Raise <code>PeakFactor</code> from 3 to 10 in the messenger calculation. What changes in the output and what does not?</summary>

Peak writes and reads grow 3.3 times (to 23,148 and 115,741 per second), and so does peak traffic. The average write rate (2,315 per second) and storage size (109.5 TB) do not change: they do not depend on the peak. The peak sets the capacity reserve, not the data size.

</details>

<details>
<summary>2. Set <code>ReplicationFactor</code> to 1. How does storage change and does the load change?</summary>

Storage shrinks threefold, to 36.5 TB. The load in requests does not change: replicas multiply disk usage, not the clients' incoming traffic (in a real system replication adds internal traffic between servers, but it is not part of this estimate).

</details>

<details>
<summary>3. What availability does a chain of five components of 99.9% give? Check with <code>Availability.Serial</code>.</summary>

About 99.50%: 0.999⁵ ≈ 0.9950. The permitted downtime over 30 days grows from 43 to about 216 minutes: five "three nines" in a row put the whole system below "three nines".

</details>

## Beginner mistakes

- ❌ Drawing a diagram before clarifying requirements → ✅ questions and explicit assumptions first.
- ❌ Counting only the average load → ✅ design for the peak and name the peak factor.
- ❌ Demanding "100% availability" → ✅ choose a target (for example, 99.9%) and calculate what it costs.
- ❌ Adding the availabilities of dependencies instead of multiplying → ✅ in a chain they multiply, and the result is always below the worst link.
- ❌ Treating replicas as independent when they share a rack or a zone → ✅ the parallel redundancy formula holds only for independent failures.
- ❌ Adding components "for growth" → ✅ every component must solve a problem named in the calculation.

## Summary

- Design goes from requirements to estimates, then to the diagram, bottlenecks and trade-offs; an estimate can send you back to the requirements.
- A million requests a day is about 12 per second; design for the peak, not the average.
- The calculation yields decisions: 100 TB means sharding, more reads than writes means a cache and replicas.
- Little's law: requests in flight = arrival rate × processing time; this is how pools and instance counts are estimated.
- An SLI is measured, an SLO is a target, an SLA is promised to a client; the difference between 100% and the SLO is the error budget.
- The availability of a chain multiplies and falls with its length; redundancy helps only if failures are independent.

**Next:** the calculation showed that one server is not enough. How to spread the load across many and what to do about state is in [module 02 · Scaling and load balancing](../02-scalability-and-load-balancing/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — percentiles, tail latency, the error budget
- Next module: [02 · Scaling and load balancing](../02-scalability-and-load-balancing/basics.en.md)
- Analogue: [Observability](../../../observability/overview.en.md) — how to measure SLIs in a running system

## Sources

- [Google SRE Book: Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Google SRE Workbook: Implementing SLOs](https://sre.google/workbook/implementing-slos/)
