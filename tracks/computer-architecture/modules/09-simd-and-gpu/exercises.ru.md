---
title: "Упражнения: SIMD и GPU"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: SIMD и GPU

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Скалярное произведение

**Задача:** посчитай с несколькими аккумуляторами-дорожками.

**Ожидаемый результат:**

```text
35
```

<details><summary>Подсказка</summary>

Сумма дорожек — в самом конце.

</details>

<details><summary>Решение</summary>

```python
def dot(a, b, width=4):
    lanes = [0] * width
    for i, (x, y) in enumerate(zip(a, b)):
        lanes[i % width] += x * y
    return sum(lanes)            # horizontal reduction at the end

print(dot([1, 2, 3, 4, 5], [5, 4, 3, 2, 1]))
```

```text
35
```

Горизонтальная редукция дорога, поэтому она одна.

</details>

## 2. 🟡 Подсчёт байтов

**Задача:** посчитай вхождения байта блоками.

**Ожидаемый результат:**

```text
5
```

<details><summary>Подсказка</summary>

Сравнение даёт маску.

</details>

<details><summary>Решение</summary>

```python
def count_byte(data, byte, width=8):
    total = 0
    for i in range(0, len(data), width):
        mask = [b == byte for b in data[i:i + width]]
        total += sum(mask)                       # population count of the mask
    return total

print(count_byte(b"abracadabra", ord("a")))
```

```text
5
```

Так работают быстрые реализации поиска по строкам.

</details>

## 3. 🔴 Параллельный префикс

**Задача:** построй префиксные суммы за логарифмическое число параллельных шагов.

**Ожидаемый результат:**

```text
[3, 4, 11, 11, 15, 16]
```

<details><summary>Подсказка</summary>

Удваивай шаг.

</details>

<details><summary>Решение</summary>

```python
def scan(values):
    out, step = values[:], 1
    while step < len(out):
        out = [v + (out[i - step] if i >= step else 0) for i, v in enumerate(out)]    # parallel step
        step *= 2
    return out

print(scan([3, 1, 7, 0, 4, 1]))
```

```text
[3, 4, 11, 11, 15, 16]
```

Всего операций больше, чем в последовательной версии, зато шагов меньше.

</details>
