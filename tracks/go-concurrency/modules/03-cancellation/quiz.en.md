---
title: "Quiz: 03 · Cancellation and deadlines"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Cancellation and deadlines

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `cancel()` do to a goroutine?

- A) kills it
- B) gives a signal, the goroutine leaves by itself
- C) waits for its end
- D) causes a panic in it

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The parent: a deadline of 100 ms. The descendant: `WithTimeout(parent, time.Hour)`. When is the descendant cancelled?

- A) in an hour
- B) in 100 ms
- C) never
- D) at once

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Where is the place of `ctx` in a function?

- A) the first parameter
- B) the last parameter
- C) a global variable
- D) a field of a structure

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Which error does an expired deadline give?

- A) `context.Canceled`
- B) `context.DeadlineExceeded`
- C) `io.EOF`
- D) `nil`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A loop sums a billion numbers and does not react to cancellation. Why?

<details>
<summary>Answer</summary>


It has no waiting and no check of `ctx.Err()`. → [Basics](basics.en.md)


</details>

## 6. 🟡 An email is sent in a goroutine after the answer with `r.Context()`. What happens?

- A) everything is fine
- B) the sending is cut: the context is cancelled at the end of the request
- C) the email is sent twice
- D) a panic

<details>
<summary>Answer</summary>


**B.** `WithoutCancel` and your own deadline are needed, for important things a queue. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to learn that it was the client who cancelled?

- A) `ctx.Err()`
- B) `context.Cause(ctx)`
- C) `recover()`
- D) `len(ctx.Done())`

<details>
<summary>Answer</summary>


**B.** If the one who cancels passed a cause. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Three calls in a row with a timeout of 1 s each, the client waits 2 s. What is wrong?

- A) everything is right
- B) the sum may exceed the wait: a common deadline is needed
- C) the timeouts are too small
- D) calls must not be made in a row

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is `context.AfterFunc` for?

<details>
<summary>Answer</summary>


To perform an action on cancellation: to interrupt an operation that does not know about contexts. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why is the key of `WithValue` not the string `"user"`?

- A) strings are slow
- B) another package may take the same key
- C) the compiler forbids it
- D) strings are not comparable

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 The work was done after cancellation although `select` has `ctx.Done()`. How?

<details>
<summary>Answer</summary>


Both branches were ready, and the choice is random. A check of `ctx.Err()` before the work is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 A request to charge money was cancelled by a deadline. Can it just be repeated?

<details>
<summary>Answer</summary>


No: the money may have been charged. An idempotency key or a check of the state is needed. → [Expert](expert.en.md)


</details>
