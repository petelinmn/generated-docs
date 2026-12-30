---
title: "Упражнения: Распределённая обработка"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (по документации)"
status: draft
updated: 2026-12-30
---

# Упражнения: Распределённая обработка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Распределение

**Задача:** вывести пять самых частых ключей.

**Ожидаемый результат:** `marketplace` первым.

<details><summary>Подсказка</summary>

`Counter.most_common`.

</details>

<details><summary>Решение</summary>

```python
print(Counter(k for k, _ in orders).most_common(5))
```

</details>

## 2. 🟡 Две ступени

**Задача:** посчитать суммы по ключам с солью и проверить, что итог тот же.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

`rsplit("#", 1)`.

</details>

<details><summary>Решение</summary>

```python
first = Counter()
for i, (key, amount) in enumerate(orders):
    first[f"{key}#{i % 8}"] += amount
final = Counter()
for salted_key, amount in first.items():
    final[salted_key.rsplit("#", 1)[0]] += amount
direct = Counter()
for key, amount in orders:
    direct[key] += amount
print(final == direct)
```

</details>

## 3. 🔴 Медиана

**Задача:** показать, что медиана медиан не равна медиане.

**Ожидаемый результат:** два разных числа.

<details><summary>Подсказка</summary>

`statistics.median`.

</details>

<details><summary>Решение</summary>

```python
from statistics import median
a, b = [1, 2, 3], [10, 20, 30, 40, 50]
print(median([median(a), median(b)]), median(a + b))  # 16.0 15.0
```

</details>
