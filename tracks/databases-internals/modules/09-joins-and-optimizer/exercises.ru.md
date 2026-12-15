---
title: "Упражнения: соединения и оптимизатор"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
status: draft
updated: 2026-12-15
---

# Упражнения: соединения и оптимизатор

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Левое соединение в модели

Добавьте в `hash_join` режим левого соединения: строки левой стороны без пары должны остаться (с `None` вместо правой части).

<details><summary>Подсказка</summary>

Если `table.get(key)` пусто, добавьте строку с `None`.

</details>

<details><summary>Решение</summary>

`matches = table.get(r[rk])`; `out += [r + s for s in matches] if matches else [r + (None,) * len(S[0])]` — для каждой левой строки есть хотя бы одна выходная строка.

</details>

## 2. Свои оценки

Измените избирательности в `sel` так, чтобы лучший порядок соединений стал `CBDEA`. Проверьте `best_plan`.

<details><summary>Подсказка</summary>

Сделайте соединение `B–C` очень избирательным.

</details>

<details><summary>Решение</summary>

Например, `sel[("B", "C")] = 1 / 100000`: пара `B ⋈ C` даёт малый результат и выгодно соединять её первой; `best_plan` покажет, какое дерево стало лучшим.

</details>

## 3. Ошибка оценки

Создайте таблицу, где два столбца связаны (например, `month` и `quarter`), и покажите ошибку оценки для `WHERE month = 2 AND quarter = 1`, затем исправьте её.

<details><summary>Подсказка</summary>

`CREATE STATISTICS … (dependencies)`.

</details>

<details><summary>Решение</summary>

До: оценка ≈ `N/12 × 1/4`; после `CREATE STATISTICS` и `ANALYZE`: оценка ≈ `N/12`, как факт.

</details>

## 4. Алгоритм под условие

Для запроса с соединением по неравенству `a.x < b.y` какой алгоритм не подойдёт и почему?

<details><summary>Подсказка</summary>

Хеш использует равенство ключей.

</details>

<details><summary>Решение</summary>

Хеш-соединение не подойдёт: хеш-таблица ищет только равные ключи. Остаются вложенные циклы (возможно, с индексом) и, для некоторых диапазонных условий, слияние.

</details>
