---
title: "Quiz: 14 · Design review and alternatives"
lang: en
track: rest
kind: module
doc: quiz
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 14 · Design review and alternatives

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to check first?

- A) field names
- B) access and data loss
- C) letter case in addresses
- D) the order of JSON fields

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Why is `GET /deleteOrder?id=2` dangerous?

<details><summary>Answer</summary>

Any link following or prefetch deletes the order. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does the submitted server return for an unknown address?

- A) `404`
- B) `200` with `success: false`
- C) `400`
- D) `500`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 Where does the fixed server take the owner from?

<details><summary>Answer</summary>

From the token. → [Basics](basics.en.md)

</details>

## 5. 🟡 What can be checked automatically?

- [ ] A) naming style
- [ ] B) breaking changes
- [ ] C) whether the model fits the client's task
- [ ] D) presence of error descriptions

<details><summary>Answer</summary>

**A, B, D.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which style is natural for calls between your own services with streams?

<details><summary>Answer</summary>

gRPC. → [Basics](basics.en.md)

</details>

## 7. 🟡 What is a typical performance problem of GraphQL?

<details><summary>Answer</summary>

`N+1` and overly complex queries. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```text
GET /orders?userId=42   (server returns orders of user 42 to any signed-in user)
```

<details><summary>Answer</summary>

BOLA: the client decides the owner. → [Expert](expert.en.md)

</details>

## 9. 🔴 Which of these is not a defect?

- A) `404` for another's order
- B) deletion through `GET`
- C) `200` for any error
- D) an unbounded list

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>

## 10. 🔴 Is a `DELETE` answering `204` and then `404` idempotent?

<details><summary>Answer</summary>

Yes: it is about the effect on the server, not the code. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: how to choose between REST, gRPC and GraphQL for a new product?

<details><summary>Key points of the answer</summary>

- Who the clients are and who controls them.
- Whether HTTP caching, streams or field selection are needed.
- Team experience and infrastructure.
- A combination is possible.

</details>
