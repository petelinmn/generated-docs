---
title: "09 · Visualization: basics"
lang: en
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

# 09 · Visualization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [time series](../08-time-series/basics.en.md) · **Time:** ~1 h

## What this module is about

Growth is not visible in a table of 90 rows, and on a chart it is visible at once. But a bad chart is worse than a table: it convinces of something that is not there. By the end of the module the reader can:

- choose the kind of chart by the question;
- draw it in Matplotlib and save it;
- not deceive the reader with an axis.

## Model: a sheet and drawings on it

A **Figure** is a sheet of paper: the size, the background, the file. **Axes** is one drawing on the sheet: the axes, lines, title. A sheet may have several drawings. Almost everything you call is a method of `axes`.

```mermaid
flowchart TB
  Q{what is the question?} -->|how it changed| L[line]
  Q -->|who is bigger| B[sorted bars]
  Q -->|how values are spread| H[histogram]
  Q -->|are two measures related| S[scatter]
  Q -->|two categories at once| M[heat map]
```

## Setup

```bash
python -m pip install pandas matplotlib
```

The common look, the file `style.py`: no frames, a light grid, the title on the left.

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

The data, the file `data.py`:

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

## A line: how it changed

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

![A line: daily sales in grey and the 7-day average in blue grow from January to March](./images/line.png)

Walkthrough:

- Grey daily values jump because of weekends, the blue average shows the growth.
- The title states the conclusion and not "A sales chart".
- The label stands at the end of the line: no legend is needed.
- `savefig` writes a file, `close` frees the memory.

## Bars: who is bigger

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

![Horizontal bars: matcha 7,200, sencha 5,400, oolong 3,100, assam 1,800, pu-erh 900](./images/bars.png)

- The bars are sorted, so the place of each is visible at once.
- Horizontal bars leave room for long names.
- The numbers are labelled, so the axis and the grid are removed.
- There is one colour: this is one measure.

## How an axis deceives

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

![Two charts of the same numbers 96 and 100: with an axis from 95 the difference looks fivefold, with an axis from zero it is 4 percent](./images/axis.png)

The length of a bar is its value, so the axis starts at zero. For a line this is not mandatory: it shows a change and not a length, but label the scale.

## When to use

| Criterion | `df.plot()` | Matplotlib | seaborn | Plotly |
|---|---|---|---|---|
| lines of code | one | about ten | one to three | several |
| control of details | through `axes` | full | through `axes` | good |
| interactivity | no | almost none | no | yes |
| the result | a picture | a picture | a picture | HTML |

## Try it yourself

<details>
<summary>Remove `sort_values()` from the bars.</summary>


The order becomes arbitrary, and kinds of similar size have to be compared by eye across the whole drawing.


</details>

<details>
<summary>Increase the window of the average to 30.</summary>


The line becomes smoother but starts only at the end of January.


</details>

## Beginner mistakes

- ❌ A pie chart of ten slices → ✅ sorted bars.
- ❌ Two different scales on the left and right → ✅ two charts side by side.
- ❌ A new colour for every bar → ✅ one colour.
- ❌ "Chart 1" in the title → ✅ the conclusion.

## Summary

- The question determines the kind of chart.
- Bars start at zero and go in order.
- Labels next to the data are better than a legend.

**Next:** the data grows to a million rows, and everything becomes slow: [module 10](../10-performance-and-memory/overview.en.md).

## Related materials

- [Time series](../08-time-series/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Grafana](../../../observability/modules/04-grafana/overview.en.md)

## Sources

- [Matplotlib quick start](https://matplotlib.org/stable/users/explain/quick_start.html)
- [pandas: chart visualization](https://pandas.pydata.org/docs/user_guide/visualization.html)
