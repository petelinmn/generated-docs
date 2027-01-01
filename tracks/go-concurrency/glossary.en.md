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
