---
title: "Quiz: 15 · Memory and the garbage collector"
lang: en
track: golang
kind: module
doc: quiz
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 15 · Memory and the garbage collector

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `p := &Point{}` that never leaves the function:

- A) Needs `free`
- B) May stay on the stack
- C) Is always on the heap
- D) Is a compile error

<details><summary>Answer</summary>

**B.** Analysis decides, not syntax.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Fewest allocations when building a string in a loop:

- A) `fmt.Sprintf("%s%s", s, w)`
- B) `strings.Join` at every step
- C) `strings.Builder` with `Grow`
- D) `s += w`

<details><summary>Answer</summary>

**C.** The buffer is allocated once.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `GOGC=200` compared with 100:

- A) More frequent GC
- B) Less memory
- C) Disables the GC
- D) Rarer GC, higher peak memory

<details><summary>Answer</summary>

**D.** The heap target is higher.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Live data alone exceeds `GOMEMLIMIT`:

- A) The limit is exceeded and the GC uses much CPU
- B) A panic
- C) Live objects are freed
- D) `make` returns `nil`

<details><summary>Answer</summary>

**A.** The limit is soft.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 After `clear(m)` a large map's memory:

- A) Moves to the stack
- B) Mostly stays allocated
- C) Is fully released
- D) Doubles

<details><summary>Answer</summary>

**B.** The tables are kept for refilling.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An object from a `sync.Pool`:

- A) Is never collected
- B) Belongs to one goroutine forever
- C) May still hold old data
- D) Is always zeroed

<details><summary>Answer</summary>

**C.** Reset before use.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 The Go collector is:

- A) Generational and compacting
- B) Reference counting
- C) Stop-the-world only
- D) A concurrent non-moving mark-sweep

<details><summary>Answer</summary>

**D.** Heap objects do not move.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Mark assist is:

- A) An allocating goroutine helping with marking
- B) A separate process
- C) A manual `runtime.GC` call
- D) An editor setting

<details><summary>Answer</summary>

**A.** It stops the program from outrunning the GC.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A file should be released:

- A) By calling `runtime.GC`
- B) With an explicit `Close`
- C) Via `AddCleanup`
- D) Via `weak.Pointer`

<details><summary>Answer</summary>

**B.** Cleanup timing is not guaranteed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `-gcflags=-m` reports `escapes to heap` for a `fmt.Println` argument because:

- A) All arguments are always on the heap
- B) It is a compiler bug
- C) It is passed as `any`
- D) `fmt` is written in C

<details><summary>Answer</summary>

**C.** The analysis cannot follow the value further.
→ [Expert theory](expert.en.md)

</details>
