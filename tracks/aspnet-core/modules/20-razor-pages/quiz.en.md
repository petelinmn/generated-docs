---
title: "Quiz: Razor Pages"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Razor Pages

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What makes a `.cshtml` a Razor Pages page?

<details><summary>Answer</summary>

The `@page` directive. → [Basics](basics.en.md)

</details>

## 2. 🟢 What is the address of `Pages/Admin/Users.cshtml`?

<details><summary>Answer</summary>

`/Admin/Users`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which method handles a form submission?

- A) `OnGet`
- B) `OnPost`
- C) `OnSubmit`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟡 What do you return if the model is invalid?

<details><summary>Answer</summary>

`Page()`, to show the errors. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What do you return after a successful change?

<details><summary>Answer</summary>

A redirect. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```cshtml
<div>@Html.Raw(Model.Comment)</div>
```

<details><summary>Answer</summary>

User HTML is executed: XSS. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Does `[BindProperty]` work for GET by default?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a `POST` without an antiforgery token get?

<details><summary>Answer</summary>

`400`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Can you protect only `OnPost` with the `[Authorize]` attribute?

<details><summary>Answer</summary>

No, the attribute applies to the page. → [Expert](expert.en.md)

</details>

## 10. 🔴 What is the handler for `asp-page-handler="Delete"` called?

<details><summary>Answer</summary>

`OnPostDelete`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Which filters work on pages?

<details><summary>Answer</summary>

`IPageFilter` / `IAsyncPageFilter`. → [Expert](expert.en.md)

</details>
