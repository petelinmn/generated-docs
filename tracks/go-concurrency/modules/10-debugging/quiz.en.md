---
title: "Quiz: 10 · Debugging"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Debugging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A service has hung. What to do before a restart?

- A) clear the log
- B) take the stacks of all goroutines
- C) increase memory
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Two goroutines wait for each other's mutexes, the others work. What does Go do?

- A) prints `all goroutines are asleep`
- B) nothing
- C) releases the mutex
- D) causes a panic

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does the `goroutineleak` profile find?

- A) slow functions
- B) goroutines waiting for what nobody can reach
- C) data races
- D) file leaks

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Where to open `/debug/pprof`?

- A) at a public address
- B) only locally or in an inner network
- C) nowhere
- D) at port 80

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why two snapshots of stacks with an interval?

<details>
<summary>Answer</summary>


It is visible which goroutines have not moved: busy ones change the place, stuck ones do not. → [Basics](basics.en.md)


</details>

## 6. 🟡 The processor is idle, the answers are slow. Which profile?

- A) CPU
- B) `block` and `mutex`
- C) `heap`
- D) `allocs`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Whom does the `mutex` profile point to?

- A) the one who waited
- B) the one who held the lock
- C) the one who created the mutex
- D) the garbage collector

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A delay happens once an hour. What to record it with?

- A) continuous tracing
- B) `FlightRecorder`
- C) a memory profile
- D) `println`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What are the labels of `pprof.Do` for?

<details>
<summary>Answer</summary>


To connect goroutines and processor consumption with a request or a client. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `[chan receive (nil chan)]` means…

- A) the channel is closed
- B) waiting forever
- C) the channel is empty
- D) the buffer is full

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 There is a leak, but `goroutineleak` is empty. Why?

<details>
<summary>Answer</summary>


The channel is reachable, for example from a global variable, or the goroutine sleeps or waits for the network. → [Expert](expert.en.md)


</details>

## 12. 🔴 Can the owner of a mutex be learned from stacks?

<details>
<summary>Answer</summary>


Not directly. One looks for a goroutine whose stack goes through the code under this lock. → [Expert](expert.en.md)


</details>
