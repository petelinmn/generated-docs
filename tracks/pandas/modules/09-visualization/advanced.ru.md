---
title: "09 · Визуализация: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 09-visualization
part: 2
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Визуализация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Несколько рядов

```python
from data import shops
from style import AQUA, BLUE, INK, ORANGE, plt

figure, axes = plt.subplots()
for name, color in zip(shops.columns, (BLUE, ORANGE, AQUA)):
    axes.plot(shops.index, shops[name], color=color)
    axes.plot(shops.index[-1], shops[name].iloc[-1], "o", color=color, markersize=7, markeredgecolor="white")
    axes.annotate(name, (len(shops) - 1, shops[name].iloc[-1]), xytext=(9, 0), textcoords="offset points",
                  va="center", color=INK, annotation_clip=False)
axes.set_title("Riga overtook Porto in April")
axes.set_ylabel("orders a day")
axes.set_ylim(bottom=0)
figure.savefig("lines.png")
plt.close(figure)
```

![Три линии: Рига растёт и обгоняет Порту в апреле, Турин внизу](./images/lines.png)

Имена стоят у концов линий, поэтому смысл не зависит от цвета: его различают не все. Цвета взяты из набора, проверенного на цветовую слепоту. За Ригой закреплён синий на всех графиках отчёта.

Когда рядов больше четырёх, линии превращаются в клубок. Тогда каждый ряд получает свой рисунок, а остальные видны серым:

```python
from data import shops
from style import BLUE, GRAY, plt

figure, panels = plt.subplots(1, 3, figsize=(7, 2.6), sharey=True)
for axes, name in zip(panels, shops.columns):
    for other in shops.columns.drop(name):
        axes.plot(shops.index, shops[other], color=GRAY, linewidth=1)
    axes.plot(shops.index, shops[name], color=BLUE)
    axes.set_title(name, fontsize=11)
    axes.set_xticks([0, 5])
panels[0].set_ylim(bottom=0)
panels[0].set_ylabel("orders a day")
figure.savefig("panels.png")
plt.close(figure)
```

![Три рисунка рядом: на каждом выделен один магазин, остальные серые](./images/panels.png)

`sharey=True` даёт общую шкалу: без неё рисунки нельзя сравнивать.

## Распределение

```python
import numpy as np

from style import BLUE, MUTED, plt

rng = np.random.default_rng(3)
checks = np.concatenate([rng.normal(12, 3, 700), rng.normal(45, 6, 120)]).clip(1)
figure, axes = plt.subplots(figsize=(7, 3))
axes.hist(checks, bins=np.arange(0, 66, 2), color=BLUE, edgecolor="white", linewidth=1.5)
axes.axvline(checks.mean(), color=MUTED, linestyle=(0, (6, 4)), linewidth=1.5)
axes.annotate(f"mean {checks.mean():.0f} EUR: describes neither group", (checks.mean(), 105), xytext=(6, 0),
              textcoords="offset points", color=MUTED)
axes.set_title("Two kinds of customers: a cup and a gift set")
axes.set_xlabel("check, EUR (simulated data)")
axes.set_ylabel("checks")
figure.savefig("spread.png")
plt.close(figure)
```

![Гистограмма чеков с двумя горбами: около 12 и около 45 евро; среднее 17 стоит между ними](./images/spread.png)

Среднее не описывает ни одну из двух групп. Посмотрите распределение, прежде чем считать среднее. Ширина столбика влияет на вид: попробуйте несколько.

## Две категории сразу

```python
import numpy as np
from matplotlib.colors import LinearSegmentedColormap

from style import plt

rng = np.random.default_rng(5)
names = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"]
hours = np.arange(9, 20)
base = 10 + 14 * np.exp(-((hours - 13) ** 2) / 5) + 18 * np.exp(-((hours - 18) ** 2) / 3)
orders = np.array([base * (1.5 if day >= 5 else 1) + rng.normal(0, 2, len(hours)) for day in range(7)])

figure, axes = plt.subplots(figsize=(7, 3.2))
blues = LinearSegmentedColormap.from_list("blues", ["#cce3fd", "#338ced", "#0e3d7e"])  # one hue: light means few
picture = axes.pcolormesh(hours, np.arange(7), orders, cmap=blues, edgecolors="white", linewidth=2)
axes.set_yticks(range(7), names)
axes.set_xticks(hours)
axes.invert_yaxis()
axes.grid(False)
axes.spines[:].set_visible(False)
axes.set_title("The busiest time is weekend evenings (simulated data)")
axes.set_xlabel("hour")
figure.colorbar(picture, label="orders").outline.set_visible(False)
figure.savefig("heat.png")
plt.close(figure)
```

![Тепловая карта: дни недели по строкам, часы по столбцам; темнее всего вечер субботы](./images/heat.png)

Для величины берут один цвет от светлого к тёмному. Радуга (`jet`) создаёт границы, которых в данных нет.

## Связанные материалы

- [Временные ряды](../08-time-series/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Grafana](../../../observability/modules/04-grafana/overview.ru.md)

## Источники

- [Choosing colormaps](https://matplotlib.org/stable/users/explain/colors/colormaps.html)
- [Annotations](https://matplotlib.org/stable/users/explain/text/annotations.html)
