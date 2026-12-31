---
title: "Упражнения: 09 · Визуализация"
lang: ru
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

# Упражнения: 09 · Визуализация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Нужны `style.py` и `data.py`.

## 1. Изменение за полгода

**Задача:** покажите столбцами, на сколько изменилось число заказов каждого магазина с января по июнь; рост и падение — разными цветами.

<details>
<summary>Подсказка</summary>


`shops.iloc[-1] - shops.iloc[0]` и `axvline(0)`.


</details>

<details>
<summary>Решение</summary>


```python
change = (shops.iloc[-1] - shops.iloc[0]).sort_values()
figure, axes = plt.subplots()
bars = axes.barh(change.index, change, color=[BLUE if v > 0 else ORANGE for v in change], height=0.5)
axes.bar_label(bars, fmt="{:+.0f}", padding=4)
axes.axvline(0, color=MUTED, linewidth=1)
axes.set_title("Riga added thirty orders, Porto lost four")
```

Знак подписан, поэтому цвет — не единственная подсказка.


</details>

## 2. Исправьте график

**Задача:** коллега показал выручку линией слева и число заказов линией справа, с двумя шкалами. Что предложить?

<details>
<summary>Решение</summary>


Два рисунка друг под другом с общей осью времени (`subplots(2, 1, sharex=True)`) или оба ряда в процентах к январю на одной шкале. Две шкалы можно подогнать так, что линии пересекутся где угодно.


</details>

## 3. Отчёт одной функцией

**Задача:** функция `report(shops, folder)` сохраняет по картинке на магазин и не копит память.

<details>
<summary>Решение</summary>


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
