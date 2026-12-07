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
updated: 2026-12-07
---

# Quiz: 17 · Performance and profiling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `allocs/op` shows:

- A) Iteration count
- B) Heap allocations per iteration
- C) Bytes per iteration
- D) Goroutine count

<details><summary>Answer</summary>

**B.** Bytes are `B/op`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A function with large `cum` and zero `flat`:

- A) Is itself the slowest
- B) Idles on I/O
- C) Spends time in what it calls
- D) Never runs

<details><summary>Answer</summary>

**C.** It has almost no work of its own.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Frequent collections. Look at:

- A) `inuse_space`
- B) `threadcreate`
- C) `mutex`
- D) `alloc_space`

<details><summary>Answer</summary>

**D.** Allocation rate drives frequency.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Requests are slow while the CPU is idle:

- A) The tracer and `block`, `mutex` profiles
- B) Only a CPU profile
- C) PGO
- D) `-gcflags=-m`

<details><summary>Answer</summary>

**A.** A CPU profile does not see waiting.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `import _ "net/http/pprof"` in a server using `DefaultServeMux`:

- A) Speeds the server up
- B) Publishes debug endpoints
- C) Does nothing
- D) Writes a profile to a file

<details><summary>Answer</summary>

**B.** The package registers handlers on import.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 One run showed +3%:

- A) It is a compiler bug
- B) `-race` is needed
- C) It may be noise
- D) It is a proven speed-up

<details><summary>Answer</summary>

**C.** Repeat with `-count` and `benchstat`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 The default PGO file:

- A) `go.pgo` at the filesystem root
- B) `pgo.yaml`
- C) `go.sum`
- D) `default.pgo` in package `main`

<details><summary>Answer</summary>

**D.** `-pgo=auto` looks there.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 A PGO profile is best taken:

- A) From production or a close load
- B) From unit tests
- C) From an idle run
- D) From a heap profile

<details><summary>Answer</summary>

**A.** The real hot paths matter.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The default heap profile is:

- A) Includes C memory
- B) Sampled
- C) Records every allocation
- D) Goroutine stacks

<details><summary>Answer</summary>

**B.** The rate is `MemProfileRate`.
→ [Expert theory](expert.en.md)

</details>
