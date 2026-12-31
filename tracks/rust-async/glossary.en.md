---
title: "Glossary: Rust: async and Tokio"
lang: en
track: rust-async
kind: track
doc: glossary
slug: rust-async
tags: [rust-async, glossary]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# Glossary: Rust: async and Tokio

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Future

<!-- match: future, futures, `Future` -->

A value describing an unfinished computation, with a `poll` method. [More](modules/01-futures-and-executor/basics.en.md)

## Executor

<!-- match: executor, executors -->

Code that polls futures until they are ready. [More](modules/01-futures-and-executor/basics.en.md)

## Waker

<!-- match: `Waker` -->

The object a future uses to ask to be polled again. [More](modules/01-futures-and-executor/basics.en.md)

## Runtime

<!-- match: runtime -->

An executor together with timers and I/O. [More](modules/02-runtime-and-tasks/basics.en.md)

## Tokio task

<!-- match: task, tasks -->

A future handed to the runtime to run on its own. [More](modules/02-runtime-and-tasks/basics.en.md)

## Semaphore

<!-- match: semaphore -->

A permit counter bounding the number of simultaneous operations. [More](modules/02-runtime-and-tasks/advanced.en.md)

## Channel

<!-- match: channel, channels -->

A queue passing values between tasks. [More](modules/03-channels-and-sync/basics.en.md)

## Backpressure

<!-- match: backpressure -->

Slowing senders down when the receiver cannot keep up. [More](modules/03-channels-and-sync/basics.en.md)

## Actor

<!-- match: actor, actors, owner task -->

A task solely owning state and accepting commands. [More](modules/03-channels-and-sync/basics.en.md)

## select!

<!-- match: `select!`, `select` -->

A Tokio macro: waits for several futures and runs the branch of the first ready one. [More](modules/04-select-and-cancellation/basics.en.md)

## Cancelling a future

<!-- match: cancellation -->

Dropping a future before it completes; execution stops at its current `await`. [More](modules/04-select-and-cancellation/basics.en.md)

## Cancellation safety

<!-- match: cancellation safety, cancellation safe, cancel safety -->

A property of an operation: it can be dropped at an `await` and restarted without losing data. [More](modules/04-select-and-cancellation/advanced.en.md)

## CancellationToken

<!-- match: `CancellationToken`, cancellation token -->

A shared flag used to ask tasks to stop. [More](modules/05-timeouts-and-shutdown/basics.en.md)

## Graceful shutdown

<!-- match: graceful shutdown -->

Ending a program so that started work is finished and new work is not taken. [More](modules/05-timeouts-and-shutdown/basics.en.md)

## TaskTracker

<!-- match: `TaskTracker` -->

A counter of live tasks from tokio-util: lets you wait for them to finish. [More](modules/05-timeouts-and-shutdown/basics.en.md)

## Deadline

<!-- match: `timeout_at`, deadline, deadlines -->

A moment in time by which a whole chain of steps must end. [More](modules/05-timeouts-and-shutdown/advanced.en.md)

## Stream

<!-- match: `Stream`, stream of values -->

An asynchronous iterator: a sequence of values each of which has to be waited for. [More](modules/06-streams/basics.en.md)

## buffer_unordered

<!-- match: `buffer_unordered`, `buffered` -->

Stream adapters that run at most a given number of futures at once. [More](modules/06-streams/advanced.en.md)
