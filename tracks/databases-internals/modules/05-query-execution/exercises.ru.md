---
title: "Упражнения: выполнение запросов"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
status: draft
updated: 2026-12-28
---

# Упражнения: выполнение запросов

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование, расчёт и проверку в СУБД; ответы — под спойлерами.

## 1. Оператор Distinct

Как устроен оператор `Distinct`, отдающий каждую строку один раз, в итераторной модели? Блокирующий он или нет?

<details><summary>Подсказка</summary>

Хватит множества уже виденных строк.

</details>

<details><summary>Решение</summary>

На каждый `next()` оператор запрашивает строки у дочернего, пока не получит ту, которой нет в множестве уже выданных, добавляет её в множество и возвращает. Не блокирующий (потоковый): отдаёт строку сразу, но хранит множество, которое растёт.

</details>

## 2. Merge join

Опишите алгоритм `MergeJoin` для двух отсортированных входов. Какие требования к входам?

<details><summary>Подсказка</summary>

Два указателя, как в слиянии.

</details>

<details><summary>Решение</summary>

Продвигайте меньший ключ; при равенстве выдайте пары. Входы должны быть отсортированы по ключу соединения — их даёт индекс или `Sort`.

</details>

## 3. Стоимость вручную

Для таблицы в 2000 страниц и 500 000 строк вычислите стоимость `Seq Scan` с двумя условиями в `WHERE`.

<details><summary>Подсказка</summary>

Каждое условие добавляет `cpu_operator_cost` на строку.

</details>

<details><summary>Решение</summary>

2000 × 1,0 + 500 000 × 0,01 + 2 × 500 000 × 0,0025 = 2000 + 5000 + 2500 = 9500.

</details>

## 4. Ранняя остановка

Придумайте запрос, где `Limit` не ускоряет выполнение, и проверьте `EXPLAIN (ANALYZE)`.

<details><summary>Подсказка</summary>

Какие операторы блокирующие?

</details>

<details><summary>Решение</summary>

`SELECT country_id, count(*) FROM users GROUP BY country_id LIMIT 3`: `HashAggregate` читает все строки до первой группы, поэтому `Limit` не сокращает работу.

</details>
