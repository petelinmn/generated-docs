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
updated: 2026-12-07
---

# Quiz: 15 · Web services

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `Path<u32>` receives `seven`:

- A) 500
- B) 400, the handler is not called
- C) A panic
- D) 0 is passed

<details><summary>Answer</summary>

**B.** An extractor rejection.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A `POST` without `content-type` to a `Json` handler:

- A) 422
- B) 200
- C) 415
- D) 400

<details><summary>Answer</summary>

**C.** Unsupported media type.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `.route(A).layer(L).route(B)`: what does `L` cover?

- A) `A` and `B`
- B) Only `B`
- C) Nothing
- D) Only `A`

<details><summary>Answer</summary>

**D.** A layer wraps what exists.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `.layer(inner).layer(outer)`: which runs first?

- A) `outer`
- B) `inner`
- C) Both at once
- D) Undefined

<details><summary>Answer</summary>

**A.** The last layer is outermost.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A database error contains a secret detail. It should go:

- A) To the status
- B) To the log, not the response
- C) To the response body
- D) To a header

<details><summary>Answer</summary>

**B.** The client gets a generic message.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Graceful shutdown and a request already running:

- A) It gets 503
- B) It is retried
- C) It completes
- D) It is cut off

<details><summary>Answer</summary>

**C.** Only new ones are refused.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A `String` argument comes before `State`:

- A) A panic
- B) An empty string
- C) It works
- D) It does not compile

<details><summary>Answer</summary>

**D.** The body must be last.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `route("/users/:id", …)` in axum 0.8:

- A) Panics while building
- B) A normal parameter
- C) A literal path
- D) A compile error

<details><summary>Answer</summary>

**A.** Use `{id}`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The client disconnects mid-request:

- A) The server stops
- B) The handler future is cancelled
- C) The handler always finishes
- D) A panic

<details><summary>Answer</summary>

**B.** Do not rely on completion.
→ [Expert theory](expert.en.md)

</details>
