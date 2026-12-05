---
title: "Quiz: An HTTP service on Node.js"
lang: en
track: javascript
kind: module
doc: quiz
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: An HTTP service on Node.js

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `req.url` contain on a `node:http` server?

- A) Only the query string
- B) The path and the query string
- C) The full address with the host
- D) Only the path

<details><summary>Answer</summary>

**B.** The full address is built with `new URL`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What status for an unknown path?

- A) 400
- B) 500
- C) 404
- D) 405

<details><summary>Answer</summary>

**C.** 405 — the path exists but the method is unsupported.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is `req`?

- A) A ready body object
- B) A promise
- C) A string
- D) A readable stream

<details><summary>Answer</summary>

**D.** The body is read by chunks.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does port `0` mean in `listen(0)`?

- A) The OS picks a free port
- B) Disabling the server
- C) Port 80
- D) An error

<details><summary>Answer</summary>

**A.** The port is read from `server.address().port`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What status for a body that is too big?

- A) 204
- B) 413
- C) 400
- D) 500

<details><summary>Answer</summary>

**B.** The size must be counted while reading.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `closeIdleConnections()` do?

- A) Closes all connections
- B) Nothing
- C) Closes idle keep-alive connections
- D) Stops the server

<details><summary>Answer</summary>

**C.** `closeAllConnections()` closes all of them.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `keepAliveTimeout` by default?

- A) 60 seconds
- B) 0
- C) 300 seconds
- D) 5 seconds

<details><summary>Answer</summary>

**D.** `headersTimeout` is 60 s, `requestTimeout` 300 s.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What should the client get on an unexpected error?

- A) A generic `500`, the details go to the log
- B) `e.stack`
- C) `e.message`
- D) Nothing

<details><summary>Answer</summary>

**A.** Internal details reveal internals.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What happens on `res.writeHead` after `res.end`?

- A) The connection closes
- B) The error `ERR_HTTP_HEADERS_SENT`
- C) The headers are replaced
- D) Nothing

<details><summary>Answer</summary>

**B.** A response is sent exactly once.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is a long synchronous loop in a handler dangerous?

- A) It breaks headers
- B) It closes the port
- C) It blocks handling of all requests
- D) It increases the response size

<details><summary>Answer</summary>

**C.** Handlers run on a single thread.
→ [Expert theory](expert.en.md)

</details>
