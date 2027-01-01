---
title: "Quiz: 07 · Shared state"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Shared state

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a data race?

- A) two goroutines read one variable
- B) a simultaneous access where at least one writes, without ordering
- C) a goroutine works longer than another
- D) waiting for a mutex

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `if left > 0 { left-- }` in two goroutines. Where is the error?

- A) in `--`
- B) another one may interfere between the check and the change
- C) an `else` is needed
- D) there is no error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Writing is under a mutex, reading is without it. Is it right?

- A) yes
- B) no, reading must be under it too
- C) yes, if the read is fast
- D) yes, on a 64-bit system

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why return a copy of a `map`?

- A) it is faster
- B) otherwise it will be read without the lock
- C) a `map` cannot be returned
- D) for sorting

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is a network call under a lock bad?

<details>
<summary>Answer</summary>


Everyone who needs the data waits for the network. If it hangs, the whole service stops. → [Basics](basics.en.md)


</details>

## 6. 🟡 A hundred clients ask for one expired cache key. What helps?

- A) `RWMutex`
- B) `singleflight`
- C) `sync.Pool`
- D) more connections

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What to keep in a `sync.Pool`?

- A) database connections
- B) temporary buffers
- C) user sessions
- D) settings

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When does `RWMutex` give a gain?

- A) always
- B) with many sufficiently long reads and rare writes
- C) with frequent writes
- D) with one goroutine

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 An event handler is called under a lock and accesses the same object. What happens?

<details>
<summary>Answer</summary>


A deadlock. Call it after the release. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `once.Do` connects to a database, the first time failed. What at the second call?

- A) a new attempt
- B) the function does not run
- C) a panic
- D) waiting

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Transfers between accounts A→B and B→A at the same time. How to avoid a circle?

<details>
<summary>Answer</summary>


Lock the mutexes in a single order, for example by the account number. → [Expert](expert.en.md)


</details>

## 12. 🔴 `func (s Stock) Take()` with a mutex inside. What is wrong?

<details>
<summary>Answer</summary>


The receiver is a copy: the copy is locked and changed. `go vet` finds it. → [Expert](expert.en.md)


</details>
