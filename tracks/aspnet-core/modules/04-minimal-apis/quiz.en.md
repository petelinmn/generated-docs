---
title: "Quiz: Minimal APIs"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Minimal APIs

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where does `string? q` come from in `MapGet("/items/{id}", (int id, string? q) => ...)`?

- A) the route
- B) the query string
- C) the body

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does a request without the required `int page` get?

<details><summary>Answer</summary>

`400`. → [Basics](basics.en.md)

</details>

## 3. 🟢 With what `Content-Type` is `() => "plain"` sent?

<details><summary>Answer</summary>

`text/plain`. → [Basics](basics.en.md)

</details>

## 4. 🟡 What does `Find(2).Result.GetType().Name` print in the `TypedResults` example?

<details><summary>Answer</summary>

`NotFound`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What does a filter see that middleware does not?

- A) headers
- B) the bound handler arguments
- C) the response status

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
var repo = app.Services.GetRequiredService<OrderRepository>(); // scoped
app.MapGet("/orders", () => repo.All());
```

<details><summary>Answer</summary>

A scoped service is taken from the root provider and captured for the whole lifetime. It should be a handler parameter. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you make your own type a query string parameter?

<details><summary>Answer</summary>

Add a static `TryParse`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `[AsParameters]` do?

<details><summary>Answer</summary>

Binds the properties of a type as separate parameters. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does an endpoint with two body parameters answer?

<details><summary>Answer</summary>

`500`. → [Expert](expert.en.md)

</details>

## 10. 🔴 The status for a `Content-Type: text/plain` body when JSON is expected?

<details><summary>Answer</summary>

`415`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Where are C# union types not supported?

<details><summary>Answer</summary>

In binding from the route, query string, headers and forms. → [Expert](expert.en.md)

</details>
