---
title: "Множества, отношения, функции: основы"
lang: ru
track: theory-of-computation
kind: module
doc: basics
slug: 02-sets-relations-functions
part: 1
tags: [sets, power-set, cartesian-product, relations, equivalence-relation, functions]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Множества, отношения, функции: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Логика и доказательства](../01-logic-and-proofs/overview.ru.md) · **Время:** ~2 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+).

## Зачем это нужно

Таблица БД — это множество строк, внешний ключ — функция, «пользователь состоит в группе» — отношение, группировка по значению — классы эквивалентности. Чёткие определения помогают не путать «набор», «последовательность» и «отображение».

## Множества и операции

**Множество** — набор различных элементов; порядок и повторения не важны. Операции: объединение `A ∪ B`, пересечение `A ∩ B`, разность `A ∖ B`, симметрическая разность `A △ B`, включение `A ⊆ B`.

```python
A = {1, 2, 3, 4}
B = {3, 4, 5}
print(A | B, A & B, A - B, A ^ B, A <= B, {3, 4} <= A, A.isdisjoint({9}))
print(len(A | B) == len(A) + len(B) - len(A & B))
print({x * x for x in range(6) if x % 2 == 0})
```

```text
{1, 2, 3, 4, 5} {3, 4} {1, 2} {1, 2, 5} False True True
True
{0, 16, 4}
```

Правило включений-исключений для двух множеств: `|A ∪ B| = |A| + |B| − |A ∩ B|`. Запись `{x² | x чётно}` в Python — генератор множества.

Пустое множество в Python — `set()`: `{}` создаёт **словарь**. Пустое множество включено в любое (`set() <= A`), множество включено в себя (`A <= A`), но не строго (`A < A` ложно).

## Булеан и декартово произведение

**Булеан** `P(S)` — множество всех подмножеств. У множества из `n` элементов `2ⁿ` подмножеств: каждый элемент либо входит, либо нет.

```python
from itertools import chain, combinations, product

def powerset(s):
    s = list(s)
    return [set(c) for c in chain.from_iterable(combinations(s, r) for r in range(len(s) + 1))]

P = powerset({1, 2, 3})
print(len(P), sorted(map(sorted, P)))
print([len(powerset(range(n))) for n in range(0, 6)])
```

```text
8 [[], [1], [1, 2], [1, 2, 3], [1, 3], [2], [2, 3], [3]]
[1, 2, 4, 8, 16, 32]
```

**Декартово произведение** `A × B` — все пары `(a, b)`; в нём `|A|·|B|` элементов.

```python
print(sorted(product({1, 2}, {'a', 'b'})), len(list(product(range(3), range(4)))))
```

```text
[(1, 'a'), (1, 'b'), (2, 'a'), (2, 'b')] 12
```

Законы де Моргана для множеств, в универсуме `U`: `U ∖ (X ∪ Y) = (U ∖ X) ∩ (U ∖ Y)`.

```python
U = set(range(10)); X = {1, 2, 3}; Y = {3, 4, 5}
print(U - (X | Y) == (U - X) & (U - Y), U - (X & Y) == (U - X) | (U - Y))
```

```text
True True
```

## Отношения

**Отношение** `R` на множестве `S` — подмножество `S × S`, то есть набор пар. Основные свойства:

| Свойство | Определение |
|---|---|
| рефлексивность | `(a, a) ∈ R` для всех `a` |
| симметричность | из `(a, b) ∈ R` следует `(b, a) ∈ R` |
| антисимметричность | из `(a, b) ∈ R` и `(b, a) ∈ R` следует `a = b` |
| транзитивность | из `(a, b) ∈ R` и `(b, c) ∈ R` следует `(a, c) ∈ R` |

Пример: «числа одной чётности» на `{1, 2, 3, 4}`.

```python
S = range(1, 5)
R = {(a, b) for a in S for b in S if (a - b) % 2 == 0}
refl = all((a, a) in R for a in S)
sym = all((b, a) in R for a, b in R)
trans = all((a, d) in R for a, b in R for c, d in R if b == c)
print(refl, sym, trans)
```

```text
True True True
```

## Отношение эквивалентности

Отношение, которое одновременно рефлексивно, симметрично и транзитивно, — **эквивалентность**. Оно разбивает множество на непересекающиеся **классы эквивалентности**: каждый элемент попадает ровно в один класс.

```python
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
[[1, 3], [2, 4]]
```

Классы «чётные» и «нечётные» — это и есть разбиение. Группировка по значению (`group by`) — то же самое: строки равносильны, если значение совпало.

## Функции

**Функция** `f: X → Y` ставит каждому `x ∈ X` ровно один `y ∈ Y`. Виды:

- **инъекция** — разные `x` дают разные `y`;
- **сюръекция** — каждое `y ∈ Y` встречается как значение;
- **биекция** — и то, и другое; у биекции есть обратная функция.

```python
def props(f, X, Y):
    inj = len({f(x) for x in X}) == len(X)
    sur = {f(x) for x in X} == set(Y)
    return inj, sur

X = range(5)
print(props(lambda x: x % 3, X, range(3)))          # surjection, not injection
print(props(lambda x: x + 1, X, range(1, 6)))       # bijection
print(props(lambda x: x * x, X, range(0, 17)))      # injection, not surjection
```

```text
(False, True)
(True, True)
(True, False)
```

Композиция `g ∘ f` применяет сначала `f`, потом `g`; в общем случае `g ∘ f ≠ f ∘ g`: при `f(x) = x + 1`, `g(x) = 2x` получаем `[2, 4, 6, 8]` и `[1, 3, 5, 7]` для `x = 0…3`.

## Частые ошибки новичков

- ❌ `{}` вместо `set()` для пустого множества → ✅ `{}` — словарь.
- ❌ Считать порядок элементов множества значимым → ✅ порядок не определён.
- ❌ Путать отношение и функцию → ✅ у функции каждому `x` ровно один `y`.
- ❌ Забывать проверить все три свойства эквивалентности → ✅ рефлексивность, симметричность, транзитивность.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). Назад: [01 · Логика и доказательства](../01-logic-and-proofs/overview.ru.md).
- [Алгоритмы: хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md) — множества в программах.

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: set types](https://docs.python.org/3/library/stdtypes.html#set-types-set-frozenset), [`itertools`](https://docs.python.org/3/library/itertools.html)
