---
title: "Glossary: Go: concurrency"
lang: en
track: go-concurrency
kind: track
doc: glossary
slug: go-concurrency
tags: [go-concurrency, glossary]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Glossary: Go: concurrency

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Goroutine

<!-- match: goroutine, goroutines -->

A function that the Go runtime executes at the same time as others; costs about 2 KB of memory. [More](modules/01-goroutine-lifecycle/basics.en.md)

## WaitGroup

<!-- match: `WaitGroup`, `sync.WaitGroup` -->

A counter of unfinished goroutines whose zero can be waited for. [More](modules/01-goroutine-lifecycle/basics.en.md)

## Goroutine leak

<!-- match: goroutine leak, leak, leaks -->

A goroutine that never finishes and holds memory. [More](modules/01-goroutine-lifecycle/basics.en.md)

## Panic

<!-- match: panic, panics, `panic` -->

An abnormal termination; without `recover` in the same goroutine it stops the whole process. [More](modules/01-goroutine-lifecycle/advanced.en.md)

## Structured concurrency

<!-- match: structured concurrency -->

The rule by which goroutines do not outlive the function that started them. [More](modules/01-goroutine-lifecycle/expert.en.md)

## Channel

<!-- match: channel, channels, `chan` -->

A means of passing values between goroutines with waiting for each other. [More](modules/02-channel-patterns/basics.en.md)

## Channel buffer

<!-- match: buffer -->

Room for values that are sent but not read yet. [More](modules/02-channel-patterns/basics.en.md)

## select

<!-- match: `select` -->

Waiting for the first ready operation of several channels. [More](modules/02-channel-patterns/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

All participants wait for each other, and nobody can go on. [More](modules/02-channel-patterns/basics.en.md)

## Context

<!-- match: context, contexts, `context.Context` -->

A deadline and a cancellation signal passed along a chain of calls. [More](modules/03-cancellation/basics.en.md)

## Cancellation cause

<!-- match: `context.Cause`, `Cause` -->

An error that explains who cancelled the context and why. [More](modules/03-cancellation/advanced.en.md)

## Time budget

<!-- match: time budget -->

The common time for an answer shared by nested calls. [More](modules/03-cancellation/advanced.en.md)

## Worker pool

<!-- match: worker pool, worker pools, pool of workers -->

A fixed number of goroutines that take tasks from a common channel. [More](modules/04-worker-pools/basics.en.md)

## Semaphore

<!-- match: semaphore, semaphores -->

A counter of free places: it lets in at most N participants at once. [More](modules/04-worker-pools/basics.en.md)

## errgroup

<!-- match: `errgroup`, `errgroup.Group`, `errgroup.WithContext` -->

A group of goroutines with waiting, the first error, cancellation and a limit. [More](modules/04-worker-pools/basics.en.md)

## Little's law

<!-- match: Little's law -->

The number of tasks in progress equals the flow of tasks multiplied by the processing time. [More](modules/04-worker-pools/advanced.en.md)

## Pipeline

<!-- match: pipeline, pipelines -->

Processing stages joined by channels and working at the same time. [More](modules/05-pipelines/basics.en.md)

## Fan-out

<!-- match: fan-out -->

Several goroutines read one channel and share the work. [More](modules/05-pipelines/basics.en.md)

## Fan-in

<!-- match: fan-in -->

Joining several channels into one. [More](modules/05-pipelines/basics.en.md)

## Throughput

<!-- match: throughput -->

The number of elements a system processes per unit of time. [More](modules/05-pipelines/expert.en.md)

## Backpressure

<!-- match: backpressure -->

Passing information about an overload from the consumer to the source. [More](modules/06-backpressure/basics.en.md)

## Load shedding

<!-- match: load shedding -->

An immediate refusal of some requests so that the others are served normally. [More](modules/06-backpressure/basics.en.md)

## Token bucket

<!-- match: token bucket -->

A rate limiter: tokens are added at a constant speed, a request spends a token. [More](modules/06-backpressure/advanced.en.md)

## Data race

<!-- match: data race, data races, race condition -->

A simultaneous unordered access to memory where at least one participant writes. [More](modules/07-shared-state/basics.en.md)

## Mutex

<!-- match: mutex, mutexes, `sync.Mutex` -->

A lock: one participant uses the data, the others wait. [More](modules/07-shared-state/basics.en.md)

## Cache stampede

<!-- match: cache stampede -->

Many equal requests to a database when a cache record has expired. [More](modules/07-shared-state/advanced.en.md)

## singleflight

<!-- match: `singleflight`, `singleflight.Group` -->

Runs a function once for equal simultaneous requests and gives the result to all. [More](modules/07-shared-state/advanced.en.md)

## synctest bubble

<!-- match: bubble, `synctest.Test`, `synctest` -->

An isolated group of goroutines with a fake clock: time moves when everyone waits. [More](modules/08-testing-concurrency/basics.en.md)

## Race detector

<!-- match: race detector, `-race` -->

A build mode that finds unordered access to memory at run time. [More](modules/08-testing-concurrency/basics.en.md)

## Durable blocking

<!-- match: durably blocked -->

Waiting that only a goroutine of the same bubble can interrupt. [More](modules/08-testing-concurrency/expert.en.md)

## Memory model

<!-- match: memory model -->

The rules by which a write of one goroutine is visible to another. [More](modules/09-memory-model-and-atomics/basics.en.md)

## Happens before

<!-- match: happens before, happens-before -->

An order relation: everything written before is guaranteed to be visible. [More](modules/09-memory-model-and-atomics/basics.en.md)

## Atomic operation

<!-- match: atomic operation, atomic operations, `sync/atomic` -->

An indivisible action on one value in memory. [More](modules/09-memory-model-and-atomics/basics.en.md)

## Compare-and-swap

<!-- match: compare-and-swap, `CompareAndSwap` -->

Writing a new value only if the former one has not changed. [More](modules/09-memory-model-and-atomics/advanced.en.md)

## ABA problem

<!-- match: ABA problem -->

The value returned to the former one, and the comparison does not notice that it was changed. [More](modules/09-memory-model-and-atomics/expert.en.md)

## Leak profile

<!-- match: leak profile, `goroutineleak` -->

A list of goroutines waiting for what nobody can reach any more. [More](modules/10-debugging/basics.en.md)

## Execution trace

<!-- match: execution trace, execution tracing -->

A record of the sequence of events: the start, waiting and waking of goroutines. [More](modules/10-debugging/advanced.en.md)

## Flight recorder

<!-- match: flight recorder, `FlightRecorder` -->

A buffer with the last seconds of a trace saved after an event. [More](modules/10-debugging/advanced.en.md)

## Lock contention

<!-- match: contention -->

Time lost when several goroutines want the same lock or memory. [More](modules/11-performance/basics.en.md)

## Cache line

<!-- match: cache line, cache lines -->

64 bytes of memory that a processor exchanges as a whole. [More](modules/11-performance/basics.en.md)

## False sharing

<!-- match: false sharing -->

Independent data in one cache line prevents cores from working in parallel. [More](modules/11-performance/expert.en.md)

## Amdahl's law

<!-- match: Amdahl's law -->

The serial share of work limits the speedup with any number of cores. [More](modules/11-performance/expert.en.md)
