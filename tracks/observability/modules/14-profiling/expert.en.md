---
title: "Continuous profiling: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Continuous profiling: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Sampling against instrumentation

`cProfile` tracks every call: exact counts but a noticeable slowdown. A **sampling** profiler takes stacks periodically: it affects the program little but sees only the frequent.

## Flame graphs

The width of a box is the share of samples where the function was on the stack; the vertical axis is call depth. The horizontal order does not mean time.

## On-CPU and off-CPU

A CPU profile will not show waiting for the network or a lock: if a request is slow and the CPU is idle, look at traces and off-CPU (wall-clock) profiles.

## Reference

| Kind of profile | The question it answers |
|---|---|
| CPU | where computing happens |
| wall-clock | where time passes |
| allocations | where memory is allocated |
| heap | what occupies memory now |
| locks | where locks are waited for |

## Gotchas

### Gotcha 1. Profiling a debug build

Hot spots differ: use the release configuration.

### Gotcha 2. A CPU profile for slow input-output

Waiting is not visible in it.

### Gotcha 3. Micro-optimization without a profile

What takes fractions of a percent gets changed.

## Code review checklist

- [ ] Measure first
- [ ] The profile is taken under a representative load
- [ ] A release build
- [ ] Compare before and after
- [ ] The profiler overhead is acceptable
- [ ] Dumps do not leak secrets outside

## Interview questions

**1. What is a profile?**

<details><summary>Answer</summary>

The distribution of resource use over code.

</details>

**2. Sampling against call tracing?**

<details><summary>Answer</summary>

Cheap stacks against exact counters.

</details>

**3. What does width show on a flame graph?**

<details><summary>Answer</summary>

The share of samples.

</details>

**4. Trick: does more to the left mean earlier?**

<details><summary>Answer</summary>

No.

</details>

**5. How to find a leak?**

<details><summary>Answer</summary>

Compare memory snapshots.

</details>

**6. What is an on-CPU profile?**

<details><summary>Answer</summary>

Only the time the processor works.

</details>

**7. Why is concatenation in a loop expensive?**

<details><summary>Answer</summary>

A new string on every step.

</details>

**8. How do profiles complement traces?**

<details><summary>Answer</summary>

They show the code inside a span.

</details>

**9. Can one profile in production?**

<details><summary>Answer</summary>

Yes, with sampling tools.

</details>

**10. What is a heap dump?**

<details><summary>Answer</summary>

A snapshot of objects in memory.

</details>

## Cheat sheet

```text
measure first; profile a release build under real load
cProfile = exact calls, slow; sampling = cheap, approximate
flame graph width = share of samples
tracemalloc: compare snapshots
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Python: The Python profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [.NET: diagnostics tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/tools-overview)
- [Grafana Pyroscope](https://grafana.com/docs/pyroscope/latest/)
- [OpenTelemetry: Profiles](https://opentelemetry.io/docs/concepts/signals/profiles/)
