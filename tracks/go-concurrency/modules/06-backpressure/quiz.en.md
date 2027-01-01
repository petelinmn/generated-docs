---
title: "Quiz: 06 · Backpressure"
lang: en
track: go-concurrency
kind: module
doc: quiz
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Backpressure

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 500 orders per second come, 300 are processed. Does a buffer of 10,000 help?

- A) yes, forever
- B) it fills in 50 seconds
- C) it speeds up processing
- D) it reduces the flow

<details>
<summary>Answer</summary>


**B.** 10,000 / 200. → [Basics](basics.en.md)


</details>

## 2. 🟢 The source is reading a file. What to do with a full queue?

- A) wait
- B) drop the line
- C) return 503
- D) increase the buffer

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A client personally exceeded their limit. The status code?

- A) 500
- B) 503
- C) 429
- D) 404

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `default` do in a `select` with a send?

- A) waits
- B) runs if there is no place
- C) closes the channel
- D) doubles the buffer

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is an answer in 30 seconds worse than an instant refusal?

<details>
<summary>Answer</summary>


The client has already left or repeated the request, and the resources are spent. → [Basics](basics.en.md)


</details>

## 6. 🟡 `rate.NewLimiter(10, 50)`. How many requests pass at once after idleness?

- A) 10
- B) 50
- C) 60
- D) 1

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A dependency became 10 times slower. Which limit reduces the flow to it by itself?

- A) a rate limit
- B) a limit of simultaneous requests
- C) both
- D) none

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Limiters by IP are kept in a `map` and are not removed. What does it threaten?

- A) nothing
- B) growth of memory, including a deliberate one
- C) a compilation error
- D) the loss of limits

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Three levels of services repeat a failed call 3 times each. How many requests does the last one get?

<details>
<summary>Answer</summary>


Up to 27. Retries should be in one place. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The processing takes 10 ms, the load is 90%. The average time in the M/M/1 model?

- A) 11 ms
- B) 19 ms
- C) 100 ms
- D) 900 ms

<details>
<summary>Answer</summary>


**C.** 10 / (1 − 0.9). → [Expert](expert.en.md)


</details>

## 11. 🔴 Why does an adaptive limit grow only when it is full?

<details>
<summary>Answer</summary>


Otherwise it grows in a quiet time without a check and does not protect in a burst. → [Expert](expert.en.md)


</details>

## 12. 🔴 A window "100 requests per minute". How many can pass in two seconds?

<details>
<summary>Answer</summary>


Up to 200: the end of one window and the beginning of the next. → [Expert](expert.en.md)


</details>
