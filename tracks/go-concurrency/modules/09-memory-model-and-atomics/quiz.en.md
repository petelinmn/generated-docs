---
title: "Quiz: 09 · The memory model and atomics"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · The memory model and atomics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What creates a guarantee that a write is visible?

- A) the time passed
- B) a synchronization operation
- C) the size of the variable
- D) `runtime.GC()`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does `n++` in two goroutines lose updates?

- A) an overflow
- B) it is three steps: a read, an addition, a write
- C) the compiler removes the line
- D) the counter is not an `int64`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to increase an `atomic.Int64` correctly?

- A) `n.Store(n.Load()+1)`
- B) `n.Add(1)`
- C) `n++`
- D) `n.Swap(1)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `for !ready {}` with an ordinary variable. What is possible?

- A) the loop never ends
- B) a compilation error
- C) it always works
- D) a panic

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Data is written, then `ready.Store(true)`. A reader saw `true`. Will it see the data?

<details>
<summary>Answer</summary>


Yes: the write is before `Store`, `Store` is before `Load`. → [Basics](basics.en.md)


</details>

## 6. 🟡 `CompareAndSwap(5, 4)` returned `false`. What does it mean?

- A) the value is no longer 5
- B) the operation is forbidden
- C) the value is 4
- D) a lock is needed

<details>
<summary>Answer</summary>


**A.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Settings are read a million times per second and changed once an hour. What to choose?

- A) a `Mutex`
- B) an `atomic.Pointer` to an immutable snapshot
- C) a channel
- D) a copy per request

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A counter and a sum are two atomic fields. The average is sometimes wrong. Why?

- A) the division is not exact
- B) a write happened between the two reads
- C) more cores are needed
- D) `Load` returns the old value

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why must a `map` published through an `atomic.Pointer` not be changed?

<details>
<summary>Answer</summary>


It is being read at this time without a lock. A copy and a new publication are needed. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What happens before the completion of a send to an unbuffered channel?

- A) the receive from it
- B) the closing
- C) the next send
- D) nothing

<details>
<summary>Answer</summary>


**A.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why is a race on an interface more dangerous than a race on an `int`?

<details>
<summary>Answer</summary>


An interface is two words: the type and the data may come from different writes. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why does the Treiber stack in Go not suffer from ABA?

<details>
<summary>Answer</summary>


A node is not freed while there are references to it, and its address is not used again. → [Expert](expert.en.md)


</details>
