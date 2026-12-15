---
title: "Упражнения: оконные функции"
lang: ru
track: sql
kind: module
doc: exercises
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
status: draft
updated: 2026-12-15
---

# Упражнения: оконные функции

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Ранг продаж

Пронумеруйте продажи в каждом регионе по убыванию суммы без пропусков при ничьих.

<details><summary>Подсказка</summary>

`dense_rank()`.

</details>

<details><summary>Решение</summary>

`SELECT id, region, amount, dense_rank() OVER (PARTITION BY region ORDER BY amount DESC) FROM sales;`

</details>

## 2. Нарастающий итог по региону

Для каждой продажи выведите накопленную сумму внутри региона по дате.

<details><summary>Подсказка</summary>

`PARTITION BY region ORDER BY day, id ROWS UNBOUNDED PRECEDING`.

</details>

<details><summary>Решение</summary>

`SELECT id, region, day, sum(amount) OVER (PARTITION BY region ORDER BY day, id ROWS UNBOUNDED PRECEDING) FROM sales;`

</details>

## 3. Рост к предыдущему дню

Выведите изменение суммы относительно предыдущей продажи региона.

<details><summary>Подсказка</summary>

`lag` с `PARTITION BY`.

</details>

<details><summary>Решение</summary>

`SELECT id, region, amount - lag(amount) OVER (PARTITION BY region ORDER BY day) AS diff FROM sales;`

</details>

## 4. Самая крупная продажа региона

Выведите одну самую крупную продажу каждого региона двумя способами.

<details><summary>Подсказка</summary>

`DISTINCT ON` и `row_number()`.

</details>

<details><summary>Решение</summary>

`SELECT DISTINCT ON (region) * FROM sales ORDER BY region, amount DESC, id;` и `SELECT * FROM (SELECT *, row_number() OVER (PARTITION BY region ORDER BY amount DESC, id) rn FROM sales) s WHERE rn = 1;`

</details>
