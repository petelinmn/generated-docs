---
title: "Упражнения: вероятностные структуры и рандомизация"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: вероятностные структуры и рандомизация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Счётный фильтр

**Задача:** замени биты счётчиками и покажи безопасное удаление.

**Ожидаемый результат:**

```text
(True, False)
```

<details><summary>Подсказка</summary>

Удаление уменьшает счётчики.

</details>

<details><summary>Решение</summary>

```python
def counting_bloom_ops():
    counts = [0] * 8
    positions = {"alice": [1, 4], "bob": [4, 6]}
    for name in positions:
        for p in positions[name]:
            counts[p] += 1
    for p in positions["alice"]:
        counts[p] -= 1
    return all(counts[p] for p in positions["bob"]), all(counts[p] for p in positions["alice"])

print(counting_bloom_ops())
```

```text
(True, False)
```

Удалять можно только то, что действительно добавляли.

</details>

## 2. 🟡 Частые элементы

**Задача:** найди кандидатов, встречающихся чаще `n/k` раз, с `k−1` счётчиками.

**Ожидаемый результат:**

```text
['a', 'b']
```

<details><summary>Подсказка</summary>

Алгоритм Мисры — Гриса.

</details>

<details><summary>Решение</summary>

```python
def majority(stream, k):
    counters = {}                               # Misra-Gries: at most k-1 candidates
    for x in stream:
        if x in counters:
            counters[x] += 1
        elif len(counters) < k - 1:
            counters[x] = 1
        else:
            counters = {key: c - 1 for key, c in counters.items() if c > 1}
    return sorted(counters)

stream = "a b a c a d a e a b b".split()
print(majority(stream, 3))
```

```text
['a', 'b']
```

Это кандидаты; точность подтверждается вторым проходом.

</details>

## 3. 🔴 Объединение скетчей

**Задача:** объедини регистры HyperLogLog за два дня.

**Ожидаемый результат:**

```text
[3, 4, 5, 1]
```

<details><summary>Подсказка</summary>

Регистр хранит максимум.

</details>

<details><summary>Решение</summary>

```python
def merge_registers(a, b):
    return [max(x, y) for x, y in zip(a, b)]      # sketch of the union

monday = [3, 0, 5, 1]
tuesday = [2, 4, 1, 1]
print(merge_registers(monday, tuesday))
```

```text
[3, 4, 5, 1]
```

Результат совпадает со скетчем объединённого потока.

</details>
