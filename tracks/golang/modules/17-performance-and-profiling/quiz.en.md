---
title: "Quiz: 17 · Performance and profiling"
lang: en
track: golang
kind: module
doc: quiz
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Quiz: 17 · Performance and profiling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 To run benchmarks:

- A) `go vet -bench`
- B) `go test -bench=.`
- C) `go bench`
- D) `go run -bench`

<details><summary>Answer</summary>

**B.** Without `-bench` they are skipped.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `allocs/op` shows:

- A) Goroutine count
- B) Iteration count
- C) Heap allocations per iteration
- D) Bytes per iteration

<details><summary>Answer</summary>

**C.** Bytes are `B/op`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A function with large `cum` and zero `flat`:

- A) Never runs
- B) Is itself the slowest
- C) Idles on I/O
- D) Spends time in what it calls

<details><summary>Answer</summary>

**D.** It has almost no work of its own.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Frequent collections. Look at:

- A) `alloc_space`
- B) `inuse_space`
- C) `threadcreate`
- D) `mutex`

<details><summary>Answer</summary>

**A.** Allocation rate drives frequency.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Requests are slow while the CPU is idle:

- A) `-gcflags=-m`
- B) The tracer and `block`, `mutex` profiles
- C) Only a CPU profile
- D) PGO

<details><summary>Answer</summary>

**B.** A CPU profile does not see waiting.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `import _ "net/http/pprof"` in a server using `DefaultServeMux`:

- A) Writes a profile to a file
- B) Speeds the server up
- C) Publishes debug endpoints
- D) Does nothing

<details><summary>Answer</summary>

**C.** The package registers handlers on import.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 One run showed +3%:

- A) It is a proven speed-up
- B) It is a compiler bug
- C) `-race` is needed
- D) It may be noise

<details><summary>Answer</summary>

**D.** Repeat with `-count` and `benchstat`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The default PGO file:

- A) `default.pgo` in package `main`
- B) `go.pgo` at the filesystem root
- C) `pgo.yaml`
- D) `go.sum`

<details><summary>Answer</summary>

**A.** `-pgo=auto` looks there.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A PGO profile is best taken:

- A) From a heap profile
- B) From production or a close load
- C) From unit tests
- D) From an idle run

<details><summary>Answer</summary>

**B.** The real hot paths matter.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The default heap profile is:

- A) Goroutine stacks
- B) Includes C memory
- C) Sampled
- D) Records every allocation

<details><summary>Answer</summary>

**C.** The rate is `MemProfileRate`.
→ [Expert theory](expert.en.md)

</details>
