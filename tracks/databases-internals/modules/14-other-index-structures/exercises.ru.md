---
title: "Упражнения: другие индексные структуры"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
status: draft
updated: 2026-12-28
---

# Упражнения: другие индексные структуры

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и проверку в СУБД; ответы — под спойлерами.

## 1. Битовые карты

Постройте маски для трёх условий A, B и C на восьми строках и решите `A AND (B OR C)` побитовыми операциями. Как проверить ответ?

<details><summary>Подсказка</summary>

`a & (b | c)`.

</details>

<details><summary>Решение</summary>

Сначала `OR` масок B и C, затем `AND` с маской A. Проверка — пройти строки и применить то же условие: набор номеров строк совпадает.

</details>

## 2. Инвертированный индекс с фразами

Как расширить инвертированный индекс позициями слов, чтобы найти фразу «quick brown»?

<details><summary>Подсказка</summary>

`term → {doc: [positions]}`.

</details>

<details><summary>Решение</summary>

Для каждого документа из пересечения проверить, есть ли позиция `p` у `quick` и `p+1` у `brown`.

</details>

## 3. Проверка BRIN

Создайте таблицу, добавляя строки по возрастанию времени, и BRIN-индекс. Затем перемешайте данные (`ORDER BY random()`) и сравните планы.

<details><summary>Подсказка</summary>

Смотрите `Heap Blocks` и корреляцию в `pg_stats`.

</details>

<details><summary>Решение</summary>

На упорядоченных данных — `Bitmap Index Scan on …brin`, `lossy` блоков мало; на перемешанных — последовательное чтение.

</details>

## 4. Ограничение исключения

Создайте таблицу бронирований с ограничением исключения и проверьте граничный случай: бронь `[10,12)` и `[12,14)`.

<details><summary>Подсказка</summary>

Полуоткрытые диапазоны не включают правую границу.

</details>

<details><summary>Решение</summary>

`EXCLUDE USING gist (room WITH =, during WITH &&)`; диапазоны `[10,12)` и `[12,14)` не пересекаются и оба вставляются.

</details>
