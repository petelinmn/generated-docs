---
title: "Упражнения: производительность"
lang: ru
track: unity
kind: module
doc: exercises
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
status: draft
updated: 2026-12-16
---

# Упражнения: производительность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Маркер

Отметьте участок для Profiler.

<details><summary>Подсказка</summary>

`ProfilerMarker`.

</details>

<details><summary>Решение</summary>

```csharp
static readonly ProfilerMarker Ai = new("AI.Think");
using (Ai.Auto()) Think();
```

</details>

## 2. По кругу

Обновляйте 1000 врагов по 100 за кадр.

<details><summary>Подсказка</summary>

Индекс.

</details>

<details><summary>Решение</summary>

```csharp
for (var i = 0; i < 100; i++)
{
    enemies[_next].Think();
    _next = (_next + 1) % enemies.Count;
}
```

</details>

## 3. Расчёт

Если кадр 25 мс, какая частота?

<details><summary>Подсказка</summary>

1000 / 25.

</details>

<details><summary>Решение</summary>

40 fps.

</details>
