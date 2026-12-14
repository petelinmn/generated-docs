---
title: "Quiz: Configuration, DI and options"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Configuration, DI and options

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many times is a scoped service created in one request with two parameters of its type?

<details><summary>Answer</summary>

Once. → [Basics](basics.en.md)

</details>

## 2. 🟢 What overrides a value from `appsettings.json`?

- A) an environment variable
- B) the default value in the class
- C) nothing

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Is a transient the same for two parameters?

<details><summary>Answer</summary>

No, two different ones. → [Basics](basics.en.md)

</details>

## 4. 🟡 Which options interface reports changes?

<details><summary>Answer</summary>

`IOptionsMonitor<T>`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 When will an application with wrong settings and `ValidateOnStart` fail?

<details><summary>Answer</summary>

At startup. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
app.MapPost("/send", (HttpContext context) =>
{
    _ = Task.Run(async () => { await Task.Delay(1000); Log(context.Request.Path); });
    return Results.Accepted();
});
```

<details><summary>Answer</summary>

`HttpContext` is used after the request has finished. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you tell two implementations of an interface apart?

<details><summary>Answer</summary>

Keyed services. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you get a service outside a request?

<details><summary>Answer</summary>

Create a scope. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 In the `Holder` example, is `held` equal to `current` on the second request?

<details><summary>Answer</summary>

No: `held` remains from the first request. → [Expert](expert.en.md)

</details>

## 10. 🔴 Where is scope validation on by default?

<details><summary>Answer</summary>

In Development. → [Expert](expert.en.md)

</details>

## 11. 🔴 Will the container dispose an instance passed to `AddSingleton(instance)`?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>
