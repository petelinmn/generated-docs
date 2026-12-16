---
title: "Exercises: user interface"
lang: en
track: unity
kind: module
doc: exercises
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
status: draft
updated: 2026-12-16
---

# Exercises: user interface

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A score

Update the score on an event.

<details><summary>Hint</summary>

An event.

</details>

<details><summary>Solution</summary>

```csharp
void OnEnable() => score.Changed += Show;
void OnDisable() => score.Changed -= Show;
void Show(int value) => label.text = $"Score: {value}";
```

</details>

## 2. Safe area

How to account for a screen cutout?

<details><summary>Hint</summary>

`Screen.safeArea`.

</details>

<details><summary>Solution</summary>

Set the panel anchors by the shares of `safeArea` relative to the screen size and update on orientation change.

</details>

## 3. A menu

Make a quit button in UI Toolkit.

<details><summary>Hint</summary>

`clicked`.

</details>

<details><summary>Solution</summary>

```csharp
root.Q<Button>("quit").clicked += Application.Quit;
```

</details>
