---
title: "Упражнения: множества, отношения, функции"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 02-sets-relations-functions
part: 1
tags: [sets, relations, partial-order, closure, cardinality]
status: draft
updated: 2026-12-09
---

# Упражнения: множества, отношения, функции

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами.

## 1. Законы де Моргана для множеств

В универсуме `U = {0,…,9}` проверьте оба закона де Моргана для `X = {1, 2, 3}` и `Y = {3, 4, 5}`.

<details><summary>Подсказка</summary>

Дополнение — это `U - X`. См. [булеан и декартово произведение](basics.ru.md#булеан-и-декартово-произведение).

</details>

<details><summary>Решение</summary>

```python
U = set(range(10)); X = {1, 2, 3}; Y = {3, 4, 5}
print(U - (X | Y) == (U - X) & (U - Y), U - (X & Y) == (U - X) | (U - Y))
```

```text
True True
```

</details>

## 2. Отношение и его классы

Задайте на `{1, 2, 3, 4}` отношение «числа одной чётности», проверьте три свойства и найдите классы эквивалентности.

<details><summary>Подсказка</summary>

Множество пар `(a, b)` с `(a - b) % 2 == 0`. См. [отношения](basics.ru.md#отношения).

</details>

<details><summary>Решение</summary>

```python
S = range(1, 5)
R = {(a, b) for a in S for b in S if (a - b) % 2 == 0}
refl = all((a, a) in R for a in S)
sym = all((b, a) in R for a, b in R)
trans = all((a, d) in R for a, b in R for c, d in R if b == c)
print(refl, sym, trans)

def classes(S, R):
    seen, out = set(), []
    for a in S:
        if a in seen:
            continue
        c = {b for b in S if (a, b) in R}
        out.append(sorted(c)); seen |= c
    return out

print(classes(S, R))
```

```text
True True True
[[1, 3], [2, 4]]
```

</details>

## 3. Делимость как порядок

На `{1,…,12}` найдите максимальные элементы отношения делимости и пары диаграммы Хассе, содержащие `6` как меньший элемент.

<details><summary>Подсказка</summary>

Максимальный — нет `b ≠ a`, кратного `a`. Покрывающая пара — нет промежуточного `c`. См. [частичные порядки](advanced.ru.md#частичные-порядки).

</details>

<details><summary>Решение</summary>

```python
from itertools import product
D = {(a, b) for a in range(1, 13) for b in range(1, 13) if b % a == 0}
cover = [(a, b) for a, b in D if a != b
         and not any(c not in (a, b) and (a, c) in D and (c, b) in D for c in range(1, 13))]
print([a for a in range(1, 13) if not any(b != a and (a, b) in D for b in range(1, 13))])
print(sorted(p for p in cover if p[0] == 6))
```

```text
[7, 8, 9, 10, 11, 12]
[(6, 12)]
```

От `6` покрывающая пара одна: `6 → 12` (`18` вне диапазона).

</details>

## 4. Транзитивное замыкание

Найдите транзитивное замыкание отношения `{(1,2), (2,3), (3,4)}` на `{1,…,4}`.

<details><summary>Подсказка</summary>

Алгоритм Уоршелла: внешний цикл — по промежуточной вершине. См. [транзитивное замыкание](advanced.ru.md#транзитивное-замыкание).

</details>

<details><summary>Решение</summary>

```python
def closure(S, R):
    R = set(R)
    for k in S:
        for i in S:
            for j in S:
                if (i, k) in R and (k, j) in R:
                    R.add((i, j))
    return R

print(sorted(closure(range(1, 5), {(1, 2), (2, 3), (3, 4)})))
```

```text
[(1, 2), (1, 3), (1, 4), (2, 3), (2, 4), (3, 4)]
```

</details>

## 5. Диагональ Кантора

Для четырёх двоичных последовательностей длины 4 постройте последовательность, отличную от каждой из них, и проверьте.

<details><summary>Подсказка</summary>

Инвертируйте `i`-й бит `i`-й последовательности. См. [диагональный аргумент](advanced.ru.md#диагональный-аргумент-кантора).

</details>

<details><summary>Решение</summary>

```python
seqs = [[0, 1, 0, 1], [1, 1, 1, 0], [0, 0, 1, 1], [1, 0, 0, 0]]
diag = [1 - seqs[i][i] for i in range(4)]
print(diag, all(diag != s for s in seqs))
```

```text
[1, 0, 0, 1] True
```

Построенная последовательность отличается от `i`-й в позиции `i`, поэтому её нет в списке.

</details>
