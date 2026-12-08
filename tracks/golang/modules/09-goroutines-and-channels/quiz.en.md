---
title: "Quiz: 09 · Goroutines and channels"
lang: en
track: golang
kind: module
doc: quiz
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Quiz: 09 · Goroutines and channels

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `go f()` followed immediately by the end of `main`:

- A) A panic
- B) `f` may never run
- C) `main` waits for `f`
- D) A compile error

<details><summary>Answer</summary>

**B.** Waiting must be explicit.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 An unbuffered send completes when:

- A) The channel is closed
- B) A scheduler tick passes
- C) A receiver takes the value
- D) Immediately

<details><summary>Answer</summary>

**C.** It is a synchronization point.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `for v := range ch` ends:

- A) When the channel is empty
- B) After a second
- C) Never
- D) After the channel is closed and drained

<details><summary>Answer</summary>

**D.** An empty open channel blocks.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `ch := make(chan int); ch <- 1` in `main` with no receiver:

- A) A fatal deadlock error
- B) The value is lost
- C) The program continues
- D) A recoverable panic

<details><summary>Answer</summary>

**A.** All goroutines are blocked.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Sending on a `nil` channel:

- A) Creates the channel
- B) Blocks forever
- C) Panics
- D) Drops the value

<details><summary>Answer</summary>

**B.** Used to disable branches.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `close` on an already closed channel:

- A) `false`
- B) Blocks
- C) A panic
- D) Nothing

<details><summary>Answer</summary>

**C.** One owner closes.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A consumer stops reading a pipeline. For the goroutines to end:

- A) The GC closes channels
- B) They finish by themselves
- C) The receiver must `close`
- D) Cancellation in a `select` is needed

<details><summary>Answer</summary>

**D.** Otherwise they hang on send.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `chan<- int` allows:

- A) Sending only
- B) Receiving only
- C) Both
- D) Only `len`

<details><summary>Answer</summary>

**A.** The arrow points into the channel.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Two `select` branches are ready:

- A) A panic
- B) A random one is chosen
- C) The first in order
- D) Both in turn

<details><summary>Answer</summary>

**B.** So order causes no starvation.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Four goroutines write to a plain `map`:

- A) A recoverable panic
- B) Only some lost writes
- C) A fatal process error
- D) It is safe

<details><summary>Answer</summary>

**C.** The runtime detects it and exits.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 An unclosed channel with no references:

- A) Leaks forever
- B) Causes a deadlock
- C) Requires `close`
- D) Is garbage collected

<details><summary>Answer</summary>

**D.** `close` is a signal, not a release.
→ [Expert theory](expert.en.md)

</details>
