---
title: "Упражнения: классы сложности"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 09-complexity-classes
part: 3
tags: [complexity-classes, certificate, polynomial-reduction, independent-set, partition, pseudo-polynomial]
status: draft
updated: 2026-12-09
---

# Упражнения: классы сложности

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
import itertools
```

## 1. Когда экспонента обгоняет полином

Найдите наименьшее `n`, при котором `2ⁿ > 1000·n³`.

<details><summary>Подсказка</summary>

Переберите `n` по возрастанию. Большая константа сдвигает точку пересечения, но не меняет победителя. См. [полиномиальное и экспоненциальное время](basics.ru.md#полиномиальное-и-экспоненциальное-время).
</details>

<details><summary>Решение</summary>

```python
n = next(n for n in range(1, 100) if 2**n > 1000 * n**3)
print(n, 2**(n - 1) < 1000 * (n - 1)**3)
```

```text
24 True
```

До `n = 23` полином больше (`8 388 608 < 12 167 000`), с `n = 24` экспонента побеждает навсегда.
</details>

## 2. Верификатор гамильтонова цикла

Напишите `verify_ham(adj, order)`: проверяет, что `order` — гамильтонов цикл графа (список смежности `adj`). Сколько времени занимает проверка?

<details><summary>Подсказка</summary>

Порядок должен содержать каждую вершину ровно один раз, а соседние (и последняя с первой) вершины — быть смежными. См. [класс NP](basics.ru.md#класс-np).
</details>

<details><summary>Решение</summary>

```python
def verify_ham(adj, order):
    n = len(adj)
    return sorted(order) == sorted(adj) and all(order[(i + 1) % n] in adj[order[i]] for i in range(n))

c5 = {i: {(i - 1) % 5, (i + 1) % 5} for i in range(5)}
print(verify_ham(c5, [0, 1, 2, 3, 4]), verify_ham(c5, [0, 2, 1, 3, 4]), verify_ham(c5, [0, 1, 2, 3]))
```

```text
True False False
```

Проверка — `O(n log n)` (сортировка) или `O(n)` с множеством: полиномиально, а поиск перебирает `(n − 1)!` порядков.
</details>

## 3. Независимое множество и покрытие графа Петерсена

Для графа Петерсена найдите размер наибольшего независимого множества `α` и наименьшего вершинного покрытия `τ` и проверьте `α + τ = 10`.

<details><summary>Подсказка</summary>

Граф строится как в [упражнениях по теории графов](../04-graph-theory/exercises.ru.md); переберите подмножества вершин. См. [цепочку сведений](advanced.ru.md#цепочка-3-sat-независимое-множество-клика).
</details>

<details><summary>Решение</summary>

```python
pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
E = {frozenset(e) for e in pet}

def max_indep(n, edges):
    best = 0
    for mask in range(1 << n):
        S = [i for i in range(n) if mask >> i & 1]
        if all(frozenset({a, b}) not in edges for a, b in itertools.combinations(S, 2)):
            best = max(best, len(S))
    return best

def min_vc(n, edges):
    for k in range(n + 1):
        for C in itertools.combinations(range(n), k):
            if all(any(v in C for v in e) for e in edges):
                return k

print(max_indep(10, E), min_vc(10, E))
```

```text
4 6
```

`4 + 6 = 10`: дополнение наибольшего независимого множества — наименьшее покрытие.
</details>

## 4. Проверка выполнимости

Формула `(x ∨ y ∨ z) ∧ (¬x ∨ ¬y ∨ z) ∧ (x ∨ ¬y ∨ ¬z)` задана как `[(1, 2, 3), (-1, -2, 3), (1, -2, -3)]`. Проверьте выполнимость перебором.

<details><summary>Подсказка</summary>

Переберите все `2³` наборов значений; дизъюнкция истинна, если истинен хотя бы один литерал. См. [теорему Кука — Левина](advanced.ru.md#теорема-кука-левина).
</details>

<details><summary>Решение</summary>

```python
def brute_sat(clauses, nvars):
    for bits in itertools.product((False, True), repeat=nvars):
        if all(any((bits[abs(l) - 1] if l > 0 else not bits[abs(l) - 1]) for l in c) for c in clauses):
            return True
    return False

print(brute_sat([(1, 2, 3), (-1, -2, 3), (1, -2, -3)], 3))
```

```text
True
```

Подходит, например, `x = y = z = True`: первая дизъюнкция истинна из-за `x`, вторая из-за `z`, третья из-за `x`. Перебор — `2ⁿ` наборов, проверка одного набора — линейна.
</details>

## 5. Разбиение множества

Задача разбиения: можно ли разбить числа на две группы с равными суммами? Сведите её к сумме подмножества и проверьте на `[3,1,1,2,2,1]`, `[1,2,5]`, `[1,1,1]`.

<details><summary>Подсказка</summary>

Если сумма нечётна, ответ «нет»; иначе нужно подмножество с суммой `сумма/2`. См. [сведения](advanced.ru.md#полиномиальное-сведение).
</details>

<details><summary>Решение</summary>

```python
def subset_sum_table(nums, target):
    dp = [False] * (target + 1)
    dp[0] = True
    for x in nums:
        for s in range(target, x - 1, -1):
            if dp[s - x]:
                dp[s] = True
    return dp[target]

def partition(nums):
    t = sum(nums)
    return t % 2 == 0 and subset_sum_table(nums, t // 2)

print(partition([3, 1, 1, 2, 2, 1]), partition([1, 2, 5]), partition([1, 1, 1]))
```

```text
True False False
```

Сведение — вычисление `сумма/2`, полиномиальное. Алгоритм остаётся псевдополиномиальным: его время зависит от величины чисел.
</details>
