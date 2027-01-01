---
title: "Quiz: 11 · Performance"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 11-performance
part: 3
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is a shared counter slower on eight cores?

- A) the addition is more expensive
- B) the cores take a cache line away from each other
- C) there is little memory
- D) goroutines are expensive

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `-cpu 1,8` do?

- A) limits the time
- B) repeats the measurement with one and eight cores
- C) starts eight tests
- D) chooses core number 8

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 On one core 8 ns/op, on eight 1 ns/op. What does it mean?

- A) ideal scaling
- B) contention
- C) a measurement error
- D) a slowdown

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A mutex was replaced with an atomic counter. Will the code scale?

- A) yes
- B) no, the cache line is still shared
- C) only on Linux
- D) yes, if there are more than eight cores

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A request takes 5 ms, 100 ns of it under a mutex, a hundred requests per second. Should the mutex be sped up?

<details>
<summary>Answer</summary>


No: it is busy 0.001% of the time. → [Basics](basics.en.md)


</details>

## 6. 🟡 When does sharding not help?

- A) with a thousand keys
- B) when all demand is for one key
- C) with eight cores
- D) with short keys

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why does `RLock` not scale with a short read?

- A) readers wait for each other
- B) it writes to the common counter of readers
- C) it copies the data
- D) it forbids reading

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Passing orders one by one through a channel is slow. The first remedy?

- A) a buffer of a million
- B) batches
- C) more channels for every order
- D) `RWMutex`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How is a sum over all shards inexact?

<details>
<summary>Answer</summary>


The shards are read in turn, and the early ones have changed by then. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The serial share is 10%. The greatest speedup?

- A) 8
- B) 10
- C) 64
- D) no limit

<details>
<summary>Answer</summary>


**B.** 1 / 0.1. → [Expert](expert.en.md)


</details>

## 11. 🔴 `[8]atomic.Int64`, every goroutine has its own cell. Why is it slow?

<details>
<summary>Answer</summary>


All eight lie in one cache line: false sharing. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why padding of 120 bytes and not 56?

<details>
<summary>Answer</summary>


The processor loads neighboring lines in pairs, so the data is put 128 bytes apart. → [Expert](expert.en.md)


</details>
