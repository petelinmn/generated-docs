---
title: "Quiz: 05 · Data and the outbox"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Data and the outbox

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 An order is saved, the service fell before publishing. What does it threaten without an outbox?

- A) the order disappears
- B) the neighbours never learn about the order
- C) the order is created twice
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What is written in one transaction with an order?

- A) a message to the broker
- B) a row in the table `outbox`
- C) a letter to the customer
- D) the stock of the warehouse

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What is the table `processed` for?

<details>
<summary>Answer</summary>


To recognise a repeated message and not to do the work twice. → [Basics](basics.en.md)


</details>

## 4. 🟢 The sender published a message and fell before the mark. What happens?

<details>
<summary>Answer</summary>


It goes once more; the receiver recognises the repeat by the number. → [Basics](basics.en.md)


</details>

## 5. 🟢 The warehouse needs a customer's address from the order service. How to take it?

- A) with a query to the orders table
- B) from an event or through the API
- C) with a common database
- D) from the log

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `SKIP LOCKED` do?

- A) waits for a foreign lock
- B) skips rows taken by another
- C) removes locks
- D) speeds up inserting

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Who creates an idempotency key and when?

<details>
<summary>Answer</summary>


The client, once before the first sending; it sends the same one on a repeat. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A known key came with another amount. What to answer?

- A) the former answer
- B) an error
- C) a new payment
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why does an order keep the price itself and not ask the catalogue?

<details>
<summary>Answer</summary>


The purchase price must not change together with the catalogue, and the order works without the neighbour. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The sender remembers the last number and takes rows with a bigger one. What is lost?

<details>
<summary>Answer</summary>


Rows with a smaller number committed later. → [Expert](expert.en.md)


</details>

## 11. 🔴 Debezium has been standing for the third day. What does it threaten the database with?

- A) a loss of data
- B) the disk filled with the log
- C) locked tables
- D) nothing

<details>
<summary>Answer</summary>


**B.** The replication slot does not let the unread log be removed. → [Expert](expert.en.md)


</details>

## 12. 🔴 Can one rely only on `NOTIFY`?

<details>
<summary>Answer</summary>


No: a call without a listener is lost. Rare polling is needed. → [Expert](expert.en.md)


</details>
