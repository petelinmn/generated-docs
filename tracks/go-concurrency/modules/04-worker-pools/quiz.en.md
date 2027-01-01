---
title: "Quiz: 04 · Worker pools and bounded parallelism"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Worker pools and bounded parallelism

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why limit the number of goroutines that go to a database?

- A) goroutines are expensive
- B) the database stands a limited number of connections
- C) the compiler requires it
- D) to keep the order

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 When should the channel of results be closed?

- A) after the first task
- B) when all workers have finished
- C) when reading the last result
- D) in every worker

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `make(chan struct{}, 5)` mean as a semaphore?

- A) five goroutines in a pool
- B) at most five tasks at once
- C) five tasks in total
- D) five seconds of waiting

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `errgroup.WithContext` do on an error of a task?

- A) repeats it
- B) cancels the context of the group
- C) ends the process
- D) nothing

<details>
<summary>Answer</summary>


**B.** The other tasks stop if they watch the context. → [Basics](basics.en.md)


</details>

## 5. 🟢 `main` first calls `workers.Wait()` and then reads the unbuffered `results`. What happens?

<details>
<summary>Answer</summary>


A deadlock: the workers wait for the reader, the reader waits for the workers. → [Basics](basics.en.md)


</details>

## 6. 🟡 100 orders per second, the processing takes 200 ms. How many workers are needed?

- A) 2
- B) 20
- C) 100
- D) 500

<details>
<summary>Answer</summary>


**B.** 100 × 0.2 = 20, plus a reserve. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A mailing stops at the first wrong address. How to fix it?

- A) increase the limit
- B) keep the error next to the task and return `nil` to the group
- C) remove `Wait`
- D) repeat the mailing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The tasks only compute, there are 8 cores. The pool was increased from 8 to 64. What changes?

- A) it becomes 8 times faster
- B) almost nothing, maybe slower
- C) the program crashes
- D) memory decreases

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why does `Close` of the pool first wait for the senders?

<details>
<summary>Answer</summary>


Otherwise someone writes to a closed channel, and this is a panic. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 After `g.Wait()` without errors the code makes a request with the `ctx` of the group. What happens?

- A) everything is fine
- B) the request is cancelled: the context of the group is cancelled when `Wait` returns
- C) a panic
- D) a request without a deadline

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A task of a group with `SetLimit(1)` calls `g.Go` of the same group. What happens?

<details>
<summary>Answer</summary>


It blocks: the place is taken by the task itself, and a new one is awaited inside it. → [Expert](expert.en.md)


</details>

## 12. 🔴 Goroutines write to different elements of one slice. Is a mutex needed?

<details>
<summary>Answer</summary>


No: this is different memory. It is only needed to wait for all before reading. → [Expert](expert.en.md)


</details>
