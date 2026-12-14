---
title: "Quiz: Blazor WebAssembly"
lang: en
track: blazor
kind: module
doc: quiz
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Blazor WebAssembly

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 Where does `Logger.LogInformation` appear in a standalone application?

<details><summary>Answer</summary>

In the browser developer console. → [Basics](basics.en.md)

</details>

## 2. 🟢 May an API key be put into `wwwroot/appsettings.json`?

<details><summary>Answer</summary>

No: the file opens by URL. → [Basics](basics.en.md)

</details>

## 3. 🟢 What executes `HttpClient` in the browser?

<details><summary>Answer</summary>

The `fetch` function, so CORS applies. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does a standalone application need from a server? A. Only serving static files B. SignalR C. A .NET runtime

<details><summary>Answer</summary>

A. SignalR is needed by Interactive Server, and .NET runs in the browser. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `[JSImport]` require of the project?

<details><summary>Answer</summary>

`AllowUnsafeBlocks`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 When is a lazily loaded assembly downloaded?

<details><summary>Answer</summary>

When `LoadAssembliesAsync` is called, in the example on navigating to `/reports`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. `[JSExport]` makes a method callable from JavaScript. B. `[JSImport]` also works in Interactive Server. C. Trimming is on when publishing.

<details><summary>Answer</summary>

A and C. `[JSImport]` exists only in the browser. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `Task.Run` do with a heavy loop in WebAssembly by default?

<details><summary>Answer</summary>

Runs it on the same thread; the UI freezes. → [Expert](expert.en.md)

</details>

## 9. 🔴 What does AOT give and what is the price?

<details><summary>Answer</summary>

Faster computation, a bigger download. → [Expert](expert.en.md)

</details>

## 10. 🔴 The application works locally but fails on serialization after publishing. What do you check?

<details><summary>Answer</summary>

Trimming removed types found by reflection; use the serialization source generator. → [Expert](expert.en.md)

</details>
