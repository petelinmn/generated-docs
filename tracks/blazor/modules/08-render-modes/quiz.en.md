---
title: "Quiz: render modes"
lang: en
track: blazor
kind: module
doc: quiz
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: render modes

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 In which mode does `@onclick` not work?

<details><summary>Answer</summary>

Static SSR. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does WebAssembly need?

<details><summary>Answer</summary>

A client project and downloading the runtime and assemblies into the browser. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is `RendererInfo.IsInteractive` during prerendering?

<details><summary>Answer</summary>

`false`. → [Basics](basics.en.md)

</details>

## 4. 🟡 What is in the HTML with `prerender: false`?

<details><summary>Answer</summary>

Only the component marker. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Which mode for an offline application?

<details><summary>Answer</summary>

WebAssembly. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Is `AssignedRenderMode` known during prerendering?

<details><summary>Answer</summary>

Yes. → [Advanced](advanced.en.md)

</details>

## 7. 🔴 What happens?

```razor
<Child OnDone="Done" @rendermode="InteractiveServer" />
```

on a static page, where `OnDone` is an `Action`.

<details><summary>Answer</summary>

A serialization error, a 500 response. → [Expert](expert.en.md)

</details>

## 8. 🔴 Can a cascading value go from a static layout into an island?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 9. 🔴 What happens to a button in `ChildContent` passed into an interactive component from a static page?

<details><summary>Answer</summary>

It is shown but does not react. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: an Auto component works on the first visit and fails on the second. Why?

<details><summary>Key points of a good answer</summary>

- The second visit runs on WebAssembly.
- The service is registered on the server only, or the code uses server resources.

</details>
