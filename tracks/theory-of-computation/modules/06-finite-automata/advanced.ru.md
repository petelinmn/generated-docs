---
title: "Конечные автоматы и регулярные языки: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 06-finite-automata
part: 2
tags: [subset-construction, closure-properties, product-construction, dfa-minimization, pumping-lemma, regular-languages]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Конечные автоматы и регулярные языки: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Примеры запускались на Python 3.15. Классы `DFA` и `NFA` — из [базового уровня](basics.ru.md).

## Построение подмножеств

Любой NFA превращается в эквивалентный DFA: состояние DFA — это **множество** состояний NFA, в которых автомат может находиться. Начальное — `{q₀}`, принимающие — множества, содержащие принимающее состояние NFA. Строим только достижимые множества:

```python
def subset_construction(nfa, alphabet):
    start = frozenset({nfa.start})
    seen, todo, trans = {start}, [start], {}
    while todo:
        S = todo.pop()
        for c in alphabet:
            T = nfa.step(S, c)
            trans[(S, c)] = T
            if T not in seen:
                seen.add(T)
                todo.append(T)
    return seen, trans

for k in range(1, 6):
    seen, _ = subset_construction(kth_from_end(k), "01")
    print(k, k + 1, len(seen))
```

```text
1 2 2
2 3 4
3 4 8
4 5 16
5 6 32
```

В колонках: `k`, число состояний NFA (`k + 1`), число достижимых состояний DFA (`2ᵏ`). Язык «`k`-й символ с конца — единица» требует именно `2ᵏ` состояний DFA: автомату нужно помнить последние `k` символов. Значит, оценка `2ⁿ` в теореме о подмножествах достижима.

## Замкнутость регулярных языков

Если `L₁` и `L₂` регулярны, то регулярны и:

| Операция | Как строится |
|---|---|
| дополнение `Σ* \ L` | поменять местами принимающие и непринимающие состояния DFA (DFA должен быть полным) |
| пересечение `L₁ ∩ L₂` | произведение автоматов, принимающие пары — оба принимают |
| объединение `L₁ ∪ L₂` | произведение, принимающие пары — хотя бы один принимает |
| конкатенация, звезда Клини | через NFA с ε-переходами |
| обращение, разность | через те же приёмы |

Произведение запускает два автомата параллельно:

```python
def product(d1, d2, alphabet, mode):
    delta = {}
    states = [(p, q) for p in {s for s, _ in d1.delta} for q in {s for s, _ in d2.delta}]
    for (p, q) in states:
        for c in alphabet:
            delta[((p, q), c)] = (d1.delta[(p, c)], d2.delta[(q, c)])
    acc = {(p, q) for (p, q) in states
           if (p in d1.accepting and q in d2.accepting if mode == "and"
               else p in d1.accepting or q in d2.accepting)}
    return DFA(delta, (d1.start, d2.start), acc)

even_a = DFA({(0, "a"): 1, (1, "a"): 0, (0, "b"): 0, (1, "b"): 1}, 0, {0})
ends_b = DFA({(0, "a"): 0, (0, "b"): 1, (1, "a"): 0, (1, "b"): 1}, 0, {1})
both = product(even_a, ends_b, "ab", "and")
print([w for w in ("b", "aab", "ab", "aabb", "") if both.accepts(w)])
comp = DFA(even_a.delta, 0, {1})
print(comp.accepts("a"), even_a.accepts("a"))
```

```text
['b', 'aab', 'aabb']
True False
```

`both` принимает строки с чётным числом `a`, оканчивающиеся на `b`; `comp` — дополнение к «чётное число `a`» (нечётное). Зная замкнутость, можно доказывать нерегулярность косвенно, а проверять эквивалентность языков: `L₁ = L₂` ⇔ симметрическая разность пуста, а пустоту проверяет поиск достижимого принимающего состояния.

## Минимизация

У каждого регулярного языка есть единственный (с точностью до переименования состояний) **минимальный DFA**. Алгоритм разбиения (Мура): сначала делим состояния на принимающие и нет, затем повторно разделяем те, у которых переходы ведут в разные блоки, пока блоки не перестанут меняться. Состояния одного блока неотличимы.

```python
def minimize(alphabet, delta, start, accepting):
    reach, todo = {start}, [start]
    while todo:
        q = todo.pop()
        for c in alphabet:
            t = delta[(q, c)]
            if t not in reach:
                reach.add(t)
                todo.append(t)
    part = {q: (q in accepting) for q in reach}
    while True:
        sig = {q: (part[q], tuple(part[delta[(q, c)]] for c in alphabet)) for q in reach}
        ids = {s: i for i, s in enumerate(sorted(set(sig.values()), key=repr))}
        new = {q: ids[sig[q]] for q in reach}
        if len(set(new.values())) == len(set(part.values())):
            return len(reach), len(set(new.values()))
        part = new

# "even number of a" built on four states: 0 and 2 are even, 1 and 3 are odd
delta = {(q, c): (q + 1) % 4 if c == "a" else q for q in range(4) for c in "ab"}
print(minimize("ab", delta, 0, {0, 2}))
```

```text
(4, 2)
```

Из четырёх достижимых состояний различимых классов два: чётное и нечётное число `a`. Минимальный DFA нужен, чтобы сравнивать автоматы (минимальные изоморфны) и экономить память.

## Лемма о накачке

Как доказать, что язык **не** регулярен? Лемма о накачке: если `L` регулярен, существует длина `p`, такая что любую строку `w ∈ L` с `|w| ≥ p` можно разбить `w = xyz`, где `|xy| ≤ p`, `|y| ≥ 1` и **для всех** `k ≥ 0` строка `xyᵏz ∈ L`. Идея: при длине `≥ p` автомат повторяет состояние, а цикл между повторами можно проходить сколько угодно раз.

Применение к `L = {aⁿbⁿ}`: берём `w = aᵖbᵖ`; часть `y` лежит целиком в блоке `a`, и накачка ломает равенство. Проверим перебором всех разбиений для `p = 4` и `p = 7`:

```python
import re

def pump_fails(p):
    w = "a" * p + "b" * p
    in_L = lambda s: re.fullmatch(r"(a*)(b*)", s) and s.count("a") == s.count("b")
    for i in range(0, p + 1):
        for j in range(i + 1, p + 1):  # y = w[i:j], |xy| <= p
            x, y, z = w[:i], w[i:j], w[j:]
            if all(in_L(x + y * k + z) for k in range(0, 4)):
                return False
    return True

print(pump_fails(4), pump_fails(7))
```

```text
True True
```

Для обоих `p` ни одно допустимое разбиение не накачивается: строка `xyᵏz` выходит из языка хотя бы при одном `k` из 0…3. Значит, ни одно `p` не подходит под лемму, и `{aⁿbⁿ}` не регулярен. Перебор для двух значений — иллюстрация; доказательство работает для любого `p` сразу: `y` состоит только из `a`, и `xy²z` содержит больше `a`, чем `b`.

Лемма — **необходимое** условие регулярности: она позволяет только доказывать нерегулярность. Из того, что язык «накачивается», регулярность не следует.

## Частые ошибки

- ❌ Строить дополнение к неполному DFA, просто меняя принимающие состояния → ✅ сначала добавьте ловушку, чтобы автомат был полным.
- ❌ Выбирать в лемме о накачке удобное разбиение → ✅ разбиение выбирает «противник»: нужно показать, что **любое** разбиение с `|xy| ≤ p`, `|y| ≥ 1` ломается.
- ❌ Считать, что лемма доказывает регулярность → ✅ она работает в одну сторону.
- ❌ Ожидать, что DFA после подмножеств всегда мал → ✅ он может вырасти до `2ⁿ`.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Алгоритмы: строки](../../../algorithms/modules/13-string-algorithms/overview.ru.md), [компиляторы](../../../compilers/overview.ru.md); следующий модуль — [07 · Контекстно-свободные языки](../07-context-free-languages/overview.ru.md).

## Источники

- [Sipser, Introduction to the Theory of Computation, главы 1.2–1.4](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Powerset construction](https://en.wikipedia.org/wiki/Powerset_construction), [DFA minimization](https://en.wikipedia.org/wiki/DFA_minimization), [Pumping lemma for regular languages](https://en.wikipedia.org/wiki/Pumping_lemma_for_regular_languages)
