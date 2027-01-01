---
title: "NumPy"
lang: ru
track: numpy
kind: track
doc: overview
slug: numpy
tags: [python, numpy, arrays, vectorization]
versions: "Python 3.12+, NumPy 2.x"
default_level: 4
status: draft
updated: 2026-12-31
---

# NumPy

🌐 **Русский** · [English](overview.en.md)

## Коротко

NumPy — библиотека многомерных массивов для [Python](../python/overview.ru.md): элементы одного типа лежат подряд, а операции выполняются над массивом целиком. На ней построены [pandas](../pandas/overview.ru.md) и большая часть инструментов анализа данных.

**Пререквизиты:** Python: модули 01–04, 07–08.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — продажи и остатки интернет-магазина по товарам и дням.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Интерпретатор | Python 3.12+ |
| Библиотеки | NumPy 2.x |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `uv run --with numpy script.py` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Массивы](modules/01-arrays/overview.ru.md) — создание, форма, тип элементов, отличие от `list`
- [02 · Индексация и срезы](modules/02-indexing/overview.ru.md) — оси, маски, индексные массивы, копии и представления
- [03 · Операции и агрегаты](modules/03-ufuncs-and-aggregation/overview.ru.md) — универсальные функции, суммы по осям, `NaN`
- [04 · Broadcasting](modules/04-broadcasting/overview.ru.md) — правила совмещения форм, типичные ошибки

### Часть 2. Продвинутые темы

- [05 · Формы и объединение](modules/05-reshaping/overview.ru.md) — `reshape`, транспонирование, склейка, разбиение
- [06 · Типы данных](modules/06-dtypes/overview.ru.md) — переполнение, точность, приведение, строки, даты
- [07 · Случайные числа и статистика](modules/07-random-and-statistics/overview.ru.md) — `Generator`, распределения, сортировка, квантили
- [08 · Линейная алгебра](modules/08-linear-algebra/overview.ru.md) — матричное умножение, системы уравнений, `einsum`
- [09 · Ввод и вывод](modules/09-files/overview.ru.md) — `npy`, `npz`, CSV, отображение в память

### Часть 3. Темы для опытных

- [10 · Устройство массива](modules/10-memory-model/overview.ru.md) — strides, порядок хранения, представления изнутри
- [11 · Производительность](modules/11-performance/overview.ru.md) — векторизация, временные массивы, профилирование, Numba
- [12 · Связь с другими инструментами](modules/12-interop/overview.ru.md) — pandas, Arrow, C-расширения, протокол массивов

## Связанные треки

- [Python](../python/overview.ru.md)
- [pandas и анализ данных](../pandas/overview.ru.md)
- [Основы машинного обучения](../machine-learning/overview.ru.md)

## Источники

- [NumPy: the absolute basics](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
