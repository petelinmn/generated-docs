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
updated: 2026-12-07
---

# Quiz: 10 · Synchronization and context

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A second `mu.Lock()` in the same goroutine:

- A) Is ignored
- B) Hangs
- C) Is allowed
- D) Panics

<details><summary>Answer</summary>

**B.** The mutex is not reentrant.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is a context passed?

- A) In a global
- B) Through a channel
- C) As the first function parameter
- D) As a struct field

<details><summary>Answer</summary>

**C.** That is the convention.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 After `WithTimeout` expires, `ctx.Err()` is:

- A) `context.Canceled`
- B) `nil`
- C) `io.EOF`
- D) `context.DeadlineExceeded`

<details><summary>Answer</summary>

**D.** `Canceled` is for manual cancellation.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A child with a one-hour timeout under a one-minute parent is cancelled:

- A) After a minute
- B) After an hour
- C) Never
- D) Immediately

<details><summary>Answer</summary>

**A.** The parent limits it.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `context.WithoutCancel(ctx)`:

- A) Loops forever
- B) Keeps values and ignores the parent's cancellation
- C) Drops values
- D) Cancels the parent

<details><summary>Answer</summary>

**B.** For work after the response.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `sync.OnceValue` with five concurrent calls:

- A) A panic
- B) Only the first gets the value
- C) The function runs once
- D) Five times

<details><summary>Answer</summary>

**C.** The others wait for the result.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 In `errgroup.WithContext` one task returned an error:

- A) The others are forcibly killed
- B) `Wait` returns without waiting
- C) The error is lost
- D) The context is cancelled

<details><summary>Answer</summary>

**D.** Cancellation is cooperative.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A value-receiver method on a type with `sync.Mutex`:

- A) Locks a copy, not the original
- B) Is safe
- C) Does not compile
- D) Is faster and just as correct

<details><summary>Answer</summary>

**A.** `go vet` warns.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An object in a `sync.Pool`:

- A) Cannot be `nil`
- B) May be removed by the GC
- C) Is kept forever
- D) Belongs to one goroutine forever

<details><summary>Answer</summary>

**B.** It is not a cache with guarantees.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A function never checks `ctx.Done()`. Cancellation:

- A) Panics it
- B) Frees memory
- C) Will not stop it
- D) Interrupts it instantly

<details><summary>Answer</summary>

**C.** Cancellation is cooperative.
→ [Expert theory](expert.en.md)

</details>
