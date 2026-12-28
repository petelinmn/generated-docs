---
title: "Упражнения: b-деревья"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
status: draft
updated: 2026-12-28
---

# Упражнения: b-деревья

🌐 **Русский** · [English](exercises.en.md)

Задачи на расчёт и проверку в СУБД; ответы — под спойлерами.

## 1. Высота дерева

Сколько уровней нужно B-дереву для 50 миллионов ключей при fan-out 250? А при 20 миллиардах?

<details><summary>Подсказка</summary>

Высота — `ceil(log_fanout(n))`.

</details>

<details><summary>Решение</summary>

Для 50 миллионов: `250³ ≈ 15,6·10⁶ < 50·10⁶ ≤ 250⁴`, нужно 4 уровня; для 20 миллиардов: `250⁴ ≈ 3,9·10⁹ < 20·10⁹ ≤ 250⁵`, нужно 5. Данные выросли в 400 раз, а уровней стало на один больше.

</details>

## 2. Удаление без перебалансировки

Из дерева на схеме базовой теории удаляют ключ 6 без перебалансировки. Что изменится и что вернут поиск 6 и диапазон 5–10?

<details><summary>Подсказка</summary>

Нужно ли менять разделители корня?

</details>

<details><summary>Решение</summary>

Поиск спускается в лист `5 6 7` и убирает из него ключ вместе со значением: остаётся `5 7`. Разделители не меняются. Поиск 6 ничего не находит, диапазон 5–10 возвращает 5, 7, 10. Листья могут стать полупустыми; реальные СУБД оставляют уборку на потом (в PostgreSQL — `VACUUM`).

</details>

## 3. Индекс с дубликатами

Создайте таблицу с 100 000 строк и 10 различными значениями, два индекса с `deduplicate_items = on` и `off`, и сравните размеры.

<details><summary>Подсказка</summary>

`WITH (deduplicate_items = off)`.

</details>

<details><summary>Решение</summary>

Индекс с дедупликацией в несколько раз меньше (в примере модуля — 1440 КБ против 4416 КБ). Точные числа проверьте запуском.

</details>

## 4. Диагностика индекса

Как проверить, что индекс по случайному ключу фрагментирован, и как его исправить?

<details><summary>Подсказка</summary>

`pgstatindex`.

</details>

<details><summary>Решение</summary>

`SELECT avg_leaf_density, leaf_fragmentation FROM pgstatindex('idx')`; низкая плотность и высокая фрагментация — повод для `REINDEX CONCURRENTLY idx`.

</details>
