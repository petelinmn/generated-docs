---
title: "17 · Performance and profiling: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 17 · Performance and profiling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). PGO, profile kinds and techniques.

## Profile-guided optimization

PGO uses a CPU profile from production to inline hot functions more aggressively and devirtualize interface calls.

1. Build and run the service as usual.
2. Collect a representative CPU profile.
3. Save it as `default.pgo` in the `main` package directory and rebuild: `-pgo=auto` is the default.
4. Repeat periodically: the profile may come from an earlier version of the code.

Per the Go documentation, a typical gain is about 2–14% CPU.

> ⚠️ Check: PGO was not run here.

## Profile kinds

| Profile | Shows |
|---|---|
| `cpu` | where CPU time is spent |
| `heap` | live and total allocations |
| `allocs` | the same, defaulting to all allocations |
| `goroutine` | stacks of all goroutines |
| `goroutineleak` | goroutines blocked forever (Go 1.27) |
| `block` | waiting on synchronization |
| `mutex` | mutex contention |
| `threadcreate` | OS thread creation |

## Order of work

1. State the goal: latency, throughput, memory.
2. Measure and find the bottleneck.
3. First remove unneeded work: the algorithm, repeated computation, extra queries.
4. Then allocations: capacities, buffers, reuse.
5. Then contention: critical section size, sharding.
6. Only after that `unsafe`, manual loop unrolling and the like.

Common finds: compiling a regular expression in a loop, `fmt.Sprintf` on a hot path, `string` ↔ `[]byte` conversions, a new HTTP client per request, reading a whole file instead of streaming.

## Interview questions

<details><summary>1. What does `b.Loop` do?</summary>

Drives iterations and keeps the call from being discarded.

→ [basics](basics.en.md#benchmarks)

</details>

<details><summary>2. Why several input sizes?</summary>

Behaviour depends on size.

→ [basics](basics.en.md#benchmarks)

</details>

<details><summary>3. How do `flat` and `cum` differ?</summary>

`cum` includes callees.

→ [basics](basics.en.md#cpu-profile)

</details>

<details><summary>4. Which index to find a leak?</summary>

`inuse_space`.

→ [advanced](advanced.en.md#heap-profile)

</details>

<details><summary>5. May pprof be public?</summary>

No.

→ [advanced](advanced.en.md#profiling-a-running-service)

</details>

<details><summary>6. What does a trace show that a CPU profile does not?</summary>

Waiting and scheduling over time.

→ [advanced](advanced.en.md#execution-tracing)

</details>

<details><summary>7. What does PGO need?</summary>

A CPU profile in `default.pgo`.

→ [expert](expert.en.md#profile-guided-optimization)

</details>

<details><summary>8. Which profile shows mutex contention?</summary>

`mutex`.

→ [expert](expert.en.md#profile-kinds)

</details>

<details><summary>9. What to optimize first?</summary>

Unneeded work and the algorithm.

→ [expert](expert.en.md#order-of-work)

</details>

<details><summary>10. Measure afterwards?</summary>

Yes, otherwise you do not know it helped.

→ [expert](expert.en.md#order-of-work)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [15 · Memory and the garbage collector](../../modules/15-memory-and-gc/overview.en.md)
- [16 · Scheduler and memory model](../../modules/16-scheduler-and-memory-model/overview.en.md)
- [Performance in .NET](../../../csharp/modules/19-performance/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Profiling Go programs](https://go.dev/blog/pprof)
- [Diagnostics](https://go.dev/doc/diagnostics)
- [testing: benchmarks](https://pkg.go.dev/testing#hdr-Benchmarks)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
- [Profile-guided optimization](https://go.dev/doc/pgo)
- [Execution tracer](https://go.dev/blog/execution-traces-2024)
