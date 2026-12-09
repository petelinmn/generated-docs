---
title: "Логика и доказательства: основы"
lang: ru
track: theory-of-computation
kind: module
doc: basics
slug: 01-logic-and-proofs
part: 1
tags: [logic, implication, quantifiers, induction, loop-invariant]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Логика и доказательства: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** школьная математика, основы Python · **Время:** ~2 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+).

## Зачем это нужно

Каждое условие в коде — логическое высказывание. Ошибки вида «`if not (a and b)` — это не то же, что `if not a and not b`» или «цикл работает на моих тестах» — логические. Доказательство отвечает на вопрос «верно ли для всех входов?», а не «верно ли для тех, что я попробовал?».

## Высказывания и связки

**Высказывание** — утверждение, которое истинно или ложно. Связки: `¬p` (не), `p ∧ q` (и), `p ∨ q` (или), `p → q` (если `p`, то `q`). В Python: `not`, `and`, `or` и функция для импликации.

```python
from itertools import product

def implies(p, q):
    return (not p) or q

print("p q | p->q  q->p  not q->not p")
for p, q in product([True, False], repeat=2):
    print(int(p), int(q), "|", int(implies(p, q)), int(implies(q, p)), int(implies(not q, not p)))
```

```text
p q | p->q  q->p  not q->not p
1 1 | 1 1 1
1 0 | 0 1 0
0 1 | 1 0 1
0 0 | 1 1 1
```

## Импликация

`p → q` ложна **только** когда `p` истинно, а `q` ложно. Если посылка `p` ложна, импликация истинна независимо от `q` («из лжи следует что угодно»). В таблице видно:

- столбцы `p → q` и `¬q → ¬p` (контрапозиция) совпадают;
- столбец `q → p` (обратная) другой: из «если идёт дождь, то мокро» не следует «если мокро, то идёт дождь».

## Равносильности

Две формулы равносильны, если принимают одинаковые значения при любых значениях переменных. Это проверяется перебором таблицы:

```python
vals = list(product([False, True], repeat=2))
print(all((not (p and q)) == ((not p) or (not q)) for p, q in vals))   # De Morgan 1
print(all((not (p or q)) == ((not p) and (not q)) for p, q in vals))   # De Morgan 2
print(all(implies(p, q) == implies(not q, not p) for p, q in vals))    # contrapositive
```

```text
True
True
True
```

Законы де Моргана: `¬(p ∧ q) ≡ ¬p ∨ ¬q` и `¬(p ∨ q) ≡ ¬p ∧ ¬q`.

## Кванторы

**Предикат** — высказывание с переменной: `P(x) = «x > 0»`. Квантор «для всех» (`∀`) в Python — `all`, «существует» (`∃`) — `any`.

```python
xs = range(1, 6)
print(all(x > 0 for x in xs), any(x > 4 for x in xs))
print(all(x > 0 for x in []), any(x > 0 for x in []))
```

```text
True True
True False
```

Для **пустого** набора `∀` истинно (противоречащего элемента нет), а `∃` ложно. Это называют *истинностью по пустоте*.

Отрицание меняет квантор: `¬∀x P(x) ≡ ∃x ¬P(x)`. Проверка на `x ∈ 0..4`, `P(x) = «x чётно»`: `(not all(P(x)...)) == any(not P(x)...)` даёт `True`.

## Индукция

Проверка на примерах не доказывает общего утверждения. Классический пример: `n² + n + 41` — простое при `n = 0…39`, но не при `n = 40`.

```python
def isprime(m):
    return m > 1 and all(m % d for d in range(2, int(m ** .5) + 1))

print([n for n in range(0, 100) if not isprime(n * n + n + 41)][:3])
```

```text
[40, 41, 44]
```

**Математическая индукция** доказывает утверждение `P(n)` для всех `n ≥ 0` в два шага:

1. **База:** `P(0)` верно.
2. **Шаг:** из `P(n)` следует `P(n + 1)`.

Пример: `1 + 2 + … + n = n(n+1)/2`. База: при `n = 0` обе части равны 0. Шаг: `1 + … + n + (n+1) = n(n+1)/2 + (n+1) = (n+1)(n+2)/2`. Проверка на первых 200 значениях (это не доказательство, а контроль):

```python
print(all(sum(range(1, n + 1)) == n * (n + 1) // 2 for n in range(0, 200)))
print(all(sum(2 * k - 1 for k in range(1, n + 1)) == n * n for n in range(0, 200)))
```

```text
True
True
```

## Инвариант цикла

**Инвариант** — условие, истинное перед циклом и после каждой его итерации. После выхода из цикла инвариант и условие остановки вместе дают нужный результат. Это индукция по числу итераций.

```python
def sum_to(n):
    s = 0
    i = 0
    assert s == i * (i + 1) // 2          # holds before the loop
    while i < n:
        i += 1
        s += i
        assert s == i * (i + 1) // 2      # invariant after each iteration
    return s

print(sum_to(10))
```

```text
55
```

Выход из цикла: `i = n`, инвариант даёт `s = n(n+1)/2`.

## Частые ошибки новичков

- ❌ Считать, что из `p → q` следует `q → p` → ✅ равносильна только контрапозиция `¬q → ¬p`.
- ❌ Доказывать общее утверждение примерами → ✅ индукция или другое доказательство.
- ❌ Забывать базу индукции → ✅ шаг без базы ничего не доказывает.
- ❌ Путать `¬(p ∧ q)` с `¬p ∧ ¬q` → ✅ законы де Моргана меняют и связку.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md); следующий модуль — [02 · Множества, отношения, функции](../02-sets-relations-functions/overview.ru.md).
- [Алгоритмы: рекурсия и бинарный поиск](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md) — индукция и рекурсия.

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: Boolean operations](https://docs.python.org/3/reference/expressions.html#boolean-operations), [`all`](https://docs.python.org/3/library/functions.html#all), [`any`](https://docs.python.org/3/library/functions.html#any)
