---
title: "Quiz: Caching"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Caching

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where does `IMemoryCache` keep data?

<details><summary>Answer</summary>

In process memory. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does output caching cache?

<details><summary>Answer</summary>

A whole response. → [Basics](basics.en.md)

</details>

## 3. 🟢 Find the bug

```csharp
cache.Set("profile", currentUserProfile);
```

<details><summary>Answer</summary>

The key is shared by all users and there is no lifetime. → [Basics](basics.en.md)

</details>

## 4. 🟡 How many times will `HybridCache` build a value for 20 simultaneous requests?

<details><summary>Answer</summary>

Once. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What does a request with a matching `If-None-Match` get?

- A) `200`
- B) `304`
- C) `412`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you remove responses from the output cache after a change?

<details><summary>Answer</summary>

`EvictByTagAsync`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which header for personal data?

<details><summary>Answer</summary>

`Cache-Control: private` or `no-store`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What becomes the second level of `HybridCache`?

<details><summary>Answer</summary>

A registered `IDistributedCache`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Is a request with `Authorization` cached by default?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 10. 🔴 Does `IMemoryCache.GetOrCreateAsync` protect against a stampede?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 11. 🔴 Does `no-cache` forbid storing?

<details><summary>Answer</summary>

No, it requires revalidation. → [Expert](expert.en.md)

</details>
