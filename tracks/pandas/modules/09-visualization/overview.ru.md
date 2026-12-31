---
title: "09 · Визуализация"
lang: ru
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

# 09 · Визуализация

🌐 **Русский** · [English](overview.en.md)

> График отвечает на один вопрос. Сначала выбирают вопрос, затем вид графика и только потом цвета.

## Коротко

Модуль рисует продажи лавки линией, столбцами, гистограммой и тепловой картой и показывает, как ось обманывает читателя.

## Ключевые идеи

- Изменение во времени — линия, сравнение — столбцы, распределение — гистограмма.
- Столбцы начинаются с нуля.
- Вывод пишут в заголовке, имена — рядом с линиями.
- Цвет обозначает объект и не меняется между графиками.
- `Figure` — лист, `Axes` — рисунок на нём.

## Минимальный пример

Файлы `style.py` и `data.py` — в [базовой теории](basics.ru.md):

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

![Горизонтальные столбцы: выручка по сортам чая, матча первая](./images/bars.png)

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| быстро взглянуть на данные | `df.plot()` |
| отчёт, статья | Matplotlib |
| статистические графики одной строкой | seaborn |
| страница с подсказками при наведении | Plotly, Altair |
| одно число | просто число |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выбор графика, линия, столбцы, честная ось |
| [2. Продвинутая теория](advanced.ru.md) | несколько рядов, распределение, тепловая карта |
| [3. Экспертная теория](expert.ru.md) | `pyplot` и память, форматы, тесты, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 09-visualization level 5` |
| 6. Тесты | пока не создан — `/learn pandas 09-visualization level 6` |

## Связанные материалы

- [Временные ряды](../08-time-series/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Grafana](../../../observability/modules/04-grafana/overview.ru.md)
