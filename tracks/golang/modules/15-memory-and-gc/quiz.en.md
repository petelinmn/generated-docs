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
updated: 2026-12-08
---

# Quiz: 15 · Memory and the garbage collector

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What shows that a value escaped to the heap?

- A) `go mod why`
- B) `go build -gcflags=-m`
- C) `go vet`
- D) `gofmt -d`

<details><summary>Answer</summary>

**B.** It is the compiler's report.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `p := &Point{}` that never leaves the function:

- A) Is a compile error
- B) Needs `free`
- C) May stay on the stack
- D) Is always on the heap

<details><summary>Answer</summary>

**C.** Analysis decides, not syntax.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Fewest allocations when building a string in a loop:

- A) `s += w`
- B) `fmt.Sprintf("%s%s", s, w)`
- C) `strings.Join` at every step
- D) `strings.Builder` with `Grow`

<details><summary>Answer</summary>

**D.** The buffer is allocated once.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `GOGC=200` compared with 100:

- A) Rarer GC, higher peak memory
- B) More frequent GC
- C) Less memory
- D) Disables the GC

<details><summary>Answer</summary>

**A.** The heap target is higher.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Live data alone exceeds `GOMEMLIMIT`:

- A) `make` returns `nil`
- B) The limit is exceeded and the GC uses much CPU
- C) A panic
- D) Live objects are freed

<details><summary>Answer</summary>

**B.** The limit is soft.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After `clear(m)` a large map's memory:

- A) Doubles
- B) Moves to the stack
- C) Mostly stays allocated
- D) Is fully released

<details><summary>Answer</summary>

**C.** The tables are kept for refilling.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An object from a `sync.Pool`:

- A) Is always zeroed
- B) Is never collected
- C) Belongs to one goroutine forever
- D) May still hold old data

<details><summary>Answer</summary>

**D.** Reset before use.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The Go collector is:

- A) A concurrent non-moving mark-sweep
- B) Generational and compacting
- C) Reference counting
- D) Stop-the-world only

<details><summary>Answer</summary>

**A.** Heap objects do not move.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Mark assist is:

- A) An editor setting
- B) An allocating goroutine helping with marking
- C) A separate process
- D) A manual `runtime.GC` call

<details><summary>Answer</summary>

**B.** It stops the program from outrunning the GC.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A file should be released:

- A) Via `weak.Pointer`
- B) By calling `runtime.GC`
- C) With an explicit `Close`
- D) Via `AddCleanup`

<details><summary>Answer</summary>

**C.** Cleanup timing is not guaranteed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `-gcflags=-m` reports `escapes to heap` for a `fmt.Println` argument because:

- A) `fmt` is written in C
- B) All arguments are always on the heap
- C) It is a compiler bug
- D) It is passed as `any`

<details><summary>Answer</summary>

**D.** The analysis cannot follow the value further.
→ [Expert theory](expert.en.md)

</details>
