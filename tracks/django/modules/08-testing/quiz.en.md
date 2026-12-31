---
title: "Quiz: 08 · Testing"
lang: en
track: django
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens to the database after a `TestCase` test?

- A) it is removed as a whole
- B) the changes are rolled back
- C) it stays as it is
- D) all tables are cleared

<details>
<summary>Answer</summary>


**B.** Clearing tables is `TransactionTestCase`. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is `SimpleTestCase` for?

<details>
<summary>Answer</summary>


For checks without a database: they are instant. → [Basics](basics.en.md)


</details>

## 3. 🟢 Does a letter from a test reach a customer?

<details>
<summary>Answer</summary>


No, it gets into `mail.outbox`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `assertContains` check?

<details>
<summary>Answer</summary>


The status 200 and the presence of a text. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why check the number of orders after a wrong form?

<details>
<summary>Answer</summary>


A 400 response does not prove that nothing was written. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does the `db` fixture allow?

<details>
<summary>Answer</summary>


Touching the database with a rollback after the test. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why `Sequence` in a factory?

<details>
<summary>Answer</summary>


Unique values for every object. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why `force_login` and not `login`?

<details>
<summary>Answer</summary>


It spends no time on checking the password hash. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 After an expected `IntegrityError` the test fails on the next query. What to do?

<details>
<summary>Answer</summary>


Wrap the failing action in `transaction.atomic()`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does `Client` check CSRF?

<details>
<summary>Answer</summary>


No, unless `enforce_csrf_checks=True` is given. → [Expert](expert.en.md)


</details>
