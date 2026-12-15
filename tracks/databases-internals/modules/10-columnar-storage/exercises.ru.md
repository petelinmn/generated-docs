---
title: "Упражнения: колоночное хранение"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
status: draft
updated: 2026-12-15
---

# Упражнения: колоночное хранение

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Своя кодировка

Реализуйте декодирование словарного кодирования и проверьте, что `decode(encode(x)) == x` для столбца `country`.

<details><summary>Подсказка</summary>

`dictionary(values)` возвращает словарь и коды.

</details>

<details><summary>Решение</summary>

`d, codes, bits = dictionary(values); assert [d[c] for c in codes] == values` — декодирование это индексация в словаре.

</details>

## 2. Сумма по RLE

Посчитайте сумму числового столбца, закодированного RLE, не раскрывая серии. Какова сложность?

<details><summary>Подсказка</summary>

Серия `[v, n]` вносит `v × n`.

</details>

<details><summary>Решение</summary>

`sum(v * n for v, n in rle(values))` — работа пропорциональна числу серий, а не числу значений.

</details>

## 3. Широкая таблица

Создайте в PostgreSQL таблицу из 10 столбцов и 100 000 строк и сравните число страниц для `sum` по одному столбцу с таблицей из одного столбца и с `Index Only Scan`.

<details><summary>Подсказка</summary>

`EXPLAIN (ANALYZE, BUFFERS)`.

</details>

<details><summary>Решение</summary>

Широкая таблица читается целиком; узкая — пропорционально ширине столбца; индекс — только свой столбец (нужен `VACUUM`).

</details>

## 4. Порядок и сжатие

Отсортируйте столбец `country` и замерьте число RLE-серий. Как изменится размер?

<details><summary>Подсказка</summary>

Серий станет столько, сколько различных стран.

</details>

<details><summary>Решение</summary>

После `sorted(country)` серий 8 вместо 87 506: размер падает с мегабайта до ~100 байт.

</details>
