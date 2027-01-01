---
title: "Go: concurrency"
lang: en
track: go-concurrency
kind: track
doc: overview
slug: go-concurrency
tags: [golang, concurrency, goroutines, channels]
versions: "Go 1.27"
default_level: 4
status: draft
updated: 2026-12-31
---

# Go: concurrency

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about concurrent programs in [Go](../golang/overview.en.md): patterns over goroutines and channels, cancellation, backpressure, the memory model and finding bugs. The first introduction is in modules 09, 10 and 16 of the Go track.

**Prerequisites:** Go: modules 01–05, 09, 10.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is processing the order stream of an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | Go 1.27 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `go mod init learn`, paste the code into `main.go`, `go run .` |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Goroutine lifecycle](modules/01-goroutine-lifecycle/overview.en.md) — start and exit, the owner of a goroutine, panics
- [02 · Channel patterns](modules/02-channel-patterns/overview.en.md) — directions, closing, the `nil` channel, `select`
- [03 · Cancellation and deadlines](modules/03-cancellation/overview.en.md) — `context`, cancellation causes, releasing resources
- [04 · Worker pools and bounded parallelism](modules/04-worker-pools/overview.en.md) — worker pool, semaphore, `errgroup`

### Part 2. Advanced topics

- [05 · Pipelines](modules/05-pipelines/overview.en.md) — stages, fan-out and fan-in, result ordering
- [06 · Backpressure](modules/06-backpressure/overview.en.md) — buffers, overload, load shedding, rate limits
- [07 · Shared state](modules/07-shared-state/overview.en.md) — mutexes, `sync.Once`, `sync.Pool`, `singleflight`
- [08 · Testing concurrent code](modules/08-testing-concurrency/overview.en.md) — `testing/synctest`, the race detector, finding leaks

### Part 3. Expert topics

- [09 · The memory model and atomics](modules/09-memory-model-and-atomics/overview.en.md) — happens-before, `sync/atomic`, lock-free structures
- [10 · Debugging](modules/10-debugging/overview.en.md) — deadlocks, `pprof`, the execution tracer
- [11 · Performance](modules/11-performance/overview.en.md) — lock contention, sharding, false sharing

## Related tracks

- [Go](../golang/overview.en.md)
- [Operating systems](../operating-systems/overview.en.md)

## Sources

- [The Go Memory Model](https://go.dev/ref/mem)
- [Pipelines and cancellation](https://go.dev/blog/pipelines)
