---
title: "Quiz: 06 · Sagas"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Sagas

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a compensation?

- A) a rollback of a neighbour's database
- B) an action that undoes a step in meaning
- C) a repeat of a step
- D) a discount for the customer

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The third step refused. In which order to undo?

- A) 1, 2
- B) 2, 1
- C) 3, 2, 1
- D) in any

<details>
<summary>Answer</summary>


**B.** The third was not done, there is nothing to undo. → [Basics](basics.en.md)


</details>

## 3. 🟢 The bank did not answer in 5 seconds. Is it a refusal?

<details>
<summary>Answer</summary>


No: it is unknown whether it took the money. Repeat with the same key or ask for the state. → [Basics](basics.en.md)


</details>

## 4. 🟢 When to send the letter "the order is accepted"?

- A) as the first step
- B) as the last one
- C) in parallel with the payment
- D) before the reservation

<details>
<summary>Answer</summary>


**B.** A letter cannot be undone. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why `context.WithoutCancel` when undoing?

<details>
<summary>Answer</summary>


The original context may be cancelled, and the compensations have to be finished. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why is the call first and the record of the state second?

<details>
<summary>Answer</summary>


A fall between them leads to a repeat and not to a skip; a repeat is safe thanks to the key. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 An undo step fails. What to do?

- A) forget it
- B) repeat and alert
- C) start the saga anew
- D) delete the record

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When is an orchestrator better?

- A) two services, one event
- B) four steps with undoing
- C) spreading news
- D) never

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A copy took a saga and fell. Who goes on?

<details>
<summary>Answer</summary>


Another copy when the lease (`next_run`) expires. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `Reserve` came after `Release` of the same order. What should the warehouse do?

<details>
<summary>Answer</summary>


Refuse: the cancellation is remembered. → [Expert](expert.en.md)


</details>

## 11. 🔴 How is "set aside" better than "written off" in the first step?

- A) faster
- B) others see the truth, and undoing simply removes the reservation
- C) no database is needed
- D) it is not

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 May the state `release` be removed from the table of transitions?

<details>
<summary>Answer</summary>


Only when the database has no sagas in this state, otherwise they get stuck. → [Expert](expert.en.md)


</details>
