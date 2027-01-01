---
title: "Quiz: 05 · Pipelines"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Pipelines

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a stage do when its input is closed and read?

- A) waits for a new input
- B) closes its output
- C) closes the input once more
- D) calls `cancel`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Four goroutines read one channel. Who gets the value 7?

- A) all four
- B) one of them
- C) the one started first
- D) nobody

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Stages: 1 ms, 50 ms, 2 ms. Which one to speed up?

- A) the first
- B) the second
- C) the third
- D) all equally

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is there a `select` with `ctx.Done()` in sending?

- A) for speed
- B) so that the stage leaves if there is no reader any more
- C) to keep the order
- D) to close the channel

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why do orders go out of order after merging?

<details>
<summary>Answer</summary>


Goroutines finish at different times, and `merge` gives the first ready one. → [Basics](basics.en.md)


</details>

## 6. 🟡 A batch is sent at 100 elements. 40 came at night. What about them?

- A) they leave at once
- B) they wait until the morning: a time limit is needed
- C) they are lost
- D) they leave one by one

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The order of events inside one order of the shop is needed, orders are independent. What to choose?

- A) one goroutine for everything
- B) splitting by the order number
- C) a random distribution
- D) sorting at the end

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The second stage returned an error in `errgroup`. How does the first one learn about it?

- A) it does not
- B) the context of the group is cancelled, and `select` leaves
- C) the channel closes by itself
- D) through a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The drawback of a queue of tickets?

<details>
<summary>Answer</summary>


One slow element delays the output of all the next ones. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A stage: 4 goroutines of 20 ms each. How many elements per second?

- A) 50
- B) 80
- C) 200
- D) 400

<details>
<summary>Answer</summary>


**C.** 4 / 0.02. → [Expert](expert.en.md)


</details>

## 11. 🔴 A receiver sees the same data in two different batches. The reason?

<details>
<summary>Answer</summary>


The sender reused the array of the slice. → [Expert](expert.en.md)


</details>

## 12. 🔴 The buffer between stages was increased from 10 to 10,000. The speed did not grow. Why?

<details>
<summary>Answer</summary>


It is set by the slow stage. Only memory and possible losses at a failure grew. → [Expert](expert.en.md)


</details>
