---
title: "Quiz: 07 · Resilience"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Resilience

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the timeout of `http.DefaultClient`?

- A) 30 seconds
- B) none
- C) 1 minute
- D) 200 ms

<details>
<summary>Answer</summary>


**B.** The caller sets the limit. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is worth repeating?

- A) 400
- B) 503
- C) 404
- D) "not enough money"

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is there randomness in the pause?

<details>
<summary>Answer</summary>


So that clients that failed together do not return in one instant. → [Basics](basics.en.md)


</details>

## 4. 🟢 The breaker is open. What happens to a call?

- A) it waits
- B) it gets an error at once, the neighbour does not see it
- C) it goes to the neighbour
- D) it is repeated three times

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 The customer has 50 ms left, the call's timeout is 200 ms. How long does the call last?

<details>
<summary>Answer</summary>


No more than 50 ms: the nearest deadline works. → [Basics](basics.en.md)


</details>

## 6. 🟡 How does a 503 of load shedding differ from a 429?

<details>
<summary>Answer</summary>


503 means that the service is overloaded; 429 that this client exceeded its share. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Three links, 3 attempts at each. How many calls reach the broken service?

- A) 3
- B) 9
- C) 27
- D) 6

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The reviews service hung and took all connections. What would have helped?

<details>
<summary>Answer</summary>


A bulkhead: a separate limit of simultaneous calls for every neighbour. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What should a retry do when the breaker is open?

- A) repeat more often
- B) stop
- C) wait an hour
- D) reset the breaker

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 When is hedging harmful?

<details>
<summary>Answer</summary>


When the copies are overloaded or the action cannot be repeated. → [Expert](expert.en.md)


</details>

## 11. 🔴 Why a retry budget if there is a growing pause?

- A) it replaces the pause
- B) it limits the total number of retries in a mass failure
- C) it speeds answers up
- D) for nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 The bank is repaired, and orders do not get up. What to do?

<details>
<summary>Answer</summary>


Drop the outdated queue, suspend retries, let the load in gradually. → [Expert](expert.en.md)


</details>
