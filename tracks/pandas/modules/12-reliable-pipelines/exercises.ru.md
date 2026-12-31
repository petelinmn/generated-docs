---
title: "Упражнения: 12 · Надёжные конвейеры"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · Надёжные конвейеры

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверить выход

**Задача:** опишите схему отчёта: чай уникален, числа неотрицательны.

<details>
<summary>Решение</summary>


```python
REPORT = pa.DataFrameSchema(
    {
        "tea": pa.Column(str, unique=True),
        "orders": pa.Column(int, pa.Check.ge(1)),
        "packs": pa.Column(int, pa.Check.ge(1)),
        "total": pa.Column(float, pa.Check.ge(0)),
    },
    strict=True,
)
```

Проверка выхода ловит ошибки своего кода, а не источника.


</details>

## 2. Скидка не больше суммы

**Задача:** правило по двум столбцам: `discount <= packs * price`.

<details>
<summary>Подсказка</summary>


Проверка уровня таблицы: `checks=` у `DataFrameSchema`.


</details>

<details>
<summary>Решение</summary>


```python
RAW_WITH_DISCOUNT = pa.DataFrameSchema(
    {...},
    checks=pa.Check(lambda t: t["discount"] <= t["packs"] * t["price"], error="the discount is larger than the total"),
)
```

Функция возвращает столбец `True/False`, поэтому в отчёте будет номер строки.


</details>

## 3. Пересчитать месяц

**Задача:** опишите, как исправить ошибку в `summarize`, если за месяц уже есть отчёты.

<details>
<summary>Решение</summary>


Исправить код и добавить тест на найденный случай. Запустить конвейер для каждого дня месяца из сохранённых сырых файлов: дата — параметр, запись заменяет файл дня, поэтому порядок и повторы не важны. Сравнить старые и новые отчёты и убедиться, что изменилось только ожидаемое.


</details>
