---
title: "Упражнения: планы запросов"
lang: ru
track: sql
kind: module
doc: exercises
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
status: draft
updated: 2026-12-15
---

# Упражнения: планы запросов

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Прочитайте план

Выполните `EXPLAIN ANALYZE SELECT * FROM orders WHERE amount > 400` и скажите, насколько оценка отличается от факта.

<details><summary>Подсказка</summary>

Сравните `rows` и `actual rows`.

</details>

<details><summary>Решение</summary>

Оценка 21 991, факт 21 800 — разница порядка процента; отброшено 78 200 строк.

</details>

## 2. Измерить удаление

Измерьте план `DELETE FROM orders WHERE amount > 500`, не потеряв данные.

<details><summary>Подсказка</summary>

Транзакция.

</details>

<details><summary>Решение</summary>

`BEGIN; EXPLAIN (ANALYZE) DELETE ...; ROLLBACK;`

</details>

## 3. Исправить оценку

Оценка по `WHERE a = 1 AND b = 1` в 100 раз занижена, столбцы зависимы. Что делать?

<details><summary>Подсказка</summary>

Расширенная статистика.

</details>

<details><summary>Решение</summary>

`CREATE STATISTICS s (dependencies) ON a, b FROM t; ANALYZE t;`

</details>

## 4. Уйти с диска

В плане `Sort Method: external merge Disk: 2608kB`. Что проверить и поменять?

<details><summary>Подсказка</summary>

`work_mem`, нужна ли сортировка вообще.

</details>

<details><summary>Решение</summary>

Нужен ли `ORDER BY`/индекс под него; иначе увеличить `work_mem` для сессии: `SET work_mem = '64MB'`.

</details>
