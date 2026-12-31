---
title: "09 · Visualization"
lang: en
track: pandas
kind: module
doc: overview
slug: 09-visualization
part: 2
levels: [1, 2, 3, 4]
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Visualization

🌐 [Русский](overview.ru.md) · **English**

> A chart answers one question. First the question is chosen, then the kind of chart and only then the colours.

## In short

The module draws the stall's sales with a line, bars, a histogram and a heat map and shows how an axis deceives the reader.

## Key ideas

- A change over time is a line, a comparison is bars, a distribution is a histogram.
- Bars start at zero.
- The conclusion is written in the title, names go next to the lines.
- A colour denotes an object and does not change between charts.
- `Figure` is a sheet, `Axes` a drawing on it.

## Minimal example

The files `style.py` and `data.py` are in [the basics](basics.en.md):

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

![Horizontal bars: revenue by kinds of tea, matcha comes first](./images/bars.png)

## When to use it and when not

| Task | Tool |
|---|---|
| a quick look at data | `df.plot()` |
| a report, an article | Matplotlib |
| statistical charts in one line | seaborn |
| a page with hints on hover | Plotly, Altair |
| one number | just the number |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | choosing a chart, a line, bars, an honest axis |
| [2. Advanced](advanced.en.md) | several series, a distribution, a heat map |
| [3. Expert](expert.en.md) | `pyplot` and memory, formats, tests, a reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 09-visualization level 5` |
| 6. Tests | not created yet — `/learn pandas 09-visualization level 6` |

## Related materials

- [Time series](../08-time-series/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Grafana](../../../observability/modules/04-grafana/overview.en.md)
