---
title: "Quiz: 07 · Threads and the thread pool"
lang: en
track: dotnet-internals
kind: module
doc: quiz
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Threads and the thread pool

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does code passed to `Task.Run` run?

- A) in a new thread
- B) in a pool thread
- C) in the main thread
- D) in the kernel

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The processor is loaded by 5%, answers take 10 seconds, there are more and more threads. What is it?

- A) a memory leak
- B) pool starvation
- C) a slow processor
- D) normal work

<details>
<summary>Answer</summary>


**B.** The threads are busy waiting. → [Basics](basics.en.md)


</details>

## 3. 🟢 How many threads does the pool create at once, without delays?

<details>
<summary>Answer</summary>


Up to the minimum, which by default equals the number of cores. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why does `count++` from two threads lose additions?

<details>
<summary>Answer</summary>


It is a read, an addition and a write; the threads may read the same value. → [Basics](basics.en.md)


</details>

## 5. 🟢 An answer of a database has to be waited for. What to take?

- A) `Task.Run(() => db.Load())`
- B) `db.LoadAsync().Result`
- C) `await db.LoadAsync()`
- D) `new Thread(db.Load)`

<details>
<summary>Answer</summary>


**C.** The thread is free while waiting. → [Basics](basics.en.md)


</details>

## 6. 🟡 One thread takes A and then B, another takes B and then A. How to fix it?

- A) `volatile`
- B) the same order
- C) a bigger pool
- D) `Thread.Sleep`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How does `dotnet-stack` help with a hang?

<details>
<summary>Answer</summary>


It shows where every thread stands: two threads in `EnterScope` are a deadlock, dozens in `Wait` are starvation. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A customer's data lies in `[ThreadStatic]`. What happens after `await`?

- A) nothing
- B) another thread may continue the code, and the data is not there
- C) the data doubles
- D) an exception

<details>
<summary>Answer</summary>


**B.** Worse, another customer's data may be there. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why does the order of tasks in the pool not match the order of starting?

<details>
<summary>Answer</summary>


The own queue is taken from the end, jobs are stolen, there are several threads. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `while (!_stop) {}` does not stop in Release. What helps?

- A) `volatile` or a `CancellationToken`
- B) `GC.Collect`
- C) `Task.Run`
- D) more threads

<details>
<summary>Answer</summary>


**A.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Can `volatile int count; count++` replace `lock`?

<details>
<summary>Answer</summary>


No. Every read is fresh, but the three steps remain separate. `Interlocked.Increment` is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 A method in a `LongRunning` thread did `await`. Where does it continue?

- A) in the same thread
- B) usually in the pool
- C) in the main one
- D) nowhere

<details>
<summary>Answer</summary>


**B.** The separate thread ended at the first wait. → [Expert](expert.en.md)


</details>
