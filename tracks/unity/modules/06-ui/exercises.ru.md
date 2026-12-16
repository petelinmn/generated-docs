---
title: "Упражнения: интерфейс"
lang: ru
track: unity
kind: module
doc: exercises
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
status: draft
updated: 2026-12-16
---

# Упражнения: интерфейс

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Счёт

Обновляйте счёт по событию.

<details><summary>Подсказка</summary>

Событие.

</details>

<details><summary>Решение</summary>

```csharp
void OnEnable() => score.Changed += Show;
void OnDisable() => score.Changed -= Show;
void Show(int value) => label.text = $"Score: {value}";
```

</details>

## 2. Safe area

Как учесть вырез экрана?

<details><summary>Подсказка</summary>

`Screen.safeArea`.

</details>

<details><summary>Решение</summary>

Задать якоря панели по долям `safeArea` относительно размера экрана и обновлять при смене ориентации.

</details>

## 3. Меню

Соберите кнопку выхода в UI Toolkit.

<details><summary>Подсказка</summary>

`clicked`.

</details>

<details><summary>Решение</summary>

```csharp
root.Q<Button>("quit").clicked += Application.Quit;
```

</details>
