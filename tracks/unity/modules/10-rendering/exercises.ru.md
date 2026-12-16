---
title: "Упражнения: рендеринг"
lang: ru
track: unity
kind: module
doc: exercises
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
status: draft
updated: 2026-12-16
---

# Упражнения: рендеринг

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Цвет

Покрасьте один из двух объектов с общим материалом.

<details><summary>Подсказка</summary>

Property block.

</details>

<details><summary>Решение</summary>

```csharp
var block = new MaterialPropertyBlock();
block.SetColor("_BaseColor", Color.green);
renderer.SetPropertyBlock(block);
```

</details>

## 2. LOD

Что настроить дальним деревьям?

<details><summary>Подсказка</summary>

Группа.

</details>

<details><summary>Решение</summary>

`LOD Group` с упрощённой моделью и, на большой дистанции, отключением.

</details>

## 3. Диагностика

Как отличить CPU от GPU?

<details><summary>Подсказка</summary>

Разрешение и Profiler.

</details>

<details><summary>Решение</summary>

Сравнить время CPU и GPU в Profiler; уменьшить разрешение и посмотреть, изменилось ли время кадра.

</details>
