---
title: "Контекстно-свободные языки: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 07-context-free-languages
part: 2
tags: [ambiguity, chomsky-normal-form, cyk-algorithm, pumping-lemma, palindromes, dangling-else]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Контекстно-свободные языки: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Примеры запускались на Python 3.15. Функция `generate` — из [базового уровня](basics.ru.md).

## Палиндромы

Грамматика `S → aSa | bSb | a | b | ε` порождает палиндромы над `{a, b}`. Автомату здесь нужно «угадать середину», поэтому стековый автомат недетерминирован.

```python
import itertools
g3 = {"S": ["aSa", "bSb", "a", "b", ""]}
P = generate(g3, "S", 5)
truth = {w for n in range(6) for w in map("".join, itertools.product("ab", repeat=n)) if w == w[::-1]}
print(P == truth, len(P))
```

```text
True 21
```

## Неоднозначность

Грамматика **неоднозначна**, если у некоторой строки больше одного дерева разбора. Классический пример: `E → E + E | E * E | n`. Строка `n+n*n` читается и как `(n+n)*n`, и как `n+(n*n)`. Посчитаем деревья динамическим программированием по подотрезкам: корнем может быть любой оператор.

```python
from functools import lru_cache

def count_ambiguous(tokens):
    # E -> E+E | E*E | n
    @lru_cache(None)
    def c(i, j):
        if j - i == 1:
            return 1 if tokens[i] == "n" else 0
        total = 0
        for k in range(i + 1, j - 1):
            if tokens[k] in "+*":
                total += c(i, k) * c(k + 1, j)
        return total
    return c(0, len(tokens))

print(count_ambiguous("n+n*n"), count_ambiguous("n+n*n+n"), count_ambiguous("n+n*n+n*n"))
```

```text
2 5 14
```

Числа 2, 5, 14 — числа Каталана: деревьев столько, сколько способов расставить скобки. Для компилятора это катастрофа: `2+3*4` могло бы быть и 14, и 20. Неоднозначность устраняют, **кодируя приоритет в грамматике**: `E → E + T | T`, `T → T * F | F`, `F → n`. Умножение глубже в дереве, поэтому выполняется раньше; левая рекурсия задаёт левую ассоциативность.

```python
def count_unamb(tokens):
    @lru_cache(None)
    def E(i, j):
        r = T(i, j)
        for k in range(i + 1, j - 1):
            if tokens[k] == "+":
                r += E(i, k) * T(k + 1, j)
        return r

    @lru_cache(None)
    def T(i, j):
        r = F(i, j)
        for k in range(i + 1, j - 1):
            if tokens[k] == "*":
                r += T(i, k) * F(k + 1, j)
        return r

    @lru_cache(None)
    def F(i, j):
        return 1 if j - i == 1 and tokens[i] == "n" else 0

    return E(0, len(tokens))

print(count_unamb("n+n*n"), count_unamb("n+n*n+n"), count_unamb("n+n*n+n*n"))
```

```text
1 1 1
```

**Висячий else.** Грамматика `S → if b then S | if b then S else S | s` неоднозначна: в `if b then if b then s else s` `else` может относиться к внутреннему или внешнему `if`.

```python
def count_dangling(tokens):
    @lru_cache(None)
    def S(i, j):
        if j - i == 1 and tokens[i] == "s":
            return 1
        r = 0
        if j - i >= 4 and tokens[i] == "if" and tokens[i + 1] == "b" and tokens[i + 2] == "then":
            r += S(i + 3, j)
            for k in range(i + 4, j - 1):
                if tokens[k] == "else":
                    r += S(i + 3, k) * S(k + 1, j)
        return r
    return S(0, len(tokens))

print(count_dangling(("if", "b", "then", "if", "b", "then", "s", "else", "s")))
```

```text
2
```

Языки программирования решают это правилом: `else` относится к ближайшему `if`. Бывают **существенно неоднозначные** языки: у них неоднозначны все грамматики (пример — `{aⁱbʲcᵏ : i = j или j = k}`); таких в практике почти нет.

## Нормальная форма Хомского

Любую КС-грамматику (без `ε` в языке) можно привести к **нормальной форме Хомского**: все правила имеют вид `A → BC` (два нетерминала) или `A → a` (один терминал). Для `aⁿbⁿ`, `n ≥ 1`: `S → AB | AC`, `C → SB`, `A → a`, `B → b`. Вывод любой строки длины `n` в такой форме ровно `2n − 1` шагов, а дерево разбора — бинарное.

## Алгоритм CYK

Алгоритм Кока — Янгера — Касами проверяет принадлежность строки языку грамматики в нормальной форме Хомского динамическим программированием. `T[i][j]` — множество нетерминалов, выводящих подстроку `w[i..j]`. Для длины 1 это правила `A → a`; для длиннее перебираем точку разреза `k` и правила `A → BC`.

```python
def cyk(w, rules, term, start="S"):
    n = len(w)
    if n == 0:
        return False
    T = [[set() for _ in range(n)] for _ in range(n)]
    for i, ch in enumerate(w):
        for A, ts in term.items():
            if ch in ts:
                T[i][i].add(A)
    for span in range(2, n + 1):
        for i in range(n - span + 1):
            j = i + span - 1
            for k in range(i, j):
                for A, prods in rules.items():
                    for B, C in prods:
                        if B in T[i][k] and C in T[k + 1][j]:
                            T[i][j].add(A)
    return start in T[0][n - 1]

rules = {"S": [("A", "B"), ("A", "C")], "C": [("S", "B")]}
term = {"A": "a", "B": "b"}
print(all(cyk(w, rules, term) == (len(w) % 2 == 0 and len(w) > 0 and w == "a" * (len(w) // 2) + "b" * (len(w) // 2))
          for n in range(0, 11) for w in map("".join, itertools.product("ab", repeat=n))))
print([w for w in ("ab", "aabb", "aab", "ba", "abab") if cyk(w, rules, term)])
```

```text
True
['ab', 'aabb']
```

Время — `O(n³·|G|)`, память `O(n²)`. На практике для программных языков используют линейные LL- и LR-парсеры на ограниченных классах грамматик, а CYK и его потомки (Эрли) нужны там, где грамматика произвольна: например, в разборе естественных языков.

## Лемма о накачке для КС-языков

Если `L` контекстно-свободен, существует `p`, такое что любую строку `w ∈ L`, `|w| ≥ p`, можно разбить на `w = uvxyz`, где `|vxy| ≤ p`, `|vy| ≥ 1` и **для всех** `k ≥ 0` строка `uvᵏxyᵏz ∈ L`. Идея: в глубоком дереве разбора нетерминал повторяется на одном пути, а участок между повторами можно «накачивать» одновременно с двух сторон.

Применим к `L = {aⁿbⁿcⁿ}`. Часть `vxy` короче `p`, поэтому не может содержать сразу `a` и `c`; значит, накачка меняет количество не более чем двух из трёх букв. Проверим перебором всех разбиений для `p = 3` и `p = 4`:

```python
import re

def cfl_pump_fails(p):
    w = "a" * p + "b" * p + "c" * p
    in_L = lambda s: re.fullmatch(r"a*b*c*", s) and s.count("a") == s.count("b") == s.count("c")
    n = len(w)
    for i in range(n + 1):
        for j in range(i, n + 1):
            for k in range(j, n + 1):
                for l in range(k, n + 1):
                    if l - i > p:
                        continue
                    v, x, y = w[i:j], w[j:k], w[k:l]
                    if len(v) + len(y) == 0:
                        continue
                    u, z = w[:i], w[l:]
                    if all(in_L(u + v * t + x + y * t + z) for t in (0, 1, 2, 3)):
                        return False
    return True

print(cfl_pump_fails(3), cfl_pump_fails(4))
```

```text
True True
```

Ни одно допустимое разбиение не накачивается, значит, `{aⁿbⁿcⁿ}` не контекстно-свободен: стек умеет сопоставлять две группы, но не три.

## Частые ошибки

- ❌ Считать неоднозначность безобидной → ✅ для компилятора это разные программы; приоритет и ассоциативность нужно закладывать в грамматику.
- ❌ Применять CYK к грамматике не в нормальной форме Хомского → ✅ сначала приведите её (уберите `ε`-правила, одиночные правила, длинные правые части).
- ❌ Выбирать удобное разбиение в лемме о накачке → ✅ разбиение выбирает «противник», доказывать нужно для любого.
- ❌ Думать, что один стек сопоставит три группы → ✅ `aⁿbⁿcⁿ` не КС-язык.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Компиляторы](../../../compilers/overview.ru.md); [алгоритмы: динамическое программирование](../../../algorithms/modules/11-dynamic-programming/overview.ru.md) (CYK — ДП по подотрезкам).

## Источники

- [Sipser, Introduction to the Theory of Computation, главы 2.1–2.3](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: CYK algorithm](https://en.wikipedia.org/wiki/CYK_algorithm), [Chomsky normal form](https://en.wikipedia.org/wiki/Chomsky_normal_form), [Ambiguous grammar](https://en.wikipedia.org/wiki/Ambiguous_grammar), [Pumping lemma for context-free languages](https://en.wikipedia.org/wiki/Pumping_lemma_for_context-free_languages)
