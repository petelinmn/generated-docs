---
title: "Design case studies: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 17-design-case-studies
part: 3
tags: [system-design, case-studies, url-shortener, news-feed, notifications, id-generation]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Design case studies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Design process](../01-design-process/basics.en.md), [03 · Caching](../03-caching/basics.en.md), [04 · Data storage](../04-data-storage/basics.en.md), [05 · API design](../05-api-design/basics.en.md) · **Time:** ~3 h

## What this module is about

The earlier modules taught separate techniques: load estimates, balancing, caching, storage, replication, queues, fault tolerance. Knowing the techniques is not enough: you must be able to choose them for a concrete problem and explain the choice. This module shows the full path on a classic problem, a URL shortener: from requirements and estimates to working code. The other classic problems (a news feed, a notification service) are covered in the [advanced theory](advanced.en.md).

The module answers these questions:

1. **In what order to work through a design problem** so that nothing is missed.
2. **How estimates determine the solution** (using the length of a link code as an example).
3. **How to generate short unique identifiers** without a central point of failure.
4. **Which small decisions have large consequences** (redirect code 301 or 302, validating the address).

After the module you can analyze any similar problem using the six-step plan and write a working core of a URL shortener.

## Preparation

A .NET SDK is required (the track targets .NET 11; the examples were verified on .NET 10). Create a console project:

```bash
dotnet new console -o shortener
cd shortener
```

Put the file `Ex01_UrlShortener.cs` from the section below next to `Program.cs`; the ready-made version is in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. No extra packages are needed.

## The analysis plan

An analogy: a construction project. First you find out what the client needs and how many people will use the building, then you draw a blueprint, and only then do you decide what to build the most loaded part from. You cannot start by choosing bricks. Designing a system follows the same order:

| Step | What to get |
|---|---|
| 1. Requirements | functions, constraints, what is **not** in scope |
| 2. Estimates | requests per second (QPS), data volume, read-to-write ratio |
| 3. API and data | operations and keys |
| 4. Architecture | components and the path of a request |
| 5. Deep dive | the hardest part: the one that determines success |
| 6. Failures and growth | what will break and what to do as it grows |

```mermaid
flowchart LR
    R[Requirements] --> E[Estimates]
    E --> A[API and data]
    A --> S[Architecture]
    S --> D[Deep dive]
    D --> F[Failures and growth]
    E -.->|numbers change the decision| D
```

The main principle is **numbers before diagrams**. An estimate tells you whether sharding (splitting data into parts, [module 06](../06-replication-and-partitioning/basics.en.md)) is needed or one database is enough, and whether a cache is needed and how large. The calculations from [module 01](../01-design-process/basics.en.md) are applied at every step.

## A URL shortener

**Requirements.** Given a long address, return a short one (`POST /links`); given the short one, redirect to the long one (`GET /{code}`). There are far more reads than writes. Out of scope: click analytics, user accounts, custom aliases (these are added after the core).

**Estimates (assumptions).** Suppose 1000 new links are created per second. A code of seven characters of the base62 alphabet (digits, lowercase and uppercase Latin letters: 10 + 26 + 26 = 62 symbols) gives 62⁷ variants. This is an important number: it determines how many years the codes last and whether a greater length is needed. Let the read-to-write ratio be 100 : 1: 100,000 redirects per second, so reads must be served by a cache ([module 03](../03-caching/basics.en.md)).

**API and data.** The operations are `POST /links` and `GET /{code}`. The data is a "code → address" pair (plus owner and lifetime). This is key-only access without complex queries, so both a key-value store and an ordinary table with a primary key fit ([module 04](../04-data-storage/basics.en.md)).

**Architecture.** The client contacts web servers behind a load balancer; a server first looks in the cache and on a miss in the database; creating a link writes to the database. Servers hold no state ([module 02](../02-scalability-and-load-balancing/basics.en.md)).

```mermaid
flowchart LR
    C[Client] --> LB[Load balancer]
    LB --> W1[Server]
    LB --> W2[Server]
    W1 & W2 --> K[(Cache)]
    K -. miss .-> DB[(Database: code → address)]
    W1 & W2 -->|create| ID[Code generator]
    ID --> DB
```

**Deep dive: where the codes come from.** This is the hardest part: a code must be short, unique and generated on many servers without contacting a center for each link. The file `Ex01_UrlShortener.cs` has two building blocks:

```csharp
// Example: short codes for a URL shortener: base62 and a time-based id generator.
// Module: system-design/17-design-case-studies (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~UrlShortener"
namespace CaseStudies.Examples;

public static class Base62
{
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    public static string Encode(long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Span<char> buffer = stackalloc char[11]; // enough for long.MaxValue
        int i = buffer.Length;
        do
        {
            buffer[--i] = Alphabet[(int)(value % 62)];
            value /= 62;
        }
        while (value > 0);
        return new string(buffer[i..]);
    }
}

// 41 bits of milliseconds, 10 bits of node, 12 bits of sequence.
public sealed class IdGenerator(int node, TimeProvider clock)
{
    private static readonly long Epoch = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
    private readonly Lock _gate = new();
    private long _lastMs = -1;
    private int _sequence;

    private readonly int _node = node is >= 0 and < 1024 ? node : throw new ArgumentOutOfRangeException(nameof(node));

    public long Next()
    {
        lock (_gate)
        {
            long ms = clock.GetUtcNow().ToUnixTimeMilliseconds() - Epoch;
            // Refusing is safer than issuing an id that may already exist.
            if (ms < _lastMs) throw new InvalidOperationException("The clock moved backwards.");

            _sequence = ms == _lastMs ? _sequence + 1 : 0;
            if (_sequence > 4095) throw new InvalidOperationException("Sequence exhausted for this millisecond.");
            _lastMs = ms;

            return (ms << 22) | ((long)_node << 12) | (uint)_sequence;
        }
    }
}
```

`Base62.Encode` converts a number into a string in a base-62 numeral system: a large number becomes a short string. `IdGenerator` assembles a number from three parts: time in milliseconds (41 bits), a node number (10 bits) and a sequence number within the millisecond (12 bits). Two servers with different node numbers never issue the same number, and numbers grow with time, so generators do not need to coordinate. The generator takes a `TimeProvider`: in the example time is moved by hand. The beginning of `Program.cs`:

```csharp
using CaseStudies.Examples;

// 1. Estimates: how long do seven base62 characters last at 1000 new links per second?
double space = Math.Pow(62, 7);
double years = space / 1000 / 3600 / 24 / 365;
Console.WriteLine($"62^7 = {space:N0}, enough for {years:F0} years at 1000 links/s");

// 2. Base62: numbers become short strings.
foreach (long n in new long[] { 0, 61, 62, 125, 3_844, 1_000_000_000_000 })
    Console.WriteLine($"{n,16} -> {Base62.Encode(n)}");
Console.WriteLine($"long.MaxValue -> {Base62.Encode(long.MaxValue)} ({Base62.Encode(long.MaxValue).Length} chars)");
```

```text
62^7 = 3,521,614,606,208, enough for 112 years at 1000 links/s
               0 -> 0
              61 -> z
              62 -> 10
             125 -> 21
            3844 -> 100
   1000000000000 -> HbXm5a4
long.MaxValue -> AzL8n0Y58m7 (11 chars)
```

Walk-through. 62⁷ is about 3.5 trillion variants; at 1000 new links per second they last 112 years, so seven characters are enough with a large margin. Next comes the base-62 conversion: 61 is the last "digit" `z`, 62 is written `10` (one 62 and zero units), and 3844 = 62² is `100`. A trillion (`10¹²`) fits in seven characters. The maximum `long` takes 11 characters, which is how much space is needed in the worst case. The next part shows the identifier generator. The class `ManualClock` (a clock moved by hand so the output does not depend on real time) is defined at the end of `Program.cs`, in its last part:

```csharp
// 3. A distributed id: time + node + sequence, no coordination.
var clock = new ManualClock(new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero));
var nodeA = new IdGenerator(node: 1, clock);
var nodeB = new IdGenerator(node: 2, clock);
long a1 = nodeA.Next(), a2 = nodeA.Next(), b1 = nodeB.Next();
Console.WriteLine($"same millisecond: {a1}, {a2}, {b1} - all different: {new HashSet<long> { a1, a2, b1 }.Count == 3}");
clock.Now = clock.Now.AddMilliseconds(1);
long a3 = nodeA.Next();
Console.WriteLine($"next millisecond is larger: {a3 > a2}, code {Base62.Encode(a3)} ({Base62.Encode(a3).Length} chars)");
clock.Now = clock.Now.AddMilliseconds(-5);
try { nodeA.Next(); } catch (InvalidOperationException ex) { Console.WriteLine($"clock back: {ex.Message}"); }
```

Output:

```text
same millisecond: 54901761638404096, 54901761638404097, 54901761638408192 - all different: True
next millisecond is larger: True, code 43RwIhTJ0i (10 chars)
clock back: The clock moved backwards.
```

Walk-through. In the same millisecond node A issued two identifiers that differ in the sequence number (…096 and …097), and node B a third that differs in the node number (…192): all three are different without any coordination. In the next millisecond the number is larger. The code of such a number takes **10 characters**, not 7: an identifier made of "time + node + sequence" is longer than seven characters, and this is the price of no coordination. If seven characters are required, codes are issued from a database counter in ranges or the numbers are shuffled ([advanced theory](advanced.en.md#generating-identifiers)). Finally, when the clock jumped back, the generator refuses to issue an identifier: an error is safer than a number that may have been issued before.

Now the core of the shortener: creating a link and redirecting. The store in the example is an in-memory dictionary instead of a database and cache. The end of `Program.cs`:

```csharp
// 4. The shortener itself: create and redirect.
var store = new Dictionary<string, string>();
string Create(string url, IdGenerator generator)
{
    if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) || uri.Scheme is not ("http" or "https"))
        throw new ArgumentException("Only http and https addresses are accepted.");
    string code = Base62.Encode(generator.Next());
    store[code] = url;
    return code;
}
(int Status, string? Location) Redirect(string code) =>
    store.TryGetValue(code, out string? target) ? (302, target) : (404, null);

clock.Now = clock.Now.AddMilliseconds(10);
string code1 = Create("https://example.com/articles/very/long/path?utm=1", nodeA);
Console.WriteLine($"POST /links -> {code1}");
Console.WriteLine($"GET /{code1} -> {Redirect(code1)}");
Console.WriteLine($"GET /missing -> {Redirect("missing")}");
try { Create("javascript:alert(1)", nodeA); } catch (ArgumentException ex) { Console.WriteLine($"rejected: {ex.Message}"); }

// A clock that is moved by hand, so the output does not depend on the real time.
sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
```

```text
POST /links -> 43RwIitIf2
GET /43RwIitIf2 -> (302, https://example.com/articles/very/long/path?utm=1)
GET /missing -> (404, )
rejected: Only http and https addresses are accepted.
```

Walk-through. Creation returned the code `43RwIitIf2`; following it gives status 302 and the address in `Location`, while a non-existent code gives 404. The address `javascript:alert(1)` is rejected: the shortener accepts only `http` and `https`, otherwise it is used to slip in dangerous links.

## 301 or 302

A redirect can use two codes:

| Code | Meaning | Consequence |
|---|---|---|
| 301 | permanent move, browsers may cache | fewer requests to the service, but clicks may not reach it |
| 302 | temporary, usually not cached | the service sees clicks, the address is easier to change |

If analytics and the ability to change or disable a link are needed, choose 302; if offloading the service matters more and links never change, 301 fits. This is an example of a small decision with a large consequence: it determines whether the service sees clicks. The clicks themselves are counted not synchronously in the request but by an event into a queue ([module 08](../08-messaging-and-events/basics.en.md)): a redirect must not wait for statistics to be written.

## When to use

| Situation | What to take |
|---|---|
| Short unique identifiers are needed on many servers | time + node + sequence (Snowflake-like) or ranges from a database |
| Exactly 7 characters and a compact space are needed | a database counter with ranges, encoded in base62 |
| Neighboring links must not be guessable | a random string with a uniqueness check |
| Links never change, load matters | 301 and an edge cache |
| Clicks and disabling links are needed | 302 and an event into a queue |

| Way to get a code | Strength | Weakness |
|---|---|---|
| Database counter | simple, short | a central point, predictable codes |
| Ranges for instances | few database calls | gaps, predictability |
| Time + node + sequence | no coordination | longer, depends on clocks |
| Random string | unpredictable | needs a uniqueness check |
| Hash of the address | the same address gives one code | collisions, long hashes |

Analogues: in [Redis](../../../redis/overview.en.md) counters and keys with a lifetime suit the cache and temporary links; in [PostgreSQL](../../../postgresql/overview.en.md) sequences give a counter for ranges.

## Try it yourself

<details>
<summary>1. For how many years do seven characters last if 10,000 links are created per second?</summary>

Ten times fewer: about 11 years (3.5 · 10¹² / 10⁴ s ≈ 11 years). If the load grows by an order of magnitude you need to move to eight characters (62⁸ ≈ 2.2 · 10¹⁴) or assume old links are deleted.

</details>

<details>
<summary>2. What happens if two servers are mistakenly given the same node number?</summary>

In the same millisecond both generate identical numbers (the same time, node and sequence), and duplicate codes appear: one link overwrites another. The node number must be unique and assigned at start (for example from configuration or from a coordination service, [module 12](../12-consensus-and-coordination/basics.en.md)).

</details>

<details>
<summary>3. Why does <code>IdGenerator</code> throw when the clock moves back instead of continuing from the last value?</summary>

If the clock rolled back (for example after NTP synchronization), the same period may already have been used, and issuing a number would create a duplicate. Stopping is visible to the operator and safe. The protection works only within the life of the process: after a restart with a lagging clock the generator will not notice.

</details>

## Common beginner mistakes

- ❌ Drawing sharding right away → ✅ numbers first: would one database and a cache be enough.
- ❌ Truncating an address hash and ignoring collisions → ✅ check the uniqueness of the code.
- ❌ Accepting any address → ✅ check the scheme (`http`, `https`) and defend against abuse.
- ❌ Counting clicks synchronously in the redirect request → ✅ send an event to a queue.
- ❌ A central counter for every link → ✅ ranges or an identifier of "time + node + sequence".
- ❌ Choosing 301 and then looking for where the clicks went → ✅ decide whether analytics is needed before choosing the code.

## Summary

- A design problem is analyzed by a plan: requirements, estimates, API and data, architecture, deep dive, failures and growth.
- Numbers come before diagrams: the estimate 62⁷ shows that seven characters last for centuries.
- Unique identifiers without coordination are obtained as "time + node + sequence"; the code of such a number is longer, and a clock moving backwards must be handled explicitly.
- Small decisions (301 versus 302, validating the address scheme) determine analytics and security.
- Reads are served by a cache, clicks are counted asynchronously.

**Next:** the news feed, the notification service and other classic problems are covered in the [advanced theory](advanced.en.md), and the [quiz](quiz.en.md) and exercises help consolidate what has been learned.

## Related materials

- Next level: [advanced theory](advanced.en.md): identifier generation, news feed, notifications
- Before: [16 · Multi-region and DR](../16-multi-region-and-dr/basics.en.md)
- Analog: [Design process](../01-design-process/overview.en.md)
- Analog: [Caching](../03-caching/overview.en.md)

## Sources

- [RFC 9110: redirection status codes](https://www.rfc-editor.org/rfc/rfc9110)
