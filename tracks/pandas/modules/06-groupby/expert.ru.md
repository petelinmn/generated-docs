---
title: "06 · Группировки: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Группировки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## `apply` и встроенные операции

`apply` принимает любую функцию от группы, но вызывает Python по разу на группу и сам угадывает форму результата. Встроенные `sum`, `mean`, `max`, `transform("...")`, `head`, `nlargest`, `rank` выполняются в скомпилированном коде.

```python
from data import sales


def span(group):
    return group["revenue"].max() - group["revenue"].min()


print(sales.groupby("city")[["revenue"]].apply(span).to_dict())
fast = sales.groupby("city")["revenue"].agg(["max", "min"])
print((fast["max"] - fast["min"]).to_dict())
top = sales.sort_values("revenue", ascending=False).groupby("city").head(2)
print(top[["city", "revenue"]].sort_values(["city", "revenue"]).to_string(index=False))
```

```bash
python apply.py
```

```text
{'Kazan': 600, 'Moscow': 1950}
{'Kazan': 600, 'Moscow': 1950}
  city  revenue
 Kazan      900
 Kazan      900
Moscow     2250
Moscow     3150
```

## Справочник

| Метод | Результат |
|---|---|
| `agg` | строка на группу |
| `transform` | значения по числу строк |
| `filter` | подмножество строк |
| `apply` | зависит от функции |
| `size` | число строк, с пропусками |
| `count` | число непустых значений по столбцам |
| `resample` | группировка по интервалам времени |

## Подвохи

- В pandas 3 `apply` не передаёт в функцию столбцы ключей.
- Функция в `agg` строкой (`"sum"`) быстрее, чем `lambda` или `sum` из Python.
- `first` пропускает пропуски и берёт первое непустое в каждом столбце: это не обязательно первая строка.
- Группировка по `float`-ключу чувствительна к погрешностям.
- Несколько функций на несколько столбцов дают `MultiIndex` в столбцах; именованная агрегация этого избегает.

## Вопросы с собеседований

<details>
<summary>Что означает split-apply-combine?</summary>


Разделить на группы, вычислить, собрать.


</details>

<details>
<summary>`agg` и `transform`?</summary>


Строка на группу и значение на строку.


</details>

<details>
<summary>`size` и `count`?</summary>


Все строки и непустые значения.


</details>

<details>
<summary>Что с пропусками в ключе?</summary>


Отбрасываются, если не `dropna=False`.


</details>

<details>
<summary>Как получить top-N в каждой группе?</summary>


Сортировка и `groupby().head(n)`.


</details>

<details>
<summary>Аналог `HAVING`?</summary>


`filter` или маска по агрегату.


</details>

<details>
<summary>Почему `apply` медленный?</summary>


Вызов Python на группу.


</details>

<details>
<summary>Чем `pivot` отличается от `pivot_table`?</summary>


`pivot` не агрегирует и требует уникальных пар.


</details>

<details>
<summary>Как посчитать долю в группе?</summary>


Значение делить на `transform("sum")`.


</details>

<details>
<summary>Почему среднее средних неверно?</summary>


Группы разного размера.


</details>

## Чек-лист code review

- Выбраны нужные столбцы перед агрегатом.
- Пропуски в ключах учтены, итоги сходятся.
- `apply` только там, где нет встроенной операции.
- Перед `cumsum` и `shift` данные отсортированы.
- Средние считаются из сумм и количеств.

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Оконные функции](../../../sql/modules/08-window-functions/overview.ru.md)

## Источники

- [Flexible apply](https://pandas.pydata.org/docs/user_guide/groupby.html#flexible-apply)
- [GroupBy reference](https://pandas.pydata.org/docs/reference/groupby.html)
- [pivot_table](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.pivot_table.html)
