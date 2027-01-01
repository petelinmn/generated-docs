---
title: "Quiz: 02 · Channel patterns"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Channel patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who must close the channel with orders?

- A) the receiver when it has had enough
- B) the sender when the orders are over
- C) anyone
- D) the garbage collector

<details>
<summary>Answer</summary>


**B.** If the receiver closes it, the sender gets a panic. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does reading from a closed empty `chan int` return?

- A) waits forever
- B) `0, false`
- C) a panic
- D) the last value

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `default` in `select` do?

- A) is executed if no branch is ready now
- B) is always executed last
- C) waits a second
- D) handles errors

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A function returns `<-chan Order`. What can the caller do?

- A) read and write
- B) only read
- C) only close
- D) only write

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 The receiver is half as fast as the sender. Will a buffer of 1000 help?

<details>
<summary>Answer</summary>


Not for long: the buffer fills up, and the sender waits again. More receivers or a refusal are needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 Five goroutines write to a channel. How to close it?

- A) each calls `close`
- B) the first to finish calls `close`
- C) a separate goroutine: `wg.Wait()`, then `close`
- D) it cannot be closed

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 In a merge of two channels one is closed. Why `a = nil`?

- A) to free memory
- B) so that the branch is no longer chosen
- C) to cause a panic
- D) to open it again

<details>
<summary>Answer</summary>


**B.** A closed channel is always ready and gives zeros. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Both channels are full. Which one will `select` read?

- A) the first in the text
- B) a random one
- C) the one with the larger buffer
- D) both

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A common deadline is 5 seconds, and the loop has `case <-time.After(5 * time.Second)`. What is the mistake?

<details>
<summary>Answer</summary>


A new timer is created at every step: the time is counted from the last event. The channel has to be created before the loop. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How to wake 50 waiting goroutines in one action?

- A) send 1 value
- B) close the channel
- C) `runtime.Gosched()`
- D) enlarge the buffer

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 In `for { select { case <-stop: break … } }` the loop does not stop. Why?

<details>
<summary>Answer</summary>


`break` leaves the `select`. A label or `return` is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is a stream of millions of small numbers through a channel slow?

<details>
<summary>Answer</summary>


Every operation is a lock and possibly a switch of goroutines. Pass them in batches. → [Expert](expert.en.md)


</details>
