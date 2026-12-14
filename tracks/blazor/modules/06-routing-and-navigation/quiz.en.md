---
title: "Quiz: routing"
lang: en
track: blazor
kind: module
doc: quiz
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: routing

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 How do you declare a page?

<details><summary>Answer</summary>

With the `@page "/path"` directive. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `/products/abc` show with the route `{Id:int}`?

<details><summary>Answer</summary>

The "not found" page: the route does not match. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where does the page appear in a layout?

<details><summary>Answer</summary>

Where `@Body` stands. → [Basics](basics.en.md)

</details>

## 4. 🟢 Why is the root `NavLink` active on every page?

<details><summary>Answer</summary>

`Match="NavLinkMatch.All"` is missing. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `Path` get at `/docs/a/b` with `{*Path}`?

<details><summary>Answer</summary>

`a/b`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `replace: true` do?

<details><summary>Answer</summary>

It replaces the current history entry. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `ConfirmExternalNavigation` intercept?

<details><summary>Answer</summary>

Leaving the application: closing the tab, an external link. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What do you do if a record by `Id` is not found?

<details><summary>Answer</summary>

`Navigation.NotFound()`. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```csharp
protected override void OnInitialized() => Navigation.LocationChanged += Changed;
```

<details><summary>Answer</summary>

No unsubscription in `Dispose`: a leak and calls on a removed component. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: pages from a referenced library open on click but give 404 on refresh. Why?

<details><summary>Key points of a good answer</summary>

- The assembly is set on `Router` but not in `AddAdditionalAssemblies` on the server.
- A click is handled by the interactive router, a refresh goes to the server.

</details>
