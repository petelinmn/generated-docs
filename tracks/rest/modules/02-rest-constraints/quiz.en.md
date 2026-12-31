---
title: "Quiz: 02 · REST constraints"
lang: en
track: rest
kind: module
doc: quiz
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 02 · REST constraints

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 REST is

- A) a protocol over HTTP
- B) an architectural style
- C) the JSON format
- D) a library

<details><summary>Answer</summary>

**B.** It is a set of constraints; the protocol remains HTTP, the format is not prescribed. → [Basics](basics.en.md)

</details>

## 2. 🟢 What violates statelessness?

- A) an order is stored in a database
- B) the server remembers in memory that the client has moved to payment
- C) a request carries a token
- D) a response is cached

<details><summary>Answer</summary>

**B.** That is session state. An order in a database is resource state. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does max-age=60 mean?

- A) the request must finish within 60 seconds
- B) the response is fresh for 60 seconds
- C) the session lasts 60 seconds
- D) retry after 60 seconds

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 What will the server return?

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: "e0189dc13bfd"'
```

<details><summary>Answer</summary>

```text
HTTP/1.1 304 Not Modified
```

The mark matches the current one, no body is transferred. → [Basics](basics.en.md)

</details>

## 5. 🟡 Which directive forbids saving a response?

- A) `no-cache`
- B) `no-store`
- C) `private`
- D) `max-age=0`

<details><summary>Answer</summary>

**B.** `no-cache` and `max-age=0` require revalidation, `private` limits the set of caches. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 A response depends on Accept-Language. What should be added?

- A) `Vary: Accept-Language`
- B) `Allow: Accept-Language`
- C) `Cache-Control: language`
- D) nothing

<details><summary>Answer</summary>

**A.** Otherwise a cache will serve a copy in another language. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Level 2 of the Richardson model is

- A) one address
- B) resources only
- C) resources, HTTP methods and codes
- D) links in responses

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Select the true statements

- [ ] A) links free the server from checking permissions
- [ ] B) links let the client avoid duplicating transition rules
- [ ] C) without `Cache-Control` a response is never cached
- [ ] D) `private` keeps shared caches from storing a response

<details><summary>Answer</summary>

**B, D.** The server checks everything itself, and a cache may apply a heuristic. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Find the mistake

```text
GET /orders/7 -> Cache-Control: public, max-age=300
```

<details><summary>Answer</summary>

An order is personal: a shared cache may give it to another user. `private` or `no-store` is needed. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Which mark comparison does If-None-Match use?

- A) weak, a list is allowed
- B) strong only
- C) byte comparison of bodies
- D) by date

<details><summary>Answer</summary>

**A.** Strong comparison is required for `If-Match`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: why may the list of orders stay old in a cache after a POST?

<details><summary>Key points of a good answer</summary>

- A cache on the path discards the copy of only the URI that received the unsafe request.
- The list has another URI.
- A short freshness lifetime or mandatory revalidation helps.

</details>
