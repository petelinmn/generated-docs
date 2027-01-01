---
title: "Quiz: 04 · Message brokers"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Message brokers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 When is publishing considered successful?

- A) after the call of `Publish`
- B) after the confirmation of the broker
- C) when the message is read
- D) in a second

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 When to call `Ack`?

- A) at once on receiving
- B) after the work is saved
- C) once a minute
- D) never

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A service fell after the work but before `Ack`. What happens?

<details>
<summary>Answer</summary>


The message comes once more, the work may be done twice. → [Basics](basics.en.md)


</details>

## 4. 🟢 Two services need all events. How many consumers?

- A) one common
- B) one per service
- C) one per copy
- D) none

<details>
<summary>Answer</summary>


**B.** Copies of one service share one consumer. → [Basics](basics.en.md)


</details>

## 5. 🟢 A message that cannot be parsed came. What to do?

<details>
<summary>Answer</summary>


Set it aside in a separate stream with the reason and close it with `Term`: a repeat does not help. → [Basics](basics.en.md)


</details>

## 6. 🟡 Events of an order come out of order in Kafka. A likely reason?

- A) little memory
- B) different or empty keys
- C) an old version of Go
- D) `acks=all` is on

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is dangerous about the automatic mark in Kafka?

<details>
<summary>Answer</summary>


It may confirm a message that is still being handled; after a failure it is lost. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is the decision to repeat moved to a function?

<details>
<summary>Answer</summary>


It can be tested without a broker and applied to all handlers. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Which name is better for an event?

- A) `CreateOrder`
- B) `orders.created.v1`
- C) `order`
- D) `doStock`

<details>
<summary>Answer</summary>


**B.** A fact, an area and a version. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A stream stores `payments.*`, dead letters go to `payments.dead`. What happens?

<details>
<summary>Answer</summary>


The same consumer reads them again and sets them aside again: an endless circle. → [Expert](expert.en.md)


</details>

## 11. 🔴 A topic has 3 partitions, a service has 5 copies. How many work?

- A) 5
- B) 3
- C) 1
- D) 15

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 Does `WithMsgID` protect from double handling?

<details>
<summary>Answer</summary>


No: only from storing twice when publishing, within the window. → [Expert](expert.en.md)


</details>
