---
title: "Quiz: 08 · Testing concurrent code"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Testing concurrent code

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How much real time does `time.Sleep(24 * time.Hour)` take in a bubble where nobody else works?

- A) a day
- B) almost none
- C) a minute
- D) the test fails

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `synctest.Wait()` do?

- A) waits for all goroutines to end
- B) waits until the other goroutines stop in waiting
- C) waits for a second
- D) stops goroutines

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A test with an unprotected counter passes. What does it prove?

- A) there is no race
- B) nothing: a collision just did not happen
- C) the counter is atomic
- D) Go protects `int`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How to turn on the race detector?

- A) `go vet -race`
- B) `go test -race`
- C) `go build -check`
- D) it is always on

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A test fails once in a hundred runs. Why not just rerun it?

<details>
<summary>Answer</summary>


It is usually a race or a guess about time: the same error may be in the production code. → [Basics](basics.en.md)


</details>

## 6. 🟡 A goroutine waiting for a channel is left in a bubble. What happens?

- A) the test passes
- B) the test fails with a message about a deadlock
- C) the goroutine is killed silently
- D) the test hangs forever

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is there a `start` channel in a stress test?

- A) for the order
- B) so that the goroutines begin at once and collide more often
- C) to wait for the end
- D) to limit their number

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is checked when there are too many interleavings?

- A) each one separately
- B) a property that is true in any order
- C) only the first one
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to get "the cancellation came during the payment" in a test?

<details>
<summary>Answer</summary>


A fake bank waits on a channel; `Wait`, the cancellation, then release the bank. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Which waiting does not let the clock of a bubble jump?

- A) `time.Sleep`
- B) reading a channel from the bubble
- C) reading a real socket
- D) `WaitGroup.Wait`

<details>
<summary>Answer</summary>


**C.** → [Expert](expert.en.md)


</details>

## 11. 🔴 The detector is silent, and the stock became negative. How is it possible?

<details>
<summary>Answer</summary>


A logical race: the check and the change are protected separately. → [Expert](expert.en.md)


</details>

## 12. 🔴 Two accesses to a variable happened a second apart. Can it be a race?

<details>
<summary>Answer</summary>


Yes, if there is no ordering event between them: the detector judges by order and not by time. → [Expert](expert.en.md)


</details>
