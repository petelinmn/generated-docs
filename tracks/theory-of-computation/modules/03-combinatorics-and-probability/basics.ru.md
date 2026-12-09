---
title: "Комбинаторика и вероятность: основы"
lang: ru
track: theory-of-computation
kind: module
doc: basics
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, permutations, combinations, binomial, probability, conditional-probability, expectation]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Комбинаторика и вероятность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Множества, отношения, функции](../02-sets-relations-functions/overview.ru.md) · **Время:** ~3 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+). Дроби — через `fractions.Fraction`, чтобы результат был точным.

## Зачем это нужно

Сколько паролей длины 8 из 62 символов? Сколько проверок сделает перебор? Насколько вероятна коллизия хеша? Сколько в среднем попыток до успеха? На такие вопросы отвечают комбинаторика и вероятность.

## Правила счёта

- **Сумма:** если выбор делается *или* из `n` вариантов, *или* из `m` (не пересекающихся), всего `n + m`.
- **Произведение:** если шаги независимы, число вариантов перемножается: двоичная строка длины 4 — `2·2·2·2 = 16`.

```python
import itertools, math
print(len(list(itertools.product("01", repeat=4))), 2 ** 4)
```

```text
16 16
```

## Перестановки, размещения, сочетания

| Что | Формула | Python |
|---|---|---|
| перестановки `n` элементов | `n!` | `math.factorial(n)` |
| размещения (порядок важен) | `P(n, k) = n!/(n−k)!` | `math.perm(n, k)` |
| сочетания (порядок не важен) | `C(n, k) = n!/(k!(n−k)!)` | `math.comb(n, k)` |

```python
print(math.factorial(5), math.perm(5, 3), math.comb(5, 3), math.comb(52, 5))
print(len(list(itertools.permutations(range(5), 3))), len(list(itertools.combinations(range(5), 3))))
```

```text
120 60 10 2598960
60 10
```

Из 5 элементов можно составить 60 упорядоченных троек и 10 неупорядоченных (на каждую неупорядоченную приходится `3! = 6` порядков). Рук в покере из 5 карт колоды в 52 — `2 598 960`.

## Биномиальные коэффициенты

`C(n, k)` — число способов выбрать `k` из `n`; это коэффициенты в разложении `(x + y)ⁿ` и числа треугольника Паскаля: `C(n, k) = C(n−1, k−1) + C(n−1, k)`.

```python
row = [1]
for _ in range(5):
    row = [1] + [a + b for a, b in zip(row, row[1:])] + [1]
print(row, [math.comb(6, k) for k in range(7)])
print(sum(math.comb(10, k) for k in range(11)) == 2 ** 10)
print(all(math.comb(n, k) == math.comb(n - 1, k - 1) + math.comb(n - 1, k) for n in range(2, 15) for k in range(1, n)))
x, y = 3, 5
print(sum(math.comb(7, k) * x ** k * y ** (7 - k) for k in range(8)) == (x + y) ** 7)
```

```text
[1, 5, 10, 10, 5, 1] [1, 6, 15, 20, 15, 6, 1]
True
True
True
```

Сумма строки равна `2ⁿ` (число подмножеств из [модуля 02](../02-sets-relations-functions/basics.ru.md#булеан-и-декартово-произведение)): подмножества размера `k` — это `C(n, k)`.

## Вероятность

**Пространство исходов** `S` — множество всех результатов опыта, **событие** — его подмножество. Если исходы равновозможны, `P(A) = |A| / |S|`. Бросаем два кубика, `S` — 36 пар:

```python
from fractions import Fraction as F
S = list(itertools.product(range(1, 7), repeat=2))
P = lambda ev: F(sum(1 for s in S if ev(s)), len(S))
print(P(lambda s: sum(s) == 7), P(lambda s: s[0] == 6), P(lambda s: sum(s) >= 10))
```

```text
1/6 1/6 1/12
```

Сумма 7 — самая вероятная: шесть пар из 36. Значение `0 ≤ P(A) ≤ 1`, `P(не A) = 1 − P(A)`, а для несовместных событий `P(A ∪ B) = P(A) + P(B)`.

## Условная вероятность и независимость

**Условная вероятность** — вероятность `A`, если известно, что `B` произошло: `P(A|B) = P(A ∩ B) / P(B)`.

```python
A = lambda s: sum(s) >= 10
B = lambda s: s[0] == 6
print(P(lambda s: A(s) and B(s)) / P(B))
print(P(lambda s: sum(s) == 7 and s[0] == 3) == P(lambda s: sum(s) == 7) * P(lambda s: s[0] == 3))
```

```text
1/2
True
```

Если первый кубик показал 6, вероятность суммы не меньше 10 — `1/2` (против `1/12` без условия). События `A` и `B` **независимы**, если `P(A ∩ B) = P(A)·P(B)`: «сумма 7» и «на первом 3» независимы.

## Математическое ожидание

**Матожидание** случайной величины — среднее значение, взвешенное вероятностями: `E[X] = Σ x·P(X = x)`.

```python
print(sum(F(k, 6) for k in range(1, 7)))
print(sum(F(s[0] + s[1], 36) for s in S))
```

```text
7/2
7
```

Один кубик в среднем даёт `7/2`, сумма двух — `7`: ожидание суммы равно сумме ожиданий.

## Частые ошибки новичков

- ❌ Путать размещения и сочетания → ✅ если порядок важен, `P(n, k)`; иначе `C(n, k)`.
- ❌ Считать исходы равновозможными без обоснования → ✅ «выпадет или нет» — не 1/2.
- ❌ Складывать вероятности пересекающихся событий → ✅ вычтите пересечение.
- ❌ Считать «несовместные» и «независимые» одним и тем же → ✅ несовместные события с ненулевой вероятностью зависимы.
- ❌ Считать вероятности в `float` там, где нужна точность → ✅ `Fraction`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). Назад: [02 · Множества, отношения, функции](../02-sets-relations-functions/overview.ru.md).
- [Алгоритмы: анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md) — перебор и его размер.

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `math.comb`, `math.perm`](https://docs.python.org/3/library/math.html#math.comb), [`fractions`](https://docs.python.org/3/library/fractions.html), [`itertools`](https://docs.python.org/3/library/itertools.html)
