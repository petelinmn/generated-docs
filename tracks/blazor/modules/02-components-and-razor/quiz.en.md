---
title: "Quiz: components and Razor"
lang: en
track: blazor
kind: module
doc: quiz
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Quiz: components and Razor

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you output the `@` character in markup?

- A) `\@`
- B) `@@`
- C) `&at;`
- D) `@("@")` and no other way

<details><summary>Answer</summary>

**B.** Doubling escapes it. `@("@")` also works, but it is not the only way. → [Basics](basics.en.md)

</details>

## 2. 🟢 What ends up in the HTML?

```razor
<li class="@(inStock ? "available" : null)">Pen</li>
```

With `inStock = false`.

<details><summary>Answer</summary>

```html
<li>Pen</li>
```

An attribute with a `null` value is not rendered. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where does the markup between component tags go?

- A) To a `Content` property
- B) To the `ChildContent` parameter of type `RenderFragment`
- C) It is always dropped
- D) To `@ref`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `[EditorRequired]` give?

- A) An exception during rendering
- B) The `RZ2012` compiler warning
- C) A default value
- D) Makes the property `required`

<details><summary>Answer</summary>

**B.** It is a build-time hint, not a runtime check. → [Basics](basics.en.md)

</details>

## 5. 🟡 What is the result?

```razor
<input class="form-control" @attributes="Extra" data-owner="Ex03" />
```

`Extra` = `class="mine"`, `data-owner="caller"`.

<details><summary>Answer</summary>

`class="mine"` and `data-owner="Ex03"`: an attribute after `@attributes` wins, one before it is overridden. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements about CSS isolation

- [ ] A) Styles from `X.razor.css` apply only to the markup of `X`
- [ ] B) `::deep` reaches the markup of child components
- [ ] C) It works through Shadow DOM
- [ ] D) A unique attribute is added to elements

<details><summary>Answer</summary>

**A, B, D.** Shadow DOM is not used. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 When is `MarkupString` acceptable?

<details><summary>Answer</summary>

When the markup was built by the application itself or cleaned with a sanitizer. Never user input directly. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does the button show after it is clicked and the parent re-renders?

```razor
<Child Start="10" Note="@renders.ToString()" />
```

`Child` changes its own parameter with `Start++` and shows `@Start`.

<details><summary>Answer</summary>

`10`: `Note` changes, so all parameters are assigned, including `Start`. Without `Note` it would stay `11`. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```razor
@for (var i = 1; i <= 5; i++)
{
    <button @onclick="() => value = i">@i</button>
}
```

<details><summary>Answer</summary>

All lambdas close over one variable `i`, which is `6` after the loop. A copy `var star = i;` is needed. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

There is a list of editable rows; when a middle one is removed, the typed text "moves" to the neighbour. Why and how to fix it?

<details><summary>Key points of a good answer</summary>

- Elements are matched by position (or `@key` is the index).
- `@key` with a stable record identifier is needed.
- Then component state and the DOM node follow the record.

</details>
