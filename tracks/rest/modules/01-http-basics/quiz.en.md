---
title: "Quiz: 01 · HTTP for APIs"
lang: en
track: rest
kind: module
doc: quiz
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 01 · HTTP for APIs

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What separates headers from the body in HTTP/1.1?

- A) an empty line
- B) a `Body` header
- C) a curly brace
- D) a separate connection

<details><summary>Answer</summary>

**A.** That is how a text message is built. The other options do not exist in the protocol. → [Basics](basics.en.md)

</details>

## 2. 🟢 A product was created successfully. Which response is best?

- A) `200` without headers
- B) `201` with `Location`
- C) `204`
- D) `302`

<details><summary>Answer</summary>

**B.** `201` reports a new resource, `Location` says where it is. `204` gives the client no body, `302` is a redirect. → [Basics](basics.en.md)

</details>

## 3. 🟢 What will the learning server answer to this request?

```bash
curl -i -X POST http://127.0.0.1:8765/products -d 'name=Puer&price=900'
```

<details><summary>Answer</summary>

```text
HTTP/1.1 415 Unsupported Media Type
```

`-d` declares the body as form data, and the server accepts only JSON. The price in the request changes nothing. → [Basics](basics.en.md)

</details>

## 4. 🟢 It makes sense for a client to repeat the same request unchanged after:

- A) `400`
- B) `404`
- C) `503`
- D) `415`

<details><summary>Answer</summary>

**C.** `5xx` is a server problem and may pass. The others require changing the request. → [Basics](basics.en.md)

</details>

## 5. 🟡 Select all idempotent methods

- [ ] A) `PUT`
- [ ] B) `POST`
- [ ] C) `DELETE`
- [ ] D) `GET`

<details><summary>Answer</summary>

**A, C, D.** Repeating `POST` may create a second resource. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 The response to POST /orders was lost. What is true?

- A) repeating is safe, this is HTTP
- B) the order was certainly not created
- C) without an idempotency key a repetition may create a duplicate
- D) `POST` should be replaced with `GET`

<details><summary>Answer</summary>

**C.** The client does not know whether the request arrived. `GET` must not change state. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which header is required in a 405 response?

- A) `Location`
- B) `Allow`
- C) `Retry-After`
- D) `Accept`

<details><summary>Answer</summary>

**B.** It lists the permitted methods. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the QUERY method give compared with POST /search?

- A) it is faster on the server
- B) a request body while keeping safety and idempotency
- C) body encryption
- D) no body

<details><summary>Answer</summary>

**B.** Intermediaries and clients know that the request only reads and can be repeated. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 The server returned code 471, the client does not know it. How to handle it?

- A) as success
- B) as `400`
- C) as `500`
- D) drop the connection

<details><summary>Answer</summary>

**B.** An unknown code is treated as the `x00` of its class. → [Expert](expert.en.md)

</details>

## 10. 🔴 Find the mistake

```text
HTTP/1.1 200 OK
Content-Type: application/json

{"success": false, "error": "product not found"}
```

<details><summary>Answer</summary>

The error is hidden in a successful response: monitoring, caches and clients will consider the request successful. A `404` with the same description in the body is needed. → [Basics](basics.en.md)

</details>

## 11. 🟡 401 means:

- A) the action is forbidden for this user
- B) there are no valid credentials
- C) the resource was not found
- D) too many requests

<details><summary>Answer</summary>

**B.** Prohibition has `403`, a limit has `429`. → [Advanced](advanced.en.md)

</details>

## 12. 🔴 Open question: a client gets 404 on a repeated DELETE. How to handle it?

<details><summary>Key points of a good answer</summary>

- The state on the server is already what the client wanted.
- On a retry after a dropped connection `404` can be counted as success.
- The behaviour is worth describing in the API documentation.

</details>
