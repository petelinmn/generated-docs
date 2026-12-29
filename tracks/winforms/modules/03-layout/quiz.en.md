---
title: "Quiz: Layout"
lang: en
track: winforms
kind: module
doc: quiz
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Layout

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A button must follow the bottom right corner. Which `Anchor`?

<details><summary>Answer</summary>

`Bottom | Right`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Anchor = Left | Right` do?

<details><summary>Answer</summary>

Stretches horizontally. → [Basics](basics.en.md)

</details>

## 3. 🟢 When do you add the `Dock = Fill` control?

- A) first
- B) last

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 4. 🟢 What do you choose for a "label — box" form?

<details><summary>Answer</summary>

`TableLayoutPanel`. → [Basics](basics.en.md)

</details>

## 5. 🟢 How many DPI is 100%?

<details><summary>Answer</summary>

96. → [Basics](basics.en.md)

</details>

## 6. 🟡 How many layout passes do 100 additions give without `SuspendLayout`?

<details><summary>Answer</summary>

100 in the example. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you set a minimum window size?

<details><summary>Answer</summary>

`MinimumSize`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `SystemAware` mean?

<details><summary>Answer</summary>

Sharp at the primary screen's DPI, stretched by Windows on others. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Both `Anchor` and `Dock` are set. Which applies?

<details><summary>Answer</summary>

The one set last. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Which method gives a control's preferred size?

<details><summary>Answer</summary>

`GetPreferredSize`. → [Expert](expert.en.md)

</details>

## 11. 🔴 A form built in code does not scale. What do you check?

<details><summary>Key points of a good answer</summary>

- `AutoScaleDimensions` and `AutoScaleMode`;
- the order `SuspendLayout` — setup — `ResumeLayout`.

</details>
