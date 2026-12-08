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
updated: 2026-12-08
---

# Quiz: 07 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which function is a test?

- A) `func Testsum(t *testing.T)`
- B) `func TestSum(t *testing.T)`
- C) `func testSum(t *testing.T)`
- D) `func SumTest()`

<details><summary>Answer</summary>

**B.** No lower-case letter may follow `Test`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 After `t.Errorf` the test:

- A) Panics
- B) Is skipped
- C) Continues
- D) Stops

<details><summary>Answer</summary>

**C.** `Fatalf` stops it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `t.TempDir()`:

- A) Gives a permanent directory
- B) Changes the process directory
- C) Needs manual removal
- D) Gives a directory removed after the test

<details><summary>Answer</summary>

**D.** Cleanup is automatic.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 To run only subtest `half`:

- A) `go test -run TestDiscount/half`
- B) `go test half`
- C) `go test -sub half`
- D) `go run half`

<details><summary>Answer</summary>

**A.** Names are joined with `/`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A benchmark is written as:

- A) `time.Since` in a test
- B) `for b.Loop() { … }`
- C) `for { … }`
- D) `b.Run(1000000)`

<details><summary>Answer</summary>

**B.** The package chooses the count.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An input found by fuzzing:

- A) Is sent to a server
- B) Is fixed automatically
- C) Becomes a permanent regression case
- D) Is lost

<details><summary>Answer</summary>

**C.** A file in `testdata/fuzz`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Inside `synctest.Test`, `time.Sleep(time.Hour)`:

- A) Waits an hour
- B) Panics
- C) Is ignored
- D) Passes instantly on the fake clock

<details><summary>Answer</summary>

**D.** Time is virtual.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 To test a handler without the network:

- A) `httptest.NewRecorder`
- B) `http.ListenAndServe`
- C) `net.Dial`
- D) `curl`

<details><summary>Answer</summary>

**A.** A handler is an ordinary function.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `t.Parallel` in a subtest and `defer db.Close()` in the parent:

- A) Subtests never run
- B) The database closes before the subtests run
- C) All is well
- D) A compile error

<details><summary>Answer</summary>

**B.** Use `t.Cleanup`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Tests in package `foo_test`:

- A) Do not run
- B) Need a separate folder
- C) See only exported names
- D) See everything

<details><summary>Answer</summary>

**C.** It is an external test package.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A repeated `go test` shows `(cached)`. To force a run:

- A) `-v`
- B) `-short`
- C) `-json`
- D) `-count=1`

<details><summary>Answer</summary>

**D.** The count flag bypasses the cache.
→ [Expert theory](expert.en.md)

</details>
