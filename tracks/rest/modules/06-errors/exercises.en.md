---
title: "Exercises: 06 · Errors"
lang: en
track: rest
kind: module
doc: exercises
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 06 · Errors

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve it yourself before opening the hints. Exercises 2 and 3 run on the server from [basics](basics.en.md).

## 1. 🟢 Compose an error body

**Task:** a customer cancels the already shipped order 17. Write the response: status and body.

<details><summary>Hint</summary>

The state of the resource is in the way.

</details>

<details><summary>Solution</summary>

```text
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{"type": "https://api.tea.example/problems/order-already-shipped",
 "title": "Order already shipped", "status": 409,
 "instance": "/orders/17", "shippedAt": "2026-12-30T08:00:00Z"}
```

From the type the client understands that it should offer a return, not repeat the cancellation.

</details>

## 2. 🟡 Remove the 500

**Task:** a list instead of a product name must give `422`.

<details><summary>Hint</summary>

Check the type before the dictionary lookup.

</details>

<details><summary>Solution</summary>

```python
        product = order.get("product")
        if not isinstance(product, str) or product not in stock:
            errors.append({"pointer": "#/product", "detail": "unknown product"})
```

The order matters: with a non-string value the second part of the condition is not evaluated.

</details>

## 3. 🔴 Library errors in the same format

**Task:** `GET /orders` must return `501` in the Problem Details format.

<details><summary>Hint</summary>

`BaseHTTPRequestHandler` builds its errors in the `send_error` method.

</details>

<details><summary>Solution</summary>

```python
    def send_error(self, code, message=None, explain=None):
        self.close_connection = True
        self.send_body(code, "application/problem+json",
                       {"type": "about:blank", "title": self.responses[code][0], "status": code})
```

`message` deliberately does not get into the response: it may contain fragments of the request. The connection is closed because the request body may have been left unread.

</details>
