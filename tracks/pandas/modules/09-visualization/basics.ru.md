---
title: "09 · Визуализация: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 09-visualization
part: 2
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Визуализация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [временные ряды](../08-time-series/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В таблице из 90 строк рост не виден, а на графике виден сразу. Но плохой график хуже таблицы: он убеждает в том, чего нет. К концу модуля читатель умеет:

- выбрать вид графика по вопросу;
- нарисовать его в Matplotlib и сохранить;
- не обмануть читателя осью.

## Модель: лист и рисунки на нём

**Figure** — лист бумаги: размер, фон, файл. **Axes** — один рисунок на листе: оси, линии, заголовок. На листе может быть несколько рисунков. Почти всё, что вы вызываете, — методы `axes`.

```mermaid
flowchart TB
  Q{what is the question?} -->|how it changed| L[line]
  Q -->|who is bigger| B[sorted bars]
  Q -->|how values are spread| H[histogram]
  Q -->|are two measures related| S[scatter]
  Q -->|two categories at once| M[heat map]
```

## Подготовка

```bash
python -m pip install pandas matplotlib
```

Общее оформление, файл `style.py`: без рамок, светлая сетка, заголовок слева.

```python
import matplotlib

matplotlib.use("Agg")  # draw into files, no window is needed
import matplotlib.pyplot as plt

BLUE, ORANGE, AQUA, GRAY = "#257de0", "#f47230", "#00b894", "#b5b5b5"
INK, MUTED = "#191919", "#666666"

plt.rcParams.update({
    "figure.figsize": (7, 3.6), "figure.dpi": 110, "figure.constrained_layout.use": True,
    "axes.spines.top": False, "axes.spines.right": False, "axes.edgecolor": "#cccccc",
    "axes.grid": True, "axes.grid.axis": "y", "grid.color": "#ececec", "axes.axisbelow": True,
    "axes.titlelocation": "left", "axes.titlesize": 12, "axes.titlecolor": INK, "axes.labelcolor": MUTED,
    "xtick.color": MUTED, "ytick.color": MUTED, "xtick.bottom": False, "ytick.left": False,
    "lines.linewidth": 2, "font.size": 10,
})
```

Данные, файл `data.py`:

```python
import numpy as np
import pandas as pd

rng = np.random.default_rng(7)
days = pd.date_range("2026-01-01", "2026-03-31", freq="D")
trend = np.linspace(20, 34, len(days))
sales = pd.Series((trend + 9 * (days.day_of_week >= 5) + rng.integers(-3, 4, len(days))).round(), index=days)

revenue = pd.Series({"sencha": 5400, "assam": 1800, "oolong": 3100, "matcha": 7200, "pu-erh": 900})
shops = pd.DataFrame({"Riga": [40, 42, 47, 55, 61, 70], "Porto": [52, 50, 51, 49, 50, 48], "Turin": [20, 22, 21, 25, 27, 26]},
                     index=pd.period_range("2026-01", periods=6, freq="M").strftime("%b"))
```

## Линия: как менялось

```python
import matplotlib.dates as mdates

from data import sales
from style import BLUE, GRAY, MUTED, plt

figure, axes = plt.subplots()
axes.plot(sales.index, sales, color=GRAY, linewidth=1)
average = sales.rolling(7).mean()
axes.plot(average.index, average, color=BLUE)
axes.set_title("Sales grew by half in three months")
axes.set_ylabel("packs a day")
axes.set_ylim(bottom=0)
axes.xaxis.set_major_locator(mdates.MonthLocator())
axes.xaxis.set_major_formatter(mdates.DateFormatter("%b"))
axes.annotate("7-day average", (average.index[-1], average.iloc[-1]), xytext=(6, 0), textcoords="offset points",
              va="center", color=MUTED, annotation_clip=False)
figure.savefig("line.png")
plt.close(figure)
```

![Линия: дневные продажи серым и среднее за 7 дней синим растут с января по март](./images/line.png)

Разбор:

- Серые дневные значения скачут из-за выходных, синее среднее показывает рост.
- Заголовок говорит вывод, а не «График продаж».
- Подпись стоит у конца линии: легенда не нужна.
- `savefig` пишет файл, `close` освобождает память.

## Столбцы: кто больше

```python
from data import revenue
from style import BLUE, plt

figure, axes = plt.subplots(figsize=(7, 2.8))
ordered = revenue.sort_values()
bars = axes.barh(ordered.index, ordered, color=BLUE, height=0.55)
axes.bar_label(bars, fmt="{:,.0f}", padding=4)
axes.set_title("Matcha brings the most money")
axes.set_xlabel("revenue in March, EUR")
axes.grid(False)
axes.set_xticks([])
axes.spines["bottom"].set_visible(False)
figure.savefig("bars.png")
plt.close(figure)
```

![Горизонтальные столбцы: матча 7200, сенча 5400, олонг 3100, ассам 1800, пуэр 900](./images/bars.png)

- Столбцы отсортированы, поэтому место каждого видно сразу.
- Горизонтальные столбцы оставляют место длинным названиям.
- Числа подписаны, поэтому ось и сетка убраны.
- Цвет один: это одна величина.

## Как обманывает ось

```python
from style import BLUE, GRAY, plt

figure, (cut, honest) = plt.subplots(1, 2, figsize=(7, 3))
months, values = ["Feb", "Mar"], [96, 100]
for axes, color, title in ((cut, GRAY, "The axis starts at 95: five times more?"), (honest, BLUE, "The axis starts at 0: 4 % more")):
    axes.bar(months, values, color=color, width=0.35)
    axes.set_title(title, fontsize=10)
cut.set_ylim(95, 100.5)
honest.set_ylim(0, 110)
figure.savefig("axis.png")
plt.close(figure)
```

![Два графика одних чисел 96 и 100: с осью от 95 разница кажется пятикратной, с осью от нуля — 4 процента](./images/axis.png)

Длина столбца и есть его значение, поэтому ось начинается с нуля. Для линии это не обязательно: она показывает изменение, а не длину, — но подпишите шкалу.

## Когда использовать

| Критерий | `df.plot()` | Matplotlib | seaborn | Plotly |
|---|---|---|---|---|
| строк кода | одна | десяток | одна–три | несколько |
| контроль деталей | через `axes` | полный | через `axes` | хороший |
| интерактивность | нет | почти нет | нет | да |
| результат | картинка | картинка | картинка | HTML |

## Попробуйте сами

<details>
<summary>Уберите `sort_values()` из столбцов.</summary>


Порядок станет случайным, и сравнивать соседние по величине сорта придётся глазами через весь рисунок.


</details>

<details>
<summary>Увеличьте окно среднего до 30.</summary>


Линия станет ровнее, но начнётся только с конца января.


</details>

## Ошибки новичка

- ❌ Круговая диаграмма из десяти долей → ✅ отсортированные столбцы.
- ❌ Две разные шкалы слева и справа → ✅ два графика рядом.
- ❌ Новый цвет каждому столбцу → ✅ один цвет.
- ❌ «График 1» в заголовке → ✅ вывод.

## Итоги

- Вопрос определяет вид графика.
- Столбцы — от нуля и по порядку.
- Подписи рядом с данными лучше легенды.

**Дальше:** данных становится миллион строк, и медленным делается всё, — [модуль 10](../10-performance-and-memory/overview.ru.md).

## Связанные материалы

- [Временные ряды](../08-time-series/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Grafana](../../../observability/modules/04-grafana/overview.ru.md)

## Источники

- [Matplotlib quick start](https://matplotlib.org/stable/users/explain/quick_start.html)
- [pandas: chart visualization](https://pandas.pydata.org/docs/user_guide/visualization.html)
