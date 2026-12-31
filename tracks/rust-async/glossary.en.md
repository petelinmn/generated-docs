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
