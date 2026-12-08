---
title: "Quiz: 16 · Scheduler and memory model"
lang: en
track: golang
kind: module
doc: quiz
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Quiz: 16 · Scheduler and memory model

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 M in the G-M-P model is:

- A) A message
- B) An OS thread
- C) A mutex
- D) The heap

<details><summary>Answer</summary>

**B.** M stands for machine.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 10,000 goroutines wait on a channel. OS threads:

- A) 20 000
- B) Zero
- C) Far fewer
- D) 10 000

<details><summary>Answer</summary>

**C.** A waiting goroutine holds no thread.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `GOMAXPROCS=1` means:

- A) Only one goroutine can be created
- B) The process has one thread
- C) Races become impossible
- D) One goroutine runs Go code at a time

<details><summary>Answer</summary>

**D.** Interleaving remains.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What creates happens-before?

- A) A channel send and receive
- B) `time.Sleep`
- C) `runtime.Gosched`
- D) Line order across goroutines

<details><summary>Answer</summary>

**A.** A delay does not synchronize.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `x = 1; go f()` — will `f` see 1?

- A) Only with a mutex
- B) Yes, the `go` statement synchronizes
- C) No
- D) Only with `GOMAXPROCS=1`

<details><summary>Answer</summary>

**B.** Everything before `go` happens before the start.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A goroutine writes `x` and exits; another sleeps and reads `x`:

- A) Correct once it exits
- B) A compile error
- C) It is a race
- D) Correct after the sleep

<details><summary>Answer</summary>

**C.** There is no synchronization.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Concurrent writes to a `map` from two goroutines:

- A) Is safe
- B) Only loses values
- C) Is serialized by the runtime
- D) May crash the program

<details><summary>Answer</summary>

**D.** Use a mutex or `sync.Map`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 An idle P with no work:

- A) Steals goroutines from others
- B) Is destroyed
- C) Creates a goroutine
- D) Always starts the GC

<details><summary>Answer</summary>

**A.** That is work stealing.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Waiting for a network reply:

- A) Blocks all Ps
- B) The goroutine is parked, the thread is free
- C) Blocks the thread
- D) Spins

<details><summary>Answer</summary>

**B.** The netpoller handles it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `go test -race` reported nothing:

- A) The tests did not run
- B) The code is safe under any load
- C) No races were seen on the executed paths
- D) There are no races at all

<details><summary>Answer</summary>

**C.** The detector is dynamic.
→ [Expert theory](expert.en.md)

</details>
