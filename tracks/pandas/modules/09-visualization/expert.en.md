---
title: "09 · Visualization: expert"
lang: en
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

# 09 · Visualization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## `pyplot` keeps state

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

`df.plot()` returned an ordinary `Axes`: its look can be finished. But `pyplot` remembers every figure until `close`: in a loop and on a server it is a memory leak.

## A chart as a function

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

A `Figure` created without `pyplot` is not registered anywhere: the garbage collector takes it, and in a web server threads do not disturb each other. Data and axes are checked and not pixels.

## Formats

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

SVG and PDF store shapes: sharp at any scale, but every dot is a separate element. For a cloud of dots `rasterized` is turned on: the dots become a picture, the labels stay text.

## Reference

| Needed | Call |
|---|---|
| several drawings | `plt.subplots(2, 3, sharex=True)` |
| a complex layout | `plt.subplot_mosaic("AAB;CCB")` |
| a logarithmic scale | `axes.set_yscale("log")` |
| the format of axis numbers | `axes.yaxis.set_major_formatter("{x:,.0f}")` |
| a band or a threshold | `axes.axhspan`, `axes.axhline` |
| errors | `axes.errorbar`, `axes.fill_between` |
| quartiles | `axes.boxplot`, `axes.violinplot` |
| density of dots | `axes.hexbin` |
| your own look as a file | `plt.style.use("shop.mplstyle")` |

## Gotchas

- A server without a screen needs `Agg`, otherwise there is an error about a display.
- `plt.show()` in a script stops it until the window is closed.
- `savefig` after `show` may save an empty sheet.
- An axis of categories is built in the order of appearance: the number strings `"10"` and `"9"` are not ordered by size.
- A logarithmic scale does not show zeros.
- A gap in the data breaks the line, which is honest; it should not be joined with a straight line.
- A font without Cyrillic draws rectangles; the default `DejaVu Sans` contains it.

## Interview questions

<details>
<summary>How does a `Figure` differ from `Axes`?</summary>


A sheet and a drawing on it.


</details>

<details>
<summary>Why do bars start at zero?</summary>


The reader compares lengths.


</details>

<details>
<summary>What is bad about an axis with two scales?</summary>


The crossing and the slope depend on the chosen limits and not on the data.


</details>

<details>
<summary>When does the mean not suit?</summary>


When the distribution is asymmetric or has several peaks.


</details>

<details>
<summary>How do you make a chart accessible?</summary>


Labels next to the data, checked colours, a text description.


</details>

<details>
<summary>Why does memory grow when charts are built in a loop?</summary>


`pyplot` keeps figures that are not closed.


</details>

<details>
<summary>PNG or SVG?</summary>


SVG for lines and text, PNG for many dots.


</details>

<details>
<summary>How do you check a chart with a test?</summary>


Check the properties of `axes`: data, limits, labels.


</details>

<details>
<summary>How do you show ten series?</summary>


Small drawings with a common scale or highlighting one series.


</details>

<details>
<summary>When is a chart not needed?</summary>


For one or two numbers: it is easier to write them.


</details>

## Code review checklist

- The title states the conclusion, the units are given.
- Bars start at zero.
- Colours are assigned to objects.
- Figures are closed.
- Simulated data is labelled as such.
- A picture has a text description.

## Related materials

- [Time series](../08-time-series/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Grafana](../../../observability/modules/04-grafana/overview.en.md)

## Sources

- [Embedding in a web application server](https://matplotlib.org/stable/gallery/user_interfaces/web_application_server_sgskip.html)
- [Customizing with style sheets](https://matplotlib.org/stable/users/explain/customizing.html)
