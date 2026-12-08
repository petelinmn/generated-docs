---
title: "Упражнения: иерархия памяти и кеши"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: иерархия памяти и кеши

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Классификация промахов

**Задача:** для полностью ассоциативного LRU-кеша пометь каждое обращение.

**Ожидаемый результат:**

```text
['compulsory', 'compulsory', 'compulsory', 'capacity', 'capacity']
```

<details><summary>Подсказка</summary>

Первичный — если элемент ещё не встречался.

</details>

<details><summary>Решение</summary>

```python
def classify(sequence, capacity):
    seen, cache, result = set(), [], []
    for x in sequence:
        if x in cache:
            cache.remove(x)
            result.append("hit")
        else:
            result.append("capacity" if x in seen else "compulsory")
            if len(cache) == capacity:
                cache.pop(0)
        cache.append(x)
        seen.add(x)
    return result

print(classify("abcab", 2))
```

```text
['compulsory', 'compulsory', 'compulsory', 'capacity', 'capacity']
```

Конфликтных промахов в полностью ассоциативном кеше не бывает.

</details>

## 2. 🟡 Геометрия кеша

**Задача:** по размеру, числу каналов и линии найди число наборов и биты адреса.

**Ожидаемый результат:**

```text
(64, 6, 6)
```

<details><summary>Подсказка</summary>

Размеры — степени двойки.

</details>

<details><summary>Решение</summary>

```python
def geometry(size, ways, line):
    sets = size // (ways * line)
    return sets, line.bit_length() - 1, sets.bit_length() - 1     # sets, offset bits, index bits

print(geometry(32 * 1024, 8, 64))
```

```text
(64, 6, 6)
```

Смещение и индекс по 6 бит, остальное — тег.

</details>

## 3. 🔴 Два уровня

**Задача:** посчитай среднее время доступа с L1 и L2.

**Ожидаемый результат:**

```text
2.2
```

<details><summary>Подсказка</summary>

Штраф промаха L1 — это AMAT уровня L2.

</details>

<details><summary>Решение</summary>

```python
def two_level(l1_hit, l1_miss, l2_hit, l2_miss, memory):
    return round(l1_hit + l1_miss * (l2_hit + l2_miss * memory), 2)

print(two_level(1, 0.05, 4, 0.2, 100))
```

```text
2.2
```

Формула вкладывается для любого числа уровней.

</details>
