---
title: "Упражнения: жадные алгоритмы"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: жадные алгоритмы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Раздать печенье

**Задача:** максимальное число детей, получивших печенье не меньше своего аппетита.

**Ожидаемый результат:**

```text
1 2
```

<details><summary>Подсказка</summary>

Отсортируй оба списка.

</details>

<details><summary>Решение</summary>

```python
def assign_cookies(greed, sizes):
    greed, sizes = sorted(greed), sorted(sizes)
    child = 0
    for size in sizes:
        if child < len(greed) and size >= greed[child]:
            child += 1
    return child

print(assign_cookies([1, 2, 3], [1, 1]), assign_cookies([1, 2], [1, 2, 3]))
```

```text
1 2
```

Самое маленькое подходящее печенье отдаём самому нетребовательному.

</details>

## 2. 🟡 Можно ли допрыгать

**Задача:** в каждой клетке — максимальная длина прыжка; достижим ли конец.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Следи за самой дальней достижимой клеткой.

</details>

<details><summary>Решение</summary>

```python
def can_reach(jumps):
    furthest = 0
    for i, step in enumerate(jumps):
        if i > furthest:
            return False
        furthest = max(furthest, i + step)
    return True

print(can_reach([2, 3, 1, 1, 4]), can_reach([3, 2, 1, 0, 4]))
```

```text
True False
```

Один проход вместо поиска по всем маршрутам.

</details>

## 3. 🔴 Заправки по кругу

**Задача:** найди станцию, с которой можно объехать круг, или `-1`.

**Ожидаемый результат:**

```text
3 -1
```

<details><summary>Подсказка</summary>

Если бак ушёл в минус, ни одна из пройденных станций не годится в старт.

</details>

<details><summary>Решение</summary>

```python
def gas_station(gas, cost):
    if sum(gas) < sum(cost):
        return -1
    start, tank = 0, 0
    for i, (g, c) in enumerate(zip(gas, cost)):
        tank += g - c
        if tank < 0:                      # no station up to i can be the start
            start, tank = i + 1, 0
    return start

print(gas_station([1, 2, 3, 4, 5], [3, 4, 5, 1, 2]), gas_station([2, 3, 4], [3, 4, 3]))
```

```text
3 -1
```

Существование решения следует из того, что топлива в сумме достаточно.

</details>
