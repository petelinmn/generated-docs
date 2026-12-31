---
title: "Упражнения: 04 · Выбор и фильтрация"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 04 · Выбор и фильтрация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `shop.py` — из [базовой теории](basics.ru.md).

## 1. Крупная выручка

**Задача:** выведите товары с выручкой больше 4000 и саму выручку, не меняя таблицу.

<details>
<summary>Подсказка</summary>


Посчитайте `Series` отдельно; `assign` добавляет столбец в копию.


</details>

<details>
<summary>Решение</summary>


```python
from shop import sales

revenue = sales["price"] * sales["sold"]
print(sales.loc[revenue > 4000, ["product"]].assign(revenue=revenue))
```

```bash
python ex1.py
```

```text
      product  revenue
p1     sencha     5400
p2      assam     9000
p4   longjing     4550
p5  gunpowder     4750
```


</details>

## 2. Уценка

**Задача:** снизьте на 10% цену товаров, проданных меньше 10 раз.

<details>
<summary>Подсказка</summary>


`loc` по маске с обеих сторон.


</details>

<details>
<summary>Решение</summary>


```python
from shop import sales

slow = sales["sold"] < 10
sales.loc[slow, "price"] = (sales.loc[slow, "price"] * 0.9).astype(int)
print(sales.loc[slow, ["product", "price"]].to_string(index=False))
```

```bash
python ex2.py
```

```text
 product  price
    puer    810
longjing    585
```

Цена приведена к `int`: столбец целочисленный, дробное значение в него записать нельзя без смены типа.


</details>

## 3. Цепочка

**Задача:** перепишите `df[df["kind"] == "green"]["price"] = 0` правильно.

<details>
<summary>Решение</summary>


```python
df.loc[df["kind"] == "green", "price"] = 0
```


</details>
