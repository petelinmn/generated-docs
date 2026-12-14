---
title: "Quiz: the first app and render modes"
lang: en
track: blazor
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Quiz: the first app and render modes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a component without a render mode do?

- A) Runs in the browser
- B) Is rendered to HTML on the server and does not react to events
- C) Opens a SignalR connection
- D) Is not rendered

<details><summary>Answer</summary>

**B.** This is Static SSR: one pass per request. A is WebAssembly, C is Interactive Server. → [Basics](basics.en.md)

</details>

## 2. 🟢 Find the bug

```razor
<button @onclick="Increment()">+</button>
```

<details><summary>Answer</summary>

A call is given instead of a method. It must be `@onclick="Increment"` or `@onclick="() => Increment()"`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where does C# run in the `InteractiveServer` mode?

- A) In the browser
- B) On the server
- C) In a Service Worker
- D) Half here, half there

<details><summary>Answer</summary>

**B.** The browser only has the DOM and a script, events travel over SignalR. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `<h1>Hello, @Name!</h1>` show if `Name` is `<b>`?

<details><summary>Answer</summary>

The text `Hello, <b>!` literally: values are HTML-encoded, no tag appears. → [Basics](basics.en.md)

</details>

## 5. 🟡 Select all correct statements about prerendering

- [ ] A) The user sees HTML before interactivity starts
- [ ] B) The interactive start uses the same component instance
- [ ] C) `RendererInfo.IsInteractive` is `false` during prerendering
- [ ] D) Prerendering can be turned off

<details><summary>Answer</summary>

**A, C, D.** B is wrong: a new instance is created. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the prerendered page show?

```razor
<p>@RendererInfo.Name @RendererInfo.IsInteractive</p>
```

The component is used with `@rendermode="InteractiveServer"`; the question is about the first HTML response.

<details><summary>Answer</summary>

```text
Static False
```

The first response is produced by the static renderer; after connecting it becomes `Server True`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does the Auto mode behave?

- A) Always WebAssembly
- B) The first visit is Server while WebAssembly downloads; then the browser
- C) Chooses by network speed on every click
- D) Switches in the middle of a session

<details><summary>Answer</summary>

**B.** The mode is chosen when the component starts and does not change while it lives. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What happens?

```razor
<Box @rendermode="InteractiveServer" Factory="() => 1" />
```

<details><summary>Answer</summary>

`InvalidOperationException`: a delegate cannot be serialized across a render mode boundary. → [Expert](expert.en.md)

</details>

## 9. 🔴 On .NET 11 a static page passes a button through `ChildContent` into an interactive `Box`. What happens when you click it?

<details><summary>Answer</summary>

Nothing: the fragment is passed as ready markup, the handler belongs to the static page. There is no error. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

An app started with `dotnet bin/.../app.dll` shows pages, but nothing is clickable. How do you investigate?

<details><summary>Key points of a good answer</summary>

- Open Network: `_framework/blazor.web.js` answers with an error.
- Cause: the Production environment and an unpublished build — static web assets are not wired up.
- Fix: `dotnet run` for development, `dotnet publish` to run it.

</details>
