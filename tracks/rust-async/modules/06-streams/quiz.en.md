---
title: "Quiz: 06 · Streams"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · Streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to read a stream to the end?

- A) `for x in stream`
- B) `while let Some(x) = stream.next().await`
- C) `stream.await`
- D) `stream.recv()`

<details>
<summary>Answer</summary>


**B.** `for` works only with iterators, `await` with futures. → [Basics](basics.en.md)


</details>

## 2. 🟢 A stream is created but not read. What happens?

<details>
<summary>Answer</summary>


Nothing: it is lazy. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to make a stream from an `mpsc::Receiver`?

<details>
<summary>Answer</summary>


Wrap it in `ReceiverStream`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How is a `Stream` better than a `Vec` with much data?

<details>
<summary>Answer</summary>


The first items are available at once, and not everything has to be in memory. → [Basics](basics.en.md)


</details>

## 5. 🟢 Who sets the pace?

<details>
<summary>Answer</summary>


The consumer. → [Basics](basics.en.md)


</details>

## 6. 🟡 1000 requests are needed, at most 10 at once, order does not matter. What to choose?

<details>
<summary>Answer</summary>


`map(...).buffer_unordered(10)`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `try_collect` return if the second item is an error?

<details>
<summary>Answer</summary>


That error; the rest is not read. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When does `chunks_timeout(3, 50ms)` give a batch of one item?

<details>
<summary>Answer</summary>


When nothing else arrived in 50 ms or the stream ended. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What does `Ready(None)` mean?

<details>
<summary>Answer</summary>


The stream has ended. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why does long work between `next()` calls harm `buffered`?

<details>
<summary>Answer</summary>


The futures already started are not polled meanwhile. → [Expert](expert.en.md)


</details>
