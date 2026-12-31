---
title: "09 · Визуализация: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 09-visualization
part: 2
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Визуализация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## `pyplot` хранит состояние

```python
from data import shops
from style import plt

axes = shops.plot(kind="line", title="A quick look", ylabel="orders a day")
print(type(axes).__name__, [line.get_label() for line in axes.get_lines()])
print("open figures:", plt.get_fignums())
plt.close("all")
```

```bash
python quick.py
```

```text
Axes ['Riga', 'Porto', 'Turin']
open figures: [1]
```

`df.plot()` вернул обычный `Axes`: его можно дооформить. Но `pyplot` помнит каждую фигуру до `close`: в цикле и на сервере это утечка памяти.

## График как функция

```python
import pandas as pd
from matplotlib.figure import Figure


def revenue_chart(revenue: pd.Series) -> Figure:
    figure = Figure(figsize=(6, 3), layout="constrained")  # no pyplot: nothing to close, safe in a web server
    axes = figure.subplots()
    ordered = revenue.sort_values()
    axes.barh(ordered.index, ordered)
    axes.set_xlim(left=0)
    axes.set_title("Revenue by tea")
    return figure


def test_bars_are_sorted_and_start_at_zero():
    axes = revenue_chart(pd.Series({"assam": 3, "sencha": 5, "oolong": 1})).axes[0]
    assert [bar.get_width() for bar in axes.patches] == [1, 3, 5]
    assert axes.get_xlim()[0] == 0
```

```bash
python -m pytest -q test_chart.py
```

```text
.                                                                        [100%]
1 passed in 1.39s
```

`Figure`, созданная без `pyplot`, никуда не записывается: её соберёт сборщик мусора, и в веб-сервере потоки не мешают друг другу. Проверяют данные и оси, а не пиксели.

## Форматы

```python
import io
import warnings

import numpy as np

from data import shops
from style import plt

axes = shops.plot()
for kind, options in (("png", {}), ("png", {"dpi": 220}), ("svg", {}), ("pdf", {})):
    file = io.BytesIO()
    axes.figure.savefig(file, format=kind, **options)
    print(f"{kind} {options}: {len(file.getvalue()) / 1000:.0f} KB")
plt.close("all")

figure, axes = plt.subplots()
axes.scatter(*np.random.default_rng(1).normal(size=(2, 50_000)), s=2)
for rasterized in (False, True):
    axes.collections[0].set_rasterized(rasterized)
    file = io.BytesIO()
    figure.savefig(file, format="svg")
    print(f"50,000 dots in svg, rasterized={rasterized}: {len(file.getvalue()) / 1000:.0f} KB")
plt.close("all")

with warnings.catch_warnings(record=True) as seen:
    warnings.simplefilter("always")
    for _ in range(21):
        plt.subplots()
print("21 open figures:", str(seen[0].message)[:52] if seen else "silence")
```

```bash
python formats.py
```

```text
png {}: 24 KB
png {'dpi': 220}: 52 KB
svg {}: 22 KB
pdf {}: 11 KB
50,000 dots in svg, rasterized=False: 5340 KB
50,000 dots in svg, rasterized=True: 77 KB
21 open figures: More than 20 figures have been opened. Figures creat
```

SVG и PDF хранят фигуры: резкие при любом масштабе, но каждая точка — отдельный элемент. Для облака точек включают `rasterized`: точки станут картинкой, подписи останутся текстом.

## Справочник

| Нужно | Вызов |
|---|---|
| несколько рисунков | `plt.subplots(2, 3, sharex=True)` |
| сложная раскладка | `plt.subplot_mosaic("AAB;CCB")` |
| логарифмическая шкала | `axes.set_yscale("log")` |
| формат чисел оси | `axes.yaxis.set_major_formatter("{x:,.0f}")` |
| полоса или порог | `axes.axhspan`, `axes.axhline` |
| ошибки | `axes.errorbar`, `axes.fill_between` |
| квартили | `axes.boxplot`, `axes.violinplot` |
| плотность точек | `axes.hexbin` |
| своё оформление файлом | `plt.style.use("shop.mplstyle")` |

## Подвохи

- На сервере без экрана нужен `Agg`, иначе ошибка о дисплее.
- `plt.show()` в скрипте останавливает его до закрытия окна.
- `savefig` после `show` может сохранить пустой лист.
- Ось категорий строится в порядке появления: числа-строки `"10"` и `"9"` встанут не по величине.
- Логарифмическая шкала не показывает нули.
- Пропуск в данных разрывает линию — это честно; соединять его прямой не стоит.
- Шрифт без кириллицы рисует прямоугольники; `DejaVu Sans` по умолчанию её содержит.

## Вопросы с собеседований

<details>
<summary>Чем `Figure` отличается от `Axes`?</summary>


Лист и рисунок на нём.


</details>

<details>
<summary>Почему столбцы начинаются с нуля?</summary>


Читатель сравнивает длины.


</details>

<details>
<summary>Чем плоха ось с двумя шкалами?</summary>


Пересечение и наклон зависят от выбранных пределов, а не от данных.


</details>

<details>
<summary>Когда не годится среднее?</summary>


Когда распределение несимметрично или имеет несколько вершин.


</details>

<details>
<summary>Как сделать график доступным?</summary>


Подписи рядом с данными, проверенные цвета, текстовое описание.


</details>

<details>
<summary>Почему память растёт при построении графиков в цикле?</summary>


`pyplot` держит незакрытые фигуры.


</details>

<details>
<summary>PNG или SVG?</summary>


SVG для линий и текста, PNG для множества точек.


</details>

<details>
<summary>Как проверить график тестом?</summary>


Проверить свойства `axes`: данные, пределы, подписи.


</details>

<details>
<summary>Как показать десять рядов?</summary>


Небольшие рисунки с общей шкалой или выделение одного ряда.


</details>

<details>
<summary>Когда график не нужен?</summary>


Для одного-двух чисел: их проще написать.


</details>

## Чек-лист code review

- Заголовок формулирует вывод, единицы указаны.
- Столбцы начинаются с нуля.
- Цвета закреплены за объектами.
- Фигуры закрываются.
- Смоделированные данные так и подписаны.
- У картинки есть текстовое описание.

## Связанные материалы

- [Временные ряды](../08-time-series/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Grafana](../../../observability/modules/04-grafana/overview.ru.md)

## Источники

- [Embedding in a web application server](https://matplotlib.org/stable/gallery/user_interfaces/web_application_server_sgskip.html)
- [Customizing with style sheets](https://matplotlib.org/stable/users/explain/customizing.html)
