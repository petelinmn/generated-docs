---
title: "Quiz: 07 · Testing"
lang: en
track: golang
kind: module
doc: quiz
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 07 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 After `t.Errorf` the test:

- A) Is skipped
- B) Continues
- C) Stops
- D) Panics

<details><summary>Answer</summary>

**B.** `Fatalf` stops it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `t.TempDir()`:

- A) Changes the process directory
- B) Needs manual removal
- C) Gives a directory removed after the test
- D) Gives a permanent directory

<details><summary>Answer</summary>

**C.** Cleanup is automatic.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 To run only subtest `half`:

- A) `go test half`
- B) `go test -sub half`
- C) `go run half`
- D) `go test -run TestDiscount/half`

<details><summary>Answer</summary>

**D.** Names are joined with `/`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A benchmark is written as:

- A) `for b.Loop() { … }`
- B) `for { … }`
- C) `b.Run(1000000)`
- D) `time.Since` in a test

<details><summary>Answer</summary>

**A.** The package chooses the count.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 An input found by fuzzing:

- A) Is fixed automatically
- B) Becomes a permanent regression case
- C) Is lost
- D) Is sent to a server

<details><summary>Answer</summary>

**B.** A file in `testdata/fuzz`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Inside `synctest.Test`, `time.Sleep(time.Hour)`:

- A) Panics
- B) Is ignored
- C) Passes instantly on the fake clock
- D) Waits an hour

<details><summary>Answer</summary>

**C.** Time is virtual.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 To test a handler without the network:

- A) `http.ListenAndServe`
- B) `net.Dial`
- C) `curl`
- D) `httptest.NewRecorder`

<details><summary>Answer</summary>

**D.** A handler is an ordinary function.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `t.Parallel` in a subtest and `defer db.Close()` in the parent:

- A) The database closes before the subtests run
- B) All is well
- C) A compile error
- D) Subtests never run

<details><summary>Answer</summary>

**A.** Use `t.Cleanup`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Tests in package `foo_test`:

- A) Need a separate folder
- B) See only exported names
- C) See everything
- D) Do not run

<details><summary>Answer</summary>

**B.** It is an external test package.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A repeated `go test` shows `(cached)`. To force a run:

- A) `-short`
- B) `-json`
- C) `-count=1`
- D) `-v`

<details><summary>Answer</summary>

**C.** The count flag bypasses the cache.
→ [Expert theory](expert.en.md)

</details>
