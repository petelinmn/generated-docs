---
title: "Exercises: 09 · Visualization"
lang: en
track: pandas
kind: module
doc: exercises
slug: 09-visualization
part: 2
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Visualization

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. `style.py` and `data.py` are needed.

## 1. A change over half a year

**Task:** show with bars how much the number of orders of every shop changed from January to June; growth and decline in different colours.

<details>
<summary>Hint</summary>


`shops.iloc[-1] - shops.iloc[0]` and `axvline(0)`.


</details>

<details>
<summary>Solution</summary>


```python
change = (shops.iloc[-1] - shops.iloc[0]).sort_values()
figure, axes = plt.subplots()
bars = axes.barh(change.index, change, color=[BLUE if v > 0 else ORANGE for v in change], height=0.5)
axes.bar_label(bars, fmt="{:+.0f}", padding=4)
axes.axvline(0, color=MUTED, linewidth=1)
axes.set_title("Riga added thirty orders, Porto lost four")
```

The sign is labelled, so the colour is not the only hint.


</details>

## 2. Fix a chart

**Task:** a colleague showed revenue as a line on the left and the number of orders as a line on the right, with two scales. What do you suggest?

<details>
<summary>Solution</summary>


Two drawings one under another with a common time axis (`subplots(2, 1, sharex=True)`) or both series in percent of January on one scale. Two scales can be adjusted so that the lines cross anywhere.


</details>

## 3. A report with one function

**Task:** the function `report(shops, folder)` saves a picture per shop and does not accumulate memory.

<details>
<summary>Solution</summary>


```python
def report(shops, folder: Path):
    folder.mkdir(exist_ok=True)
    top = shops.max().max() * 1.05
    for name, orders in shops.items():
        figure = Figure(figsize=(6, 3), layout="constrained")
        axes = figure.subplots()
        axes.plot(orders.index, orders)
        axes.set_ylim(0, top)  # the same scale in every file
        axes.set_title(name)
        figure.savefig(folder / f"{name.lower()}.png")
```


</details>
