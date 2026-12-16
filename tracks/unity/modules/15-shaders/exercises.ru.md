---
title: "Упражнения: шейдеры"
lang: ru
track: unity
kind: module
doc: exercises
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
status: draft
updated: 2026-12-16
---

# Упражнения: шейдеры

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Цвет

Умножьте текстуру на цвет в графе.

<details><summary>Подсказка</summary>

Multiply.

</details>

<details><summary>Решение</summary>

Sample Texture 2D → Multiply с Color → Base Color.

</details>

## 2. Мигание

Как заставить объект пульсировать?

<details><summary>Подсказка</summary>

Time.

</details>

<details><summary>Решение</summary>

Узел Time → Sine → Remap в 0..1 → умножить на Emission.

</details>

## 3. Расчёт

Сколько вариантов дают 5 независимых ключей?

<details><summary>Подсказка</summary>

2^n.

</details>

<details><summary>Решение</summary>

32.

</details>
