---
title: "Упражнения: непрерывное профилирование"
lang: ru
track: observability
kind: module
doc: exercises
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
status: draft
updated: 2026-12-16
---

# Упражнения: непрерывное профилирование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Время

Сравните время обеих функций.

<details><summary>Подсказка</summary>

`timeit`.

</details>

<details><summary>Решение</summary>

```python
import timeit
print(timeit.timeit(lambda: find_duplicates_slow(names), number=3))
```
Цифры зависят от машины; отношение велико.

</details>

## 2. Предел кэша

Как ограничить кэш из `memory.py`?

<details><summary>Подсказка</summary>

LRU.

</details>

<details><summary>Решение</summary>

`functools.lru_cache(maxsize=...)` для функций или `OrderedDict` с удалением старых.

</details>

## 3. .NET

Задайте ёмкость `StringBuilder`.

<details><summary>Подсказка</summary>

Конструктор.

</details>

<details><summary>Решение</summary>

```csharp
var b = new StringBuilder(5_000);
```

</details>
