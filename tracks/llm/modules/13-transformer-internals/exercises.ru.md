---
title: "Упражнения: трансформер"
lang: ru
track: llm
kind: module
doc: exercises
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Упражнения: трансформер

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Softmax

**Задача:** напишите устойчивый `softmax(xs)` и проверьте, что сумма равна 1.

**Ожидаемый результат:** `1.0` для `[1, 2, 3]` и для `[1000, 1001]`.

<details><summary>Подсказка</summary>

Вычтите максимум перед `exp`.

</details>

<details><summary>Решение</summary>

```python
import math

def softmax(xs):
    m = max(xs)
    es = [math.exp(x - m) for x in xs]
    s = sum(es)
    return [e / s for e in es]

print(round(sum(softmax([1, 2, 3])), 6), round(sum(softmax([1000, 1001])), 6))   # 1.0 1.0
```

</details>

## 2. 🟢 Маска

**Задача:** напишите `mask_future(row, pos)`, ставящую `-inf` для позиций после `pos`.

**Ожидаемый результат:** `[1, 2, -inf]` для `[1, 2, 3]` и `pos=1`.

<details><summary>Подсказка</summary>

Сравните индекс с `pos`.

</details>

<details><summary>Решение</summary>

```python
def mask_future(row, pos):
    return [x if j <= pos else float("-inf") for j, x in enumerate(row)]

print(mask_future([1, 2, 3], 1))   # [1, 2, -inf]
```

</details>

## 3. 🟡 Внимание

**Задача:** реализуйте `attention(q, keys, values)` и проверьте, что при одном ключе выход равен значению.

**Ожидаемый результат:** `[3.0, 4.0]` для одного ключа и значения `[3, 4]`.

<details><summary>Подсказка</summary>

Вес единственного ключа равен 1.

</details>

<details><summary>Решение</summary>

```python
import math

def attention(q, keys, values):
    sc = [sum(a * b for a, b in zip(q, k)) / math.sqrt(len(q)) for k in keys]
    m = max(sc)
    es = [math.exp(s - m) for s in sc]
    t = sum(es)
    w = [e / t for e in es]
    return [sum(wi * v[i] for wi, v in zip(w, values)) for i in range(len(values[0]))]

print(attention([1.0, 0.0], [[5.0, 5.0]], [[3.0, 4.0]]))   # [3.0, 4.0]
```

</details>

## 4. 🔴 Подсчёт работы кэша

**Задача:** напишите функции числа вычислений ключей/значений без кэша и с кэшем для `n` токенов.

**Ожидаемый результат:** для `n=6`: 21 и 6.

<details><summary>Подсказка</summary>

Без кэша на шаге `t` пересчитывается `t` токенов.

</details>

<details><summary>Решение</summary>

```python
def no_cache(n):
    return sum(range(1, n + 1))

def with_cache(n):
    return n

print(no_cache(6), with_cache(6))   # 21 6
```

</details>
