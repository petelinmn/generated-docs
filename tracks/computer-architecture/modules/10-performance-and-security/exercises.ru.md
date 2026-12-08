---
title: "Упражнения: измерение производительности и аппаратные уязвимости"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: измерение производительности и аппаратные уязвимости

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Честное ускорение

**Задача:** посчитай ускорение по медианам двух серий.

**Ожидаемый результат:**

```text
2.02
```

<details><summary>Подсказка</summary>

Медиана устойчива к выбросам.

</details>

<details><summary>Решение</summary>

```python
from statistics import median

def speedup(before, after):
    return round(median(before) / median(after), 2)

print(speedup([100, 102, 98, 300, 101], [50, 51, 49, 52, 50]))
```

```text
2.02
```

Среднее из-за выброса 300 показало бы большее ускорение, чем есть.

</details>

## 2. 🟡 Разбор выборок

**Задача:** найди функцию с наибольшим собственным и суммарным временем.

**Ожидаемый результат:**

```text
(('parse', 2), ('main', 4))
```

<details><summary>Подсказка</summary>

Собственное — вершина стека.

</details>

<details><summary>Решение</summary>

```python
def hottest(samples):
    from collections import Counter
    self_time = Counter(stack[-1] for stack in samples)
    total_time = Counter(f for stack in samples for f in set(stack))
    return self_time.most_common(1)[0], total_time.most_common(1)[0]

samples = [("main", "load"), ("main", "load", "parse"), ("main", "load", "parse"), ("main", "save")]
print(hottest(samples))
```

```text
(('parse', 2), ('main', 4))
```

Суммарно лидирует `main`, но оптимизировать нужно `parse`.

</details>

## 3. 🔴 Проверка подписи

**Задача:** проверь HMAC без утечки по времени.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

`hmac.compare_digest`.

</details>

<details><summary>Решение</summary>

```python
import hmac, hashlib

def verify(key, message, tag):
    expected = hmac.new(key, message, hashlib.sha256).digest()
    return hmac.compare_digest(expected, tag)          # time does not depend on the first mismatch

key = b"k" * 32
good = hmac.new(key, b"hi", hashlib.sha256).digest()
print(verify(key, b"hi", good), verify(key, b"hi", bytes(32)))
```

```text
True False
```

Сравнивают вычисленное значение с присланным за время, не зависящее от содержимого.

</details>
