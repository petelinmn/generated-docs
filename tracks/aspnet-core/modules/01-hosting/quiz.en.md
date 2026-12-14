---
title: "Quiz: hosting and application startup"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: hosting and application startup

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where are services registered?

- A) after `app.Run()`
- B) in `builder.Services` before `Build`
- C) in a request handler
- D) in `launchSettings.json`

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which environment if the variable is not set?

- A) `Development`
- B) `Staging`
- C) `Production`

<details><summary>Answer</summary>

**C.** → [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does port `0` in an address mean?

<details><summary>Answer</summary>

Pick any free port. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 `Greeting` is set in `appsettings.json` and in an environment variable. Which wins?

<details><summary>Answer</summary>

The environment variable. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 How do you name the variable for the key `Logging:LogLevel:Default`?

<details><summary>Answer</summary>

`Logging__LogLevel__Default`. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens to a request running at the moment of `StopAsync`?

<details><summary>Answer</summary>

It completes if it fits into the shutdown timeout. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What comes first: a hosted service's `StartAsync` or `ApplicationStarted`?

<details><summary>Answer</summary>

The service's `StartAsync`. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Find the error

```csharp
var app = builder.Build();
app.Run();
app.MapGet("/", () => "Hello");
```

<details><summary>Answer</summary>

`Run` blocks until shutdown, so the endpoint is registered too late. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What to choose for a small Native AOT service?

<details><summary>Answer</summary>

`CreateSlimBuilder`. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Can the environment be changed after `CreateBuilder`?

<details><summary>Answer</summary>

No, `UseEnvironment` throws `NotSupportedException`; it is set in `WebApplicationOptions`. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does `Configuration["missing"]` return?

<details><summary>Answer</summary>

`null`. → [Expert theory](expert.en.md)

</details>
