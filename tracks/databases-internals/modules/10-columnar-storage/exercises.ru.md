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
updated: 2026-12-28
---

# Упражнения: колоночное хранение

🌐 **Русский** · [English](exercises.en.md)

Задачи на разбор и проверку в СУБД; ответы — под спойлерами.

## 1. Своя кодировка

Столбец `NL DE NL FR DE` закодирован словарём. Запишите словарь и коды и объясните, как получить исходный столбец обратно.

<details><summary>Подсказка</summary>

Код — это номер значения в отсортированном словаре.

</details>

<details><summary>Решение</summary>

Словарь `DE, FR, NL`, коды `2 0 2 1 0`. Декодирование — обращение к словарю по каждому коду: `d[2], d[0], d[2], d[1], d[0]`.

</details>

## 2. Сумма по RLE

Посчитайте сумму числового столбца, закодированного RLE, не раскрывая серии. Какова сложность?

<details><summary>Подсказка</summary>

Серия `[v, n]` вносит `v × n`.

</details>

<details><summary>Решение</summary>

Сложить `v × n` по всем сериям: работа пропорциональна числу серий, а не числу значений.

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

Столбец `country` (8 стран, 100 000 значений) отсортировали. Сколько будет RLE-серий и как изменится размер?

<details><summary>Подсказка</summary>

Серий станет столько, сколько различных стран.

</details>

<details><summary>Решение</summary>

После сортировки серий 8 вместо 87 506: размер падает с мегабайта до ~100 байт.

</details>
