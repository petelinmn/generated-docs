---
title: "Quiz: 15 · Web services"
lang: en
track: rust
kind: module
doc: quiz
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-08
---

# Quiz: 15 · Web services

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A `DELETE` to a route that only has `get`:

- A) 500
- B) 405
- C) 404
- D) 400

<details><summary>Answer</summary>

**B.** The path exists, the method does not.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `Path<u32>` receives `seven`:

- A) 0 is passed
- B) 500
- C) 400, the handler is not called
- D) A panic

<details><summary>Answer</summary>

**C.** An extractor rejection.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A `POST` without `content-type` to a `Json` handler:

- A) 400
- B) 422
- C) 200
- D) 415

<details><summary>Answer</summary>

**D.** Unsupported media type.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `.route(A).layer(L).route(B)`: what does `L` cover?

- A) Only `A`
- B) `A` and `B`
- C) Only `B`
- D) Nothing

<details><summary>Answer</summary>

**A.** A layer wraps what exists.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `.layer(inner).layer(outer)`: which runs first?

- A) Undefined
- B) `outer`
- C) `inner`
- D) Both at once

<details><summary>Answer</summary>

**B.** The last layer is outermost.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A database error contains a secret detail. It should go:

- A) To a header
- B) To the status
- C) To the log, not the response
- D) To the response body

<details><summary>Answer</summary>

**C.** The client gets a generic message.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Graceful shutdown and a request already running:

- A) It is cut off
- B) It gets 503
- C) It is retried
- D) It completes

<details><summary>Answer</summary>

**D.** Only new ones are refused.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A `String` argument comes before `State`:

- A) It does not compile
- B) A panic
- C) An empty string
- D) It works

<details><summary>Answer</summary>

**A.** The body must be last.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `route("/users/:id", …)` in axum 0.8:

- A) A compile error
- B) Panics while building
- C) A normal parameter
- D) A literal path

<details><summary>Answer</summary>

**B.** Use `{id}`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The client disconnects mid-request:

- A) A panic
- B) The server stops
- C) The handler future is cancelled
- D) The handler always finishes

<details><summary>Answer</summary>

**C.** Do not rely on completion.
→ [Expert theory](expert.en.md)

</details>
