---
title: "Логика и доказательства: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 01-logic-and-proofs
part: 1
tags: [logic, tautology, satisfiability, inference, strong-induction, structural-induction, invariants, sat, dpll]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Логика и доказательства: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+). Функция `implies` и импорт `product` — из [базового уровня](basics.ru.md#высказывания-и-связки).

## Тавтологии и выполнимость

Формула — **тавтология**, если истинна при любых значениях переменных; **выполнима**, если истинна хотя бы при одном наборе; **противоречива**, если не выполнима никогда. Все три проверяются перебором `2ⁿ` строк таблицы:

```python
def table(f, n):
    return [(v, f(*v)) for v in product([False, True], repeat=n)]

taut = lambda f, n: all(r for _, r in table(f, n))
sat  = lambda f, n: any(r for _, r in table(f, n))

print(taut(lambda p: p or not p, 1))                              # excluded middle
print(sat(lambda p: p and not p, 1))                              # contradiction
print(taut(lambda p, q: implies(implies(implies(p, q), p), p), 2))  # Peirce's law
```

```text
True
False
True
```

Число строк растёт степенью двойки: `[2**n for n in (10, 20, 30, 40)]` — `[1024, 1048576, 1073741824, 1099511627776]`. Перебор годится для малых `n`; для больших нужны умные алгоритмы (см. DPLL ниже).

## Правила вывода

Рассуждение верно, если его формула — тавтология.

```python
f = lambda p, q, r: implies(implies(p, q) and implies(q, r), implies(p, r))   # hypothetical syllogism
g = lambda p, q: implies(implies(p, q) and q, p)                               # affirming the consequent
print(taut(f, 3))
print(taut(g, 2), [v for v, r in table(g, 2) if not r])
```

```text
True
False [(False, True)]
```

- **Цепочка импликаций** (`p → q`, `q → r` ⟹ `p → r`) верна.
- **Утверждение следствия** (`p → q`, `q` ⟹ `p`) — ошибка: контрпример `p = ложь`, `q = истина`.
- Верные правила: *modus ponens* (`p → q`, `p` ⟹ `q`), *modus tollens* (`p → q`, `¬q` ⟹ `¬p`).

## Порядок кванторов

Кванторы разных видов нельзя менять местами:

```python
D = range(3)
print(all(any(x == y for y in D) for x in D))       # for every x there is y equal to it
print(any(all(x == y for x in D) for y in D))       # there is y equal to every x
R = range(-2, 3)
print(all(any(x + y == 0 for y in R) for x in R))   # every x has an opposite
print(any(all(x + y == 0 for x in R) for y in R))   # one y opposite to all x
```

```text
True
False
True
False
```

`∀x ∃y P(x, y)` слабее `∃y ∀x P(x, y)`: во втором `y` один на всех. Такие ошибки встречаются в формулировках «у каждого пользователя есть роль» и «есть роль у каждого пользователя».

## Сильная и структурная индукция

**Сильная индукция:** в шаге разрешено использовать истинность `P(k)` для **всех** `k < n`. Так доказывают, что любое `n ≥ 2` — произведение простых: если `n` составное, оно равно `a·b`, где `a, b < n`, и к ним применимо предположение.

```python
import math

def factor(n):
    f, d = [], 2
    while n > 1:
        while n % d == 0:
            f.append(d); n //= d
        d += 1
    return f

print(all(math.prod(factor(n)) == n for n in range(2, 1000)), factor(360))
```

```text
True [2, 2, 2, 3, 3, 5]
```

**Структурная индукция** — по построению объекта (дерево, выражение, список): база — простейшие объекты, шаг — составные из уже доказанных. Утверждение: в полном бинарном дереве листьев на один больше, чем внутренних узлов.

```python
def trees(n):                      # all full binary trees with n internal nodes
    if n == 0:
        yield None; return
    for k in range(n):
        for l in trees(k):
            for r in trees(n - 1 - k):
                yield (l, r)

def internal(t): return 0 if t is None else 1 + internal(t[0]) + internal(t[1])
def leaves(t):   return 1 if t is None else leaves(t[0]) + leaves(t[1])

print(all(leaves(t) == internal(t) + 1 for n in range(0, 8) for t in trees(n)))
print(sum(1 for _ in trees(5)))
```

```text
True
42
```

Число деревьев с 5 внутренними узлами — 42 (число Каталана).

## Инварианты и корректность

Доказательство корректности цикла — три пункта: инвариант верен **перед** циклом, **сохраняется** итерацией, а вместе с условием выхода даёт **результат**. Для завершения нужна **убывающая величина** (вариант): целая неотрицательная, строго уменьшающаяся на каждой итерации.

Бинарный поиск первого элемента `≥ x`: инвариант — слева от `lo` все элементы меньше `x`, справа от `hi` — не меньше.

```python
def bsearch(a, x):
    lo, hi = 0, len(a)
    while lo < hi:
        assert all(a[i] < x for i in range(0, lo)) and all(a[i] >= x for i in range(hi, len(a)))
        mid = (lo + hi) // 2
        if a[mid] < x:
            lo = mid + 1
        else:
            hi = mid
    return lo

a = [1, 3, 3, 5, 8]
print([bsearch(a, x) for x in (0, 3, 4, 9)])
```

```text
[0, 1, 3, 5]
```

Вариант — `hi − lo`, он строго убывает. Алгоритм Евклида: инвариант `НОД(x, y) = НОД(a, b)`, вариант — `y`:

```python
def gcd(a, b):
    x, y = a, b
    while y:
        assert math.gcd(x, y) == math.gcd(a, b)
        x, y = y, x % y
    return x

print(gcd(48, 18), gcd(17, 5))
def gcd_trace(a, b):
    out = []
    while b:
        out.append(b); a, b = b, a % b
    return out
print(gcd_trace(1071, 462))
```

```text
6 1
[462, 147, 21]
```

Значения `y` строго убывают (462 → 147 → 21 → 0), поэтому цикл завершится.

## Выполнимость и решатель DPLL

Формулу в **конъюнктивной нормальной форме (КНФ)** записывают как список дизъюнкций (клауз) литералов: `[[1, 2], [-1, 3]]` — `(x₁ ∨ x₂) ∧ (¬x₁ ∨ x₃)`. Алгоритм **DPLL**: пока есть клауза из одного литерала (*единичная*), его значение однозначно, подставляем; иначе выбираем переменную и перебираем оба значения.

```python
def dpll(cnf, assign=None):
    assign = dict(assign or {})
    cnf = [list(c) for c in cnf]
    while True:
        unit = next((c[0] for c in cnf if len(c) == 1), None)
        if unit is None:
            break
        assign[abs(unit)] = unit > 0
        new = []
        for c in cnf:
            if unit in c:
                continue
            c2 = [l for l in c if l != -unit]
            if not c2:
                return None            # empty clause: conflict
            new.append(c2)
        cnf = new
    if not cnf:
        return assign
    v = abs(cnf[0][0])
    for val in (True, False):
        r = dpll(cnf + [[v if val else -v]], assign)
        if r is not None:
            return r
    return None

print(dpll([[1, 2], [-1, 3], [-2, -3], [2, 3]]))
print(dpll([[1], [-1, 2], [-2]]))
```

```text
{1: True, 3: True, 2: False}
None
```

Результат первой формулы — подстановка `x₁ = истина, x₂ = ложь, x₃ = истина`; вторая невыполнима. Проверка решателя против перебора на 300 случайных формул с 3 литералами в клаузе (псевдослучайный детерминированный генератор): ответы о выполнимости совпали во всех 300 случаях, а найденные подстановки проходили проверку. (Все 300 формул оказались выполнимыми, поэтому проверка невыполнимых случаев ограничена примером выше.)

## Лучшие практики

- ✅ Формулируйте инвариант до кода цикла.
- ✅ Проверяйте инвариант утверждениями `assert` при отладке (и убирайте их из горячих путей).
- ✅ Для порядка кванторов проверьте на маленьком примере, как в разделе выше.
- ✅ Обязательно разбирайте пустой случай и границы.

## Частые ошибки

- ❌ Индукция без базы или с неверной базой → ✅ проверьте самое малое `n`.
- ❌ Шаг, использующий то, что доказывается → ✅ шаг опирается только на `P(n)`.
- ❌ Инвариант слишком слабый и не даёт результата после цикла → ✅ усильте.
- ❌ Нет убывающей величины → ✅ докажите завершение отдельно.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [09 · Классы сложности](../09-complexity-classes/overview.ru.md) — SAT и NP-полнота; [Алгоритмы: бинарный поиск](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md).

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: DPLL algorithm](https://en.wikipedia.org/wiki/DPLL_algorithm), [Loop invariant](https://en.wikipedia.org/wiki/Loop_invariant)
