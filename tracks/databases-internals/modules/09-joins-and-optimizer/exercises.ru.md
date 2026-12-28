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
updated: 2026-12-28
---

# Упражнения: соединения и оптимизатор

🌐 **Русский** · [English](exercises.en.md)

Задачи на разбор и проверку в СУБД; ответы — под спойлерами.

## 1. Левое соединение

Что нужно изменить в хеш-соединении, чтобы получилось левое соединение: строки левой стороны без пары остаются, с `NULL` вместо правой части?

<details><summary>Подсказка</summary>

Что происходит на этапе probe, если ключа нет в хеш-таблице?

</details>

<details><summary>Решение</summary>

На этапе probe: если совпадений нет, строка левой стороны всё равно выдаётся, дополненная `NULL`. Для каждой левой строки есть хотя бы одна выходная.

</details>

## 2. Свои оценки

В цепочке из раздела о порядках соединений (модуль, уровень 2) избирательность `B–C` стала 1/100 000. Какой левоглубокий порядок теперь самый дешёвый и сколько стоит `CBDEA`?

<details><summary>Подсказка</summary>

Посчитайте размер `B ⋈ C`, затем `A ⋈ B ⋈ C`.

</details>

<details><summary>Решение</summary>

Самые дешёвые — `BCADE` и `CBADE`, `C_out` = 450,5 (шаги: 50 → 0,5 → 200 → 200): пару `B ⋈ C` из 50 строк выгодно соединять первой. `CBDEA` стоит 40 250 (50 → 20 000 → 20 000 → 200).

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
