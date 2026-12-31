---
title: "pandas и анализ данных"
lang: ru
track: pandas
kind: track
doc: overview
slug: pandas
tags: [pandas, numpy, polars, data-analysis, python]
versions: "pandas 3.1, NumPy 2.6, Polars 2.2"
default_level: 4
status: draft
updated: 2026-12-30
---

# pandas и анализ данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

pandas — библиотека [Python](../python/overview.ru.md) для табличных данных: загрузка, очистка, соединения, группировки, временные ряды. Под ней лежат массивы NumPy, рядом стоит Polars с ленивыми запросами. Трек нужен для отчётов, разведочного анализа и подготовки данных для [машинного обучения](../machine-learning/overview.ru.md). Обзор трёх библиотек — в [модуле 21 трека Python](../python/modules/21-data-analysis/overview.ru.md).

**Пререквизиты:** Python: модули 01–08.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — продажи интернет-магазина «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Python | 3.12+, uv |
| Библиотеки | pandas 3.1, NumPy 2.6, Polars 2.2 |
| Графики | Matplotlib |
| Тесты | pytest, `pandas.testing` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Массивы NumPy](modules/01-numpy-arrays/overview.ru.md) — типы, формы, векторизация, broadcasting
- [02 · Series и DataFrame](modules/02-series-and-dataframe/overview.ru.md) — индексы, выравнивание, типы столбцов
- [03 · Загрузка и сохранение](modules/03-loading-data/overview.ru.md) — CSV, JSON, Excel, Parquet, SQL
- [04 · Выбор и фильтрация](modules/04-selecting-and-filtering/overview.ru.md) — `loc`, `iloc`, маски, copy-on-write
- [05 · Очистка данных](modules/05-cleaning/overview.ru.md) — пропуски, дубликаты, строки, преобразование типов

### Часть 2. Продвинутые темы

- [06 · Группировки](modules/06-groupby/overview.ru.md) — `groupby`, агрегаты, `transform`, сводные таблицы
- [07 · Соединения и форма таблиц](modules/07-joins-and-reshaping/overview.ru.md) — `merge`, `concat`, `melt`, `pivot`
- [08 · Временные ряды](modules/08-time-series/overview.ru.md) — даты, часовые пояса, `resample`, окна
- [09 · Визуализация](modules/09-visualization/overview.ru.md) — выбор графика, Matplotlib, оформление

### Часть 3. Темы для опытных

- [10 · Производительность и память](modules/10-performance-and-memory/overview.ru.md) — типы, Arrow, порции, профилирование
- [11 · Polars](modules/11-polars/overview.ru.md) — выражения, ленивые запросы, сравнение с pandas
- [12 · Надёжные конвейеры](modules/12-reliable-pipelines/overview.ru.md) — проверка схемы, тесты, воспроизводимость

## Связанные треки

- [Python](../python/overview.ru.md)
- [SQL](../sql/overview.ru.md)
- [Основы машинного обучения](../machine-learning/overview.ru.md)
- [Data engineering](../data-engineering/overview.ru.md)
- [NumPy](../numpy/overview.ru.md)

## Источники

- [pandas documentation](https://pandas.pydata.org/docs/)
- [NumPy documentation](https://numpy.org/doc/stable/)
- [Polars user guide](https://docs.pola.rs/)
