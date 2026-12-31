---
title: "Exercises: 14 · Design review and alternatives"
lang: en
track: rest
kind: module
doc: exercises
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 14 · Design review and alternatives

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. The exercises use the servers from the [basics](basics.en.md).

## 1. 🟢 Rewrite the addresses

**Task:** `POST /createOrder`, `GET /getOrderById?id=5`, `POST /updateOrderComment`.

<details><summary>Hint</summary>

The verb is the method.

</details>

<details><summary>Solution</summary>

`POST /orders`, `GET /orders/5`, `PATCH /orders/5`.

</details>

## 2. 🟡 Review a description

**Task:** find three problems: `GET /users/{id}/password` returns the password; `GET /logs` returns all records; errors are `200 {"ok": false}`.

<details><summary>Hint</summary>

Data, growth, semantics.

</details>

<details><summary>Solution</summary>

A password must be neither returned nor stored in recoverable form — remove the address (blocker). Pages and permissions for the log are needed. Errors must have `4xx`/`5xx` codes and Problem Details.

</details>

## 3. 🔴 Errors in the fixed server

**Task:** make `POST /orders` answer in the Problem Details format.

<details><summary>Hint</summary>

Override `send_error`.

</details>

<details><summary>Solution</summary>

```python
    def send_error(self, code, message=None, explain=None):
        self.close_connection = True
        self.problem(code, self.responses[code][0])
```

The response becomes `501` in `application/problem+json`, and the connection closes after it. The complete solution is a `do_POST` method answering `405` with `Allow: GET`.

</details>
