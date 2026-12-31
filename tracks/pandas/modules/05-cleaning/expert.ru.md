---
title: "05 · Очистка данных: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Очистка данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Строки

С pandas 3.0 строки по умолчанию имеют тип `str` (а не `object`), пропуск в нём — `NaN`. Методы `.str` поддерживают регулярные выражения.

```python
import pandas as pd

lines = pd.Series(["Sencha 100 g", "Assam 250g", "gift card"])
parts = lines.str.extract(r"^(?P<name>\D+?)\s*(?P<grams>\d+)\s*g$")
print(parts)
print(lines.str.contains("assam", case=False).tolist())
print(lines.str.split().str[0].tolist())
```

```bash
python extract.py
```

```text
     name grams
0  Sencha   100
1   Assam   250
2     NaN   NaN
[False, True, False]
['Sencha', 'Assam', 'gift']
```

## Виды пропусков

| Значение | Где | Сравнение `x == x` |
|---|---|---|
| `NaN` | `float64`, `str` | `False` |
| `NaT` | даты и интервалы | `False` |
| `pd.NA` | `Int64`, `boolean`, `string` | `<NA>` |
| `None` | `object` | `True` |

## Подвохи

- `astype(str)` перед очисткой в старых версиях превращал пропуск в строку `"nan"`; проверяйте результат на своей версии.
- `bool(pd.NA)` бросает `TypeError`.
- Целые с пропусками без `Int64` становятся `float64`, большие идентификаторы теряют точность.
- `inplace` на столбце, взятом из таблицы, не изменит таблицу (copy-on-write).
- `replace` меняет значения целиком, `str.replace` — части строк.

## Вопросы с собеседований

<details>
<summary>Как найти пропуски?</summary>


`isna().sum()`.


</details>

<details>
<summary>Почему столбец целых стал дробным?</summary>


Появился пропуск.


</details>

<details>
<summary>`NaN == NaN`?</summary>


`False`.


</details>

<details>
<summary>Чем `count` отличается от `len`?</summary>


Не считает пропуски.


</details>

<details>
<summary>`replace` и `str.replace`?</summary>


Значения целиком и подстроки.


</details>

<details>
<summary>Зачем `errors="coerce"`?</summary>


Получить пропуск вместо исключения.


</details>

<details>
<summary>Когда `category`?</summary>


Мало разных значений, много строк.


</details>

<details>
<summary>Как удалить повторы по одному столбцу?</summary>


`drop_duplicates(subset=[...])`.


</details>

<details>
<summary>Что такое `pd.NA`?</summary>


Пропуск для nullable-типов.


</details>

<details>
<summary>Почему формат даты указывают явно?</summary>


Чтобы не перепутать день и месяц и заметить ошибки.


</details>

## Чек-лист code review

- Пропуски обрабатываются осознанно по столбцам.
- Отброшенные строки учитываются и видны.
- Формат дат задан.
- Ключи проверены на повторы.
- Очистка повторяема из исходного файла, а не правкой руками.

## Связанные материалы

- [Выбор и фильтрация](../04-selecting-and-filtering/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Инженерия данных](../../../data-engineering/overview.ru.md)

## Источники

- [Missing data: NA semantics](https://pandas.pydata.org/docs/user_guide/missing_data.html)
- [Migration guide for the new string data type](https://pandas.pydata.org/docs/user_guide/migration-3-strings.html)
- [Series.str.extract](https://pandas.pydata.org/docs/reference/api/pandas.Series.str.extract.html)
