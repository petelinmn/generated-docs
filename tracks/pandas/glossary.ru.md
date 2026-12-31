---
title: "Словарь терминов: pandas"
lang: ru
track: pandas
kind: track
doc: glossary
slug: pandas
tags: [pandas, glossary]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Словарь терминов: pandas

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## ndarray

<!-- match: `ndarray`, массив NumPy, массивы NumPy -->

Многомерный массив NumPy: однотипные элементы в непрерывной памяти. [Подробнее](modules/01-numpy-arrays/basics.ru.md)

## dtype

<!-- match: `dtype` -->

Тип элементов массива или столбца. [Подробнее](modules/01-numpy-arrays/basics.ru.md)

## Broadcasting

<!-- match: broadcasting -->

Правило совмещения массивов разной формы без копирования данных. [Подробнее](modules/01-numpy-arrays/advanced.ru.md)

## Векторизация

<!-- match: векторизация, векторизации, векторные операции -->

Замена цикла Python операцией над всем массивом сразу. [Подробнее](modules/01-numpy-arrays/basics.ru.md)

## DataFrame

<!-- match: DataFrame, `DataFrame` -->

Таблица pandas: столбцы разных типов с общим индексом строк. [Подробнее](modules/02-series-and-dataframe/basics.ru.md)

## Series

<!-- match: `Series` -->

Один размеченный столбец pandas. [Подробнее](modules/02-series-and-dataframe/basics.ru.md)

## Copy-on-write

<!-- match: copy-on-write -->

Правило pandas 3: изменение производного объекта не затрагивает исходный. [Подробнее](modules/02-series-and-dataframe/expert.ru.md)

## Вывод типов

<!-- match: вывод типов, вывода типов -->

Определение типа столбца по его содержимому при чтении. [Подробнее](modules/03-loading-data/basics.ru.md)

## Parquet

<!-- match: Parquet -->

Колоночный бинарный формат файлов, сохраняющий типы и сжимающий данные. [Подробнее](modules/03-loading-data/advanced.ru.md)

## Булева маска

<!-- match: маска, маску, маски, масок -->

Набор значений `True`/`False`, отбирающий строки. [Подробнее](modules/04-selecting-and-filtering/basics.ru.md)

## Пропуск (pandas)

<!-- match: пропуск, пропуски, пропусков, пропуска -->

Отсутствующее значение: `NaN`, `NaT` или `pd.NA`. [Подробнее](modules/05-cleaning/basics.ru.md)

## Агрегат

<!-- match: агрегат, агрегаты, агрегата, агрегатов -->

Функция, превращающая много значений группы в одно. [Подробнее](modules/06-groupby/basics.ru.md)

## Сводная таблица

<!-- match: сводная таблица, сводную таблицу, сводные таблицы, сводной таблицы -->

Группировка по двум ключам, разложенная по строкам и столбцам. [Подробнее](modules/06-groupby/basics.ru.md)
