---
title: "Quiz: Authorization"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 10-authorization
part: 2
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Authorization

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Is an endpoint without rules closed?

<details><summary>Answer</summary>

No, unless a fallback policy is set. → [Basics](basics.en.md)

</details>

## 2. 🟢 A signed-in user without the needed role gets

- A) `401`
- B) `403`
- C) `404`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you open an endpoint inside a protected group?

<details><summary>Answer</summary>

`AllowAnonymous()`. → [Basics](basics.en.md)

</details>

## 4. 🟡 Where do you check the owner of a document?

<details><summary>Answer</summary>

After loading the document or right in the data query. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What should a handler do if the condition is not met?

<details><summary>Answer</summary>

Usually nothing: do not call `Succeed`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
app.MapGet("/orders/{id}", (int id, Db db) => db.Orders.Find(id)).RequireAuthorization();
```

<details><summary>Answer</summary>

Any signed-in user reads other people's orders (IDOR). → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the fallback policy apply to?

<details><summary>Answer</summary>

To endpoints without authorization metadata. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where do you take the current user's identifier from?

<details><summary>Answer</summary>

From claims. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What wins: `[Authorize]` on an endpoint or `AllowAnonymous` on the group?

<details><summary>Answer</summary>

`AllowAnonymous`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Two handlers: `Succeed` and `Fail`. The outcome?

<details><summary>Answer</summary>

Denial. → [Expert](expert.en.md)

</details>

## 11. 🔴 What does `Roles = "a,b"` mean?

<details><summary>Answer</summary>

Any of the roles is enough. → [Expert](expert.en.md)

</details>
