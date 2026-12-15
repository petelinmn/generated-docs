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
updated: 2026-12-15
---

# Упражнения: b-деревья

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Высота дерева

Сколько уровней нужно B-дереву для 50 миллионов ключей при fan-out 250? А при 20 миллиардах?

<details><summary>Подсказка</summary>

`ceil(log(n, fanout))`.

</details>

<details><summary>Решение</summary>

`math.ceil(math.log(50e6, 250))` = 4; `math.ceil(math.log(20e9, 250))` = 5. Данные выросли в 400 раз, а уровней стало на один больше.

</details>

## 2. Удаление в модели

Добавьте в `BPlusTree` метод `delete(key)`, который удаляет ключ из листа без перебалансировки, и покажите, что `search` его больше не находит, а `range` пропускает.

<details><summary>Подсказка</summary>

Найдите лист и удалите элемент из `keys` и `kids` по индексу.

</details>

<details><summary>Решение</summary>

`leaf, _ = self._find_leaf(key); i = leaf.keys.index(key); del leaf.keys[i]; del leaf.kids[i]`. Листья могут стать полупустыми — так реальные СУБД оставляют это для `VACUUM`.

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
