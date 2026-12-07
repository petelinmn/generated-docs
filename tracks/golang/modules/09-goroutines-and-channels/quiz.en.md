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
updated: 2026-12-07
---

# Quiz: 09 · Goroutines and channels

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 An unbuffered send completes when:

- A) A scheduler tick passes
- B) A receiver takes the value
- C) Immediately
- D) The channel is closed

<details><summary>Answer</summary>

**B.** It is a synchronization point.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `for v := range ch` ends:

- A) After a second
- B) Never
- C) After the channel is closed and drained
- D) When the channel is empty

<details><summary>Answer</summary>

**C.** An empty open channel blocks.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `ch := make(chan int); ch <- 1` in `main` with no receiver:

- A) The value is lost
- B) The program continues
- C) A recoverable panic
- D) A fatal deadlock error

<details><summary>Answer</summary>

**D.** All goroutines are blocked.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Sending on a `nil` channel:

- A) Blocks forever
- B) Panics
- C) Drops the value
- D) Creates the channel

<details><summary>Answer</summary>

**A.** Used to disable branches.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `close` on an already closed channel:

- A) Blocks
- B) A panic
- C) Nothing
- D) `false`

<details><summary>Answer</summary>

**B.** One owner closes.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A consumer stops reading a pipeline. For the goroutines to end:

- A) They finish by themselves
- B) The receiver must `close`
- C) Cancellation in a `select` is needed
- D) The GC closes channels

<details><summary>Answer</summary>

**C.** Otherwise they hang on send.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `chan<- int` allows:

- A) Receiving only
- B) Both
- C) Only `len`
- D) Sending only

<details><summary>Answer</summary>

**D.** The arrow points into the channel.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Two `select` branches are ready:

- A) A random one is chosen
- B) The first in order
- C) Both in turn
- D) A panic

<details><summary>Answer</summary>

**A.** So order causes no starvation.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Four goroutines write to a plain `map`:

- A) Only some lost writes
- B) A fatal process error
- C) It is safe
- D) A recoverable panic

<details><summary>Answer</summary>

**B.** The runtime detects it and exits.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An unclosed channel with no references:

- A) Causes a deadlock
- B) Requires `close`
- C) Is garbage collected
- D) Leaks forever

<details><summary>Answer</summary>

**C.** `close` is a signal, not a release.
→ [Expert theory](expert.en.md)

</details>
