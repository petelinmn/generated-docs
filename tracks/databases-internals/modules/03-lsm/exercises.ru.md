---
title: "Упражнения: lSM-деревья"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
status: draft
updated: 2026-12-15
---

# Упражнения: lSM-деревья

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой фильтр

Измените `Bloom` так, чтобы число хэш-функций было фиксированным (2), и измерьте ложные срабатывания при 10 битах на ключ. Совпадает ли результат с оптимальным `k`?

<details><summary>Подсказка</summary>

Задайте `self.k = 2`.

</details>

<details><summary>Решение</summary>

Оптимальное `k = 7` даёт около 0,8%, а `k = 2` — заметно больше (около 3,3% по формуле `(1 − e^(−kn/m))^k`). Проверьте запуском.

</details>

## 2. Диапазон по LSM

Добавьте в `LSM` метод `range(lo, hi)`, который объединяет memtable и все таблицы и возвращает актуальные пары без надгробий.

<details><summary>Подсказка</summary>

Пройдите таблицы от старых к новым, обновляя словарь.

</details>

<details><summary>Решение</summary>

`merged = {}; for t in self.tables: merged.update(zip(t.keys, t.vals)); merged.update(self.mem); return sorted((k, v) for k, v in merged.items() if lo <= k <= hi and v is not TOMBSTONE)`. Реальный движок использует k-way слияние потоков вместо словаря.

</details>

## 3. Выбор политики

Для двух нагрузок — журнал событий (99% записей, чтение редко) и справочник (чтений в 100 раз больше записей) — выберите политику слияния и обоснуйте.

<details><summary>Подсказка</summary>

Сопоставьте write и read amplification.

</details>

<details><summary>Решение</summary>

Журнал: size-tiered (или FIFO для данных с TTL) — меньше перезаписи. Справочник: leveling — меньше файлов на чтение и меньше места.

</details>

## 4. Размер фильтра

Сколько памяти займут фильтры Блума для 1 млрд ключей при 10 битах на ключ? Сколько при 16?

<details><summary>Подсказка</summary>

Биты в байты.

</details>

<details><summary>Решение</summary>

10 бит × 10⁹ = 10¹⁰ бит ≈ 1,25 ГБ; 16 бит — 2 ГБ. Выигрыш с 0,8% до 0,04% стоит 0,75 ГБ памяти.

</details>
