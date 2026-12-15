---
title: "Упражнения: хранение и страницы"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
status: draft
updated: 2026-12-15
---

# Упражнения: хранение и страницы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Оценить число страниц

Таблица из 1 000 000 строк по 100 байт данных. Оцените размер в страницах по 8 КБ, считая накладные расходы строки (24 байта) и слота (4 байта), и заголовок страницы 24 байта.

<details><summary>Подсказка</summary>

Сколько байт занимает строка вместе со слотом?

</details>

<details><summary>Решение</summary>

Строка: 24 + 100 = 124 байта (с выравниванием до 8 — 128), плюс слот 4 → 132. На страницу: (8192 − 24) / 132 ≈ 61 строка. Страниц: 1 000 000 / 61 ≈ 16 400, то есть около 128 МБ. Модель на странице 8 КБ дала 78 строк потому, что в ней нет 24-байтового заголовка строки.

</details>

## 2. Уплотнение страницы

Допишите к модели `SlottedPage` метод `free_total()`, который возвращает суммарное свободное место с учётом «дыр» от удалённых строк, и покажите, что после `delete` он больше `free_space()`.

<details><summary>Подсказка</summary>

Сумма длин живых строк.

</details>

<details><summary>Решение</summary>

`def free_total(self): return self.size - self.HEADER - self.SLOT * len(self.slots) - sum(s[1] for s in self.slots if s)`. После удаления слота 1 из примера результат на длину удалённой строки больше `free_space()`; `compact()` делает их равными.

</details>

## 3. Hit ratio

Измените модель `LRUPool` так, чтобы она считала число вытеснений, и найдите, при каком числе кадров hit ratio на нагрузке 90/10 из примера превышает 95%.

<details><summary>Подсказка</summary>

Перебирайте размеры пула кратно 50.

</details>

<details><summary>Решение</summary>

Добавьте счётчик `evictions` в ветку `popitem`. Перебор `frames` от 100 до 2000 показывает, что hit ratio растёт медленно, когда пул уже вмещает горячее множество: дальше растёт только за счёт холодных страниц.

</details>

## 4. Размер строки

Создайте в PostgreSQL две таблицы с одним `bigint` и одним `smallint`, отличающиеся порядком столбцов, вставьте по 100 000 строк и сравните `pg_relation_size`.

<details><summary>Подсказка</summary>

Padding между столбцами.

</details>

<details><summary>Решение</summary>

`(smallint, bigint)` требует 6 байт выравнивания перед `bigint`, `(bigint, smallint)` — нет. Разница в размере строки — до 8 байт, и она видна в размере таблицы. Результат проверьте запуском на своей версии.

</details>
