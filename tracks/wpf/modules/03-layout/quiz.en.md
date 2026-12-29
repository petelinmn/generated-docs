---
title: "Quiz: layout"
lang: en
track: wpf
kind: module
doc: quiz
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: layout

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens in the Measure pass?

- A) Elements are drawn
- B) Elements report their desired size
- C) Final rectangles are assigned
- D) XAML is loaded

<details><summary>Answer</summary>

**B.** C is Arrange. → [Basics](basics.en.md)

</details>

## 2. 🟢 A Grid is 600 wide with columns `100`, `Auto` (content 80), `*`, `2*`. Width of the last one?

- A) 200
- B) 280
- C) 300
- D) 420

<details><summary>Answer</summary>

**B.** (600 − 100 − 80) × 2/3 = 280. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where is a `Width=\"100\" Height=\"30\"` button without alignment in a 400×200 Grid?

- A) 0,0
- B) 150,85
- C) 300,170
- D) 200,100

<details><summary>Answer</summary>

**B.** An explicit size with `Stretch` is centred. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does this print in the window constructor after InitializeComponent?

```csharp
Console.WriteLine(Stretch.ActualWidth);
```

<details><summary>Answer</summary>

`0`: layout has not run yet. → [Basics](basics.en.md)

</details>

## 5. 🟢 Select all correct statements

- [ ] A) `DockPanel` depends on the order of elements
- [ ] B) A vertical `StackPanel` limits child height
- [ ] C) `Auto` sizes by content
- [ ] D) `Margin` is space inside the element

<details><summary>Answer</summary>

**A, C.** `StackPanel` does not limit, and `Margin` is outer space.

</details>

## 6. 🟡 Which actions move the neighbour below?

- [ ] A) `Visibility.Hidden`
- [ ] B) `Visibility.Collapsed`
- [ ] C) `RenderTransform`
- [ ] D) `LayoutTransform`

<details><summary>Answer</summary>

**B, D.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: the text does not wrap

```xml
<StackPanel Orientation="Horizontal">
    <TextBlock TextWrapping="Wrap" Text="..." />
</StackPanel>
```

<details><summary>Answer</summary>

A horizontal `StackPanel` gives infinite width. Use a `Grid` cell with `*`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 A 1000-row list in a StackPanel. What happens?

- A) A scrollbar appears
- B) All 1000 containers are created and there is no scrolling
- C) An exception
- D) 10 rows with a scrollbar

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 9. 🟡 How do you align labels in two different Grids?

<details><summary>Answer</summary>

`SharedSizeGroup` + `Grid.IsSharedSizeScope="True"`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does a custom panel override and what must it call on children?

<details><summary>Key points of a good answer</summary>

- `MeasureOverride` and `ArrangeOverride`;
- `child.Measure` and `child.Arrange` for each;
- never return an infinite size.

</details>

## 11. 🔴 `Width=\"50\"`, `MinWidth=\"80\"`, `MaxWidth=\"60\"`. What width?

- A) 50
- B) 60
- C) 80

<details><summary>Answer</summary>

**C.** `MinWidth` is stronger. → [Expert](expert.en.md)

</details>

