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
updated: 2026-12-07
---

# Quiz: 16 · Scheduler and memory model

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 10,000 goroutines wait on a channel. OS threads:

- A) Zero
- B) Far fewer
- C) 10 000
- D) 20 000

<details><summary>Answer</summary>

**B.** A waiting goroutine holds no thread.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `GOMAXPROCS=1` means:

- A) The process has one thread
- B) Races become impossible
- C) One goroutine runs Go code at a time
- D) Only one goroutine can be created

<details><summary>Answer</summary>

**C.** Interleaving remains.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 What creates happens-before?

- A) `time.Sleep`
- B) `runtime.Gosched`
- C) Line order across goroutines
- D) A channel send and receive

<details><summary>Answer</summary>

**D.** A delay does not synchronize.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `x = 1; go f()` — will `f` see 1?

- A) Yes, the `go` statement synchronizes
- B) No
- C) Only with `GOMAXPROCS=1`
- D) Only with a mutex

<details><summary>Answer</summary>

**A.** Everything before `go` happens before the start.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A goroutine writes `x` and exits; another sleeps and reads `x`:

- A) A compile error
- B) It is a race
- C) Correct after the sleep
- D) Correct once it exits

<details><summary>Answer</summary>

**B.** There is no synchronization.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Concurrent writes to a `map` from two goroutines:

- A) Only loses values
- B) Is serialized by the runtime
- C) May crash the program
- D) Is safe

<details><summary>Answer</summary>

**C.** Use a mutex or `sync.Map`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 An idle P with no work:

- A) Is destroyed
- B) Creates a goroutine
- C) Always starts the GC
- D) Steals goroutines from others

<details><summary>Answer</summary>

**D.** That is work stealing.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Waiting for a network reply:

- A) The goroutine is parked, the thread is free
- B) Blocks the thread
- C) Spins
- D) Blocks all Ps

<details><summary>Answer</summary>

**A.** The netpoller handles it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `go test -race` reported nothing:

- A) The code is safe under any load
- B) No races were seen on the executed paths
- C) There are no races at all
- D) The tests did not run

<details><summary>Answer</summary>

**B.** The detector is dynamic.
→ [Expert theory](expert.en.md)

</details>
