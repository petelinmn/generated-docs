---
title: "Quiz: 10 · Synchronization and context"
lang: en
track: golang
kind: module
doc: quiz
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# Quiz: 10 · Synchronization and context

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 100 goroutines do `n++` unprotected. The result:

- A) A compile error
- B) May be less than expected
- C) Always exact
- D) A panic

<details><summary>Answer</summary>

**B.** It is a race.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A second `mu.Lock()` in the same goroutine:

- A) Panics
- B) Is ignored
- C) Hangs
- D) Is allowed

<details><summary>Answer</summary>

**C.** The mutex is not reentrant.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where is a context passed?

- A) As a struct field
- B) In a global
- C) Through a channel
- D) As the first function parameter

<details><summary>Answer</summary>

**D.** That is the convention.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 After `WithTimeout` expires, `ctx.Err()` is:

- A) `context.DeadlineExceeded`
- B) `context.Canceled`
- C) `nil`
- D) `io.EOF`

<details><summary>Answer</summary>

**A.** `Canceled` is for manual cancellation.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A child with a one-hour timeout under a one-minute parent is cancelled:

- A) Immediately
- B) After a minute
- C) After an hour
- D) Never

<details><summary>Answer</summary>

**B.** The parent limits it.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `context.WithoutCancel(ctx)`:

- A) Cancels the parent
- B) Loops forever
- C) Keeps values and ignores the parent's cancellation
- D) Drops values

<details><summary>Answer</summary>

**C.** For work after the response.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `sync.OnceValue` with five concurrent calls:

- A) Five times
- B) A panic
- C) Only the first gets the value
- D) The function runs once

<details><summary>Answer</summary>

**D.** The others wait for the result.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 In `errgroup.WithContext` one task returned an error:

- A) The context is cancelled
- B) The others are forcibly killed
- C) `Wait` returns without waiting
- D) The error is lost

<details><summary>Answer</summary>

**A.** Cancellation is cooperative.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A value-receiver method on a type with `sync.Mutex`:

- A) Is faster and just as correct
- B) Locks a copy, not the original
- C) Is safe
- D) Does not compile

<details><summary>Answer</summary>

**B.** `go vet` warns.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An object in a `sync.Pool`:

- A) Belongs to one goroutine forever
- B) Cannot be `nil`
- C) May be removed by the GC
- D) Is kept forever

<details><summary>Answer</summary>

**C.** It is not a cache with guarantees.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A function never checks `ctx.Done()`. Cancellation:

- A) Interrupts it instantly
- B) Panics it
- C) Frees memory
- D) Will not stop it

<details><summary>Answer</summary>

**D.** Cancellation is cooperative.
→ [Expert theory](expert.en.md)

</details>
