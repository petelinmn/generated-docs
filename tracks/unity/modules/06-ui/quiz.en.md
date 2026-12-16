---
title: "Quiz: user interface"
lang: en
track: unity
kind: module
doc: quiz
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
status: draft
updated: 2026-12-16
---

# Quiz: user interface

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is uGUI?

- A) A style language
- B) Physics
- C) A shader
- D) UI on Canvas objects

<details><summary>Answer</summary>

**D.** The older system.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What sets styles in UI Toolkit?

- A) USS
- B) The browser's CSS files
- C) Materials
- D) Tags

<details><summary>Answer</summary>

**A.** Its own language.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What about the badly pinned element at 2560?

- A) It is centered
- B) It stays far from the right edge
- C) It stretches
- D) It always vanishes

<details><summary>Answer</summary>

**B.** 1300 px.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a dialog stretched by anchors do?

- A) Not visible
- B) Moves off the edge
- C) Its width depends on the screen
- D) Always 200

<details><summary>Answer</summary>

**C.** 10–90%.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many writes with updating on change?

- A) 600
- B) 6
- C) 1
- D) 7

<details><summary>Answer</summary>

**D.** The initial one plus six changes.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why two Canvases?

- A) Fewer rebuilds of the static part
- B) More buttons
- C) For sound
- D) For physics

<details><summary>Answer</summary>

**A.** Isolation.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to find a UI Toolkit element?

- A) `Resources.Load`
- B) `root.Q<Button>("play")`
- C) `GameObject.Find`
- D) `GetComponent`

<details><summary>Answer</summary>

**B.** A query over the tree.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is Raycast Target?

- A) A physics ray
- B) A layer
- C) Whether an element takes pointer hits
- D) The camera's target

<details><summary>Answer</summary>

**C.** Off for decoration.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does `ListView` reuse elements?

- A) For looks
- B) To encrypt
- C) To sort
- D) Not to create thousands of elements

<details><summary>Answer</summary>

**D.** Virtualization.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where to keep game state?

- A) Apart from the UI
- B) In the button text
- C) In the Canvas
- D) In styles

<details><summary>Answer</summary>

**A.** Testability.
→ [Expert](expert.en.md)

</details>
