---
title: "Quiz: Integration testing"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Integration testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an API integration test check?

<details><summary>Answer</summary>

Routes, middleware, binding and serialization together. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which package is `WebApplicationFactory` from?

<details><summary>Answer</summary>

`Microsoft.AspNetCore.Mvc.Testing`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Is a free port needed?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟡 Two registrations of an interface: which wins?

<details><summary>Answer</summary>

The last one. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What is the most reliable replacement for a real database?

- A) a dictionary
- B) the InMemory provider
- C) the same DBMS in a container

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
await Task.Delay(2000); // wait for the background job
Assert.Single(repository.Processed);
```

<details><summary>Answer</summary>

The test is flaky and slow: a completion signal or waiting with a condition is needed. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What do you turn off to see `302`?

<details><summary>Answer</summary>

`AllowAutoRedirect`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where must a test authentication scheme live?

<details><summary>Answer</summary>

Only in the test project. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is `RemoteIpAddress` in `TestServer`?

<details><summary>Answer</summary>

`null`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Why may a setting from a test not apply?

<details><summary>Answer</summary>

The application read it before the test added it. → [Expert](expert.en.md)

</details>

## 11. 🔴 What is needed for a browser test?

<details><summary>Answer</summary>

A real port: Kestrel. → [Expert](expert.en.md)

</details>
