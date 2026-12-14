---
title: "Quiz: the middleware pipeline"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: the middleware pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Links A and B call `next`. What is the output order?

- A) A before, B before, B after, A after
- B) A before, A after, B before, B after
- C) B before, A before, A after, B after

<details><summary>Answer</summary>

**A.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens if `next` is not called?

<details><summary>Answer</summary>

The following links and the endpoint do not execute. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which method creates a terminal link?

- A) `Use`
- B) `Run`
- C) `UseWhen`

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Find the error

```csharp
class Audit(RequestDelegate next, AppDbContext db) { /* db is scoped */ }
```

<details><summary>Answer</summary>

A scoped service in the constructor of middleware that lives for the whole run. Receive it as an `InvokeAsync` parameter. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does `Request.Path` hold inside `Map("/admin", ...)` for `/admin/users`?

<details><summary>Answer</summary>

`/users`; the prefix goes to `PathBase`. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After which method does the request return to the main pipeline?

- A) `Map`
- B) `MapWhen`
- C) `UseWhen`

<details><summary>Answer</summary>

**C.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Can a header be added after the body has been sent?

<details><summary>Answer</summary>

No; use `OnStarting` or set the header earlier. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When is `IMiddleware` middleware created?

<details><summary>Answer</summary>

For every request, from the DI container. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is CORS placed before authentication?

<details><summary>Answer</summary>

A preflight arrives without credentials and must still get an answer. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `app.Run(...)` registered before `MapGet("/")` return for `/`?

<details><summary>Answer</summary>

The answer from `Run`: the request never reaches endpoint execution. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What was removed in .NET 11?

<details><summary>Answer</summary>

The `ConcurrencyLimiter` middleware. → [Expert theory](expert.en.md)

</details>
