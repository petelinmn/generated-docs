---
title: "Quiz: 10 · Security"
lang: en
track: rest
kind: module
doc: quiz
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Security

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A request without a token gets:

- A) `400`
- B) `401`
- C) `403`
- D) `404`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Alice requests Bob's order on the training server:

- A) `200`
- B) `401`
- C) `404`
- D) `500`

<details><summary>Answer</summary>

**C.** → [Basics](basics.en.md)

</details>

## 3. 🟢 And Bob's invoice?

<details><summary>Answer</summary>

`200` with the data: the owner check is forgotten. → [Basics](basics.en.md)

</details>

## 4. 🟢 What is a bearer token?

<details><summary>Answer</summary>

Anyone who presents it gets access. → [Basics](basics.en.md)

</details>

## 5. 🟡 Select what is true about CORS

- [ ] A) it restricts the browser
- [ ] B) it restricts `curl`
- [ ] C) a preflight is `OPTIONS`
- [ ] D) `*` may be used with credentials

<details><summary>Answer</summary>

**A, C.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which OAuth flow for a server without a user?

<details><summary>Answer</summary>

Client Credentials. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What to check in a JWT besides the signature?

<details><summary>Answer</summary>

`iss`, `aud`, `exp` and an allowed algorithm. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```python
order.update(json.loads(body))  # the caller owns the order
```

<details><summary>Answer</summary>

Mass assignment: `status` or `owner` can be changed. A list of allowed fields is needed. → [Basics](basics.en.md)

</details>

## 9. 🔴 The browser reports a CORS error, but `curl` works. The likely cause?

- A) a wrong `Content-Length`
- B) `OPTIONS` requires a token and gets `401`
- C) no `ETag`
- D) HTTP/1.1

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 10. 🔴 What is `Vary: Origin` for?

<details><summary>Answer</summary>

So that a cache does not hand a permission issued to one origin to another. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: how not to forget the owner check?

<details><summary>Key points of the answer</summary>

- Data access only through a function with the user as a parameter.
- Deny by default.
- "Other user" tests for all addresses.

</details>
