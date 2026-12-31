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

## resample

<!-- match: `resample` -->

Группировка строк по промежуткам времени: дням, неделям, месяцам. [Подробнее](modules/08-time-series/basics.ru.md)

## Скользящее окно

<!-- match: скользящее среднее, скользящее окно, `rolling` -->

Расчёт по нескольким последним строкам или суткам для каждой строки. [Подробнее](modules/08-time-series/basics.ru.md)

## NaT

<!-- match: `NaT` -->

Пропуск для дат (Not a Time). [Подробнее](modules/08-time-series/basics.ru.md)

## merge

<!-- match: `merge` -->

Соединение двух таблиц по ключу, аналог `JOIN` в SQL. [Подробнее](modules/07-joins-and-reshaping/basics.ru.md)

## Длинная форма

<!-- match: длинная форма, длинной форме, длинную таблицу, `melt` -->

Одна строка — одно наблюдение; удобна для расчётов и графиков. [Подробнее](modules/07-joins-and-reshaping/basics.ru.md)

## Широкая форма

<!-- match: широкая форма, широкой -->

Значения одного признака разложены по столбцам; удобна для чтения. [Подробнее](modules/07-joins-and-reshaping/basics.ru.md)

## merge_asof

<!-- match: `merge_asof` -->

Соединение с ближайшей по порядку записью, например с ценой на дату. [Подробнее](modules/07-joins-and-reshaping/advanced.ru.md)

## Figure и Axes

<!-- match: `Figure`, `Axes`, `axes`, `figure` -->

`Figure` — лист с размером и файлом, `Axes` — один рисунок с осями на нём. [Подробнее](modules/09-visualization/basics.ru.md)

## Гистограмма

<!-- match: гистограмма, гистограмму, гистограммой -->

График распределения: сколько значений попало в каждый промежуток. [Подробнее](modules/09-visualization/advanced.ru.md)

## Тепловая карта

<!-- match: тепловая карта, тепловой карты, тепловой картой -->

Таблица, где величина показана насыщенностью одного цвета. [Подробнее](modules/09-visualization/advanced.ru.md)

## Polars

<!-- match: =Polars -->

Библиотека таблиц на Rust: выражения, ленивые запросы, все ядра. [Подробнее](modules/11-polars/basics.ru.md)

## Ленивый запрос

<!-- match: ленивый запрос, ленивого запроса, ленивом режиме, `LazyFrame`, `scan_parquet` -->

План вычислений, который оптимизируется и выполняется только при `collect()`. [Подробнее](modules/11-polars/basics.ru.md)

## Выражение Polars

<!-- match: `pl.col`, `pl.lit`, `pl.when` -->

Описание расчёта над столбцами, а не готовый результат. [Подробнее](modules/11-polars/basics.ru.md)

## Схема данных

<!-- match: `DataFrameSchema`, схема данных, `pandera` -->

Описание ожиданий от таблицы: столбцы, типы, пределы; проверяется до расчётов. [Подробнее](modules/12-reliable-pipelines/basics.ru.md)

## Идемпотентность конвейера

<!-- match: идемпотентность, идемпотентный -->

Повторный запуск даёт то же состояние: результат заменяется, а не добавляется. [Подробнее](modules/12-reliable-pipelines/advanced.ru.md)

## Карантин

<!-- match: карантин, карантина -->

Плохие строки откладываются вместе с причиной, остальные обрабатываются дальше. [Подробнее](modules/12-reliable-pipelines/advanced.ru.md)

## category (pandas)

<!-- match: `category`, `Categorical` -->

Тип столбца: каждое значение хранится один раз, а в строках лежат короткие номера. [Подробнее](modules/10-performance-and-memory/basics.ru.md)

## Чтение порциями

<!-- match: `chunksize`, порциями -->

Обработка файла частями, чтобы не держать его в памяти целиком. [Подробнее](modules/10-performance-and-memory/advanced.ru.md)
