---
title: "Quiz: Controls and content"
lang: en
track: wpf
kind: module
doc: quiz
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Controls and content

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is in `Content` of `<Button Content="Pay" />`?

- A) `TextBlock`
- B) `String`
- C) `Run`
- D) `char[]`

<details><summary>Answer</summary>

**B.** A `TextBlock` is created in the visual tree, while `Content` holds a string. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does a button show when `Content` is an `Order` object without `ToString` or a template?

<details><summary>Answer</summary>

`OrderDesk.Order`. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you group radio buttons from different panels?

- A) `Tag`
- B) `GroupName`
- C) `x:Name`
- D) `IsThreeState`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 `Slider Maximum="10"`, code assigns `Value = 25`. The result?

- A) 25
- B) 10
- C) 1
- D) an exception

<details><summary>Answer</summary>

**B.** The value is coerced into the range. → [Basics](basics.en.md)

</details>

## 5. 🟢 Find the bug

```csharp
if (GiftBox.IsChecked) { }
```

<details><summary>Answer</summary>

It does not compile: the type is `bool?`. Use `GiftBox.IsChecked == true`. → [Basics](basics.en.md)

</details>

## 6. 🟡 `TextBox MaxLength="10"`, code assigns a 17-character string. What is in the box?

<details><summary>Answer</summary>

All 17 characters: the limit applies to user input only. → [Basics](basics.en.md)

</details>

## 7. 🟡 Why does the tab handler fire on a choice in a `ComboBox` inside a tab?

<details><summary>Answer</summary>

`SelectionChanged` bubbles up the tree. Check `e.OriginalSource`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `StatusBox.SelectedIndex` with no selection?

<details><summary>Answer</summary>

`-1`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which column does a `DataGrid` generate for a `bool`?

- A) `DataGridTextColumn`
- B) `DataGridCheckBoxColumn`
- C) `DataGridTemplateColumn`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Select everything that does not derive from `Control`

- [ ] A) `TextBlock`
- [ ] B) `Grid`
- [ ] C) `ListBox`
- [ ] D) `Rectangle`

<details><summary>Answer</summary>

**A, B, D.** → [Expert](expert.en.md)

</details>

## 11. 🔴 Why can't `PasswordBox.Password` be bound?

<details><summary>Key points of a good answer</summary>

- it is not a dependency property;
- so the password is not copied into UI objects without explicit code.

</details>
