---
title: "Quiz: routing"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: routing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 There are `/users/{id}` and `/users/me`. Which handles `/users/me`?

- A) the one registered first
- B) `/users/{id}`
- C) `/users/me`
- D) there is an error

<details><summary>Answer</summary>

**C.** A literal is more specific. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 `DELETE /users`, while only `GET` and `POST` are registered. The code?

<details><summary>Answer</summary>

`405 Method Not Allowed`. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `{**path}` capture for `/files/a/b.txt`?

<details><summary>Answer</summary>

`a/b.txt`. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does `/items/abc` return when the only route is `/items/{id:int}`?

<details><summary>Answer</summary>

`404`. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Two routes `/a/{x}` and `/a/{y}`. When does the error happen?

- A) at build time
- B) at start-up
- C) at request time

<details><summary>Answer</summary>

**C.** `AmbiguousMatchException`. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where does `tab` go in `GetPathByName("GetOrder", new { id = 42, tab = "items" })`?

<details><summary>Answer</summary>

Into the query string: `/orders/42?tab=items`. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Find the error

```csharp
app.MapGet("/age/{n:range(18,99)}", (int n) => ...);
```

<details><summary>Answer</summary>

A constraint is used to validate input: a wrong value gives `404` instead of an explanation. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `GetPathByName` return for an unknown name?

<details><summary>Answer</summary>

`null`. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does `/REPORTS/DAILY/` match `/Reports/Daily`?

<details><summary>Answer</summary>

Yes. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `{name}` get from `/u/a%2Fb`?

<details><summary>Answer</summary>

`a%2Fb`: the slash is not decoded. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why is `ShortCircuit` risky?

<details><summary>Answer</summary>

The remaining middleware is skipped, protective one included. → [Expert theory](expert.en.md)

</details>
