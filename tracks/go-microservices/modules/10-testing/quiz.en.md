---
title: "Quiz: 10 · Testing"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Tests of orders and the warehouse are green, together it does not work. What is missing?

- A) coverage
- B) contract tests
- C) logs
- D) a database

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Who checks the contract?

- A) only orders
- B) only the warehouse
- C) both sides
- D) the customer

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does the service need the interface `Stock`?

<details>
<summary>Answer</summary>


In a test a fake is put in its place and gives any answer, even "no connection". → [Basics](basics.en.md)


</details>

## 4. 🟢 The warehouse added a field to the answer. Does the contract break?

- A) yes
- B) no
- C) only in CI
- D) only with gRPC

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Which tests should be the fewest?

- A) with a fake
- B) contract ones
- C) end-to-end ones
- D) with a database

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Why not SQLite instead of PostgreSQL?

<details>
<summary>Answer</summary>


Different SQL, types and locks: the test checks not what works. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `synctest` do with the clock?

- A) speeds it up 10 times
- B) jumps forward when all goroutines are waiting
- C) stops it forever
- D) takes it from the network

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 There is no variable with the database address. What should a test do in CI?

- A) skip
- B) fail
- C) take a fake
- D) wait

<details>
<summary>Answer</summary>


**B.** On a developer's machine, skip. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A test listens on port 8080. What is bad?

<details>
<summary>Answer</summary>


The port may be taken, and tests hinder each other. Port 0 is taken. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A field of an event was renamed. Why does a subscriber not get an error?

<details>
<summary>Answer</summary>


An unknown JSON field is skipped, the needed one stays zero. A sample catches it. → [Expert](expert.en.md)


</details>

## 11. 🔴 A test fails once in 50 runs. What to do?

- A) repeat until green
- B) find the reason or remove it
- C) not look
- D) increase `Sleep`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 What is dangerous about shadow traffic?

<details>
<summary>Answer</summary>


The new version may really charge money or send letters: writing is turned off. → [Expert](expert.en.md)


</details>
