---
title: "Конечные автоматы и регулярные языки: основы"
lang: ru
track: theory-of-computation
kind: module
doc: basics
slug: 06-finite-automata
part: 2
tags: [alphabet, formal-language, dfa, nfa, regular-expressions, finite-automata]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Конечные автоматы и регулярные языки: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Множества, отношения, функции](../02-sets-relations-functions/overview.ru.md) · **Время:** ~3 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+).

## Зачем это нужно

Любая программа, которая «читает ввод и помнит немного о нём», — автомат: разбор числа, протокол «рукопожатия», ввод пароля с проверкой формата, турникет. Теория говорит, что такая «память из конечного числа состояний» может, а чего не может.

## Алфавиты, строки, языки

**Алфавит** `Σ` — конечное множество символов, например `{0, 1}`. **Строка** — конечная последовательность символов; пустая строка обозначается `ε`. **Язык** — любое множество строк над алфавитом, например «строки, оканчивающиеся на `01`». Задача распознавания: по строке сказать, принадлежит ли она языку.

## Детерминированный конечный автомат (DFA)

DFA — это пятёрка `(Q, Σ, δ, q₀, F)`: конечное множество состояний `Q`, алфавит `Σ`, функция переходов `δ: Q × Σ → Q`, начальное состояние `q₀` и множество принимающих состояний `F`. Автомат начинает в `q₀`, по каждому символу переходит в новое состояние, а строка принимается, если закончилась в состоянии из `F`.

```python
class DFA:
    def __init__(self, delta, start, accepting):
        self.delta, self.start, self.accepting = delta, start, set(accepting)

    def accepts(self, w):
        q = self.start
        for ch in w:
            q = self.delta[(q, ch)]
        return q in self.accepting

# binary numbers divisible by 3: the state is the remainder
d3 = DFA({(r, c): (2 * r + int(c)) % 3 for r in range(3) for c in "01"}, 0, {0})
print([w for w in ("", "0", "11", "110", "111", "1001") if d3.accepts(w)])
```

```text
['', '0', '11', '110', '1001']
```

Состояние — это остаток числа, прочитанного к этому моменту. Прибавление бита `c` превращает число `v` в `2v + c`, поэтому новый остаток `(2r + c) mod 3`. Проверка по всем строкам длиной до 10:

```python
import itertools
ok = all(d3.accepts(w) == (int(w or "0", 2) % 3 == 0)
         for n in range(0, 11) for w in map("".join, itertools.product("01", repeat=n)))
print(ok)
```

```text
True
```

Обратите внимание: пустая строка здесь принимается (число 0 делится на 3). Такие мелочи нужно обсуждать при построении автомата.

## Недетерминированный автомат (NFA)

В NFA на один символ из состояния может быть несколько переходов или ни одного. Строка принимается, если **существует** путь, заканчивающийся в принимающем состоянии. Моделировать NFA можно, храня **множество** состояний, в которых автомат мог оказаться:

```python
class NFA:
    def __init__(self, delta, start, accepting):
        self.delta, self.start, self.accepting = delta, start, set(accepting)

    def step(self, S, ch):
        return frozenset(t for q in S for t in self.delta.get((q, ch), ()))

    def accepts(self, w):
        S = frozenset({self.start})
        for ch in w:
            S = self.step(S, ch)
        return bool(S & self.accepting)

def kth_from_end(k):
    # accepts binary strings whose k-th symbol from the end is 1
    delta = {(0, "0"): {0}, (0, "1"): {0, 1}}
    for i in range(1, k):
        delta[(i, "0")] = {i + 1}
        delta[(i, "1")] = {i + 1}
    return NFA(delta, 0, {k})

n3 = kth_from_end(3)
print(n3.accepts("0100"), n3.accepts("0010"), n3.accepts("1000"))
```

```text
True False False
```

Автомат «угадывает», что текущая единица — третья с конца, и проверяет догадку: в состоянии 0 при чтении `1` он идёт сразу в два состояния. Для `0100` последние три символа — `100`, и первый из них `1`, поэтому принимающий путь существует.

NFA компактнее: для «`k`-й символ с конца — 1» нужно `k + 1` состояний, а DFA — `2ᵏ` (см. [продвинутый уровень](advanced.ru.md#построение-подмножеств)).

## Регулярные выражения

Регулярное выражение описывает язык с помощью трёх операций: **объединение** `a|b`, **конкатенация** `ab` и **звезда Клини** `a*` (ноль или более повторов). Всё остальное в практических библиотеках (`+`, `?`, `[a-z]`, `\d`) — сокращения. Класс языков, описываемых такими выражениями, совпадает с классами DFA и NFA: это **регулярные языки**.

```python
import re

# even number of 'a' over {a, b}
pat = re.compile(r"(?:b*ab*a)*b*")
print([w for w in ("", "b", "aa", "aba", "abab", "bab") if pat.fullmatch(w)])
```

```text
['', 'b', 'aa', 'aba', 'abab']
```

Для проверки целой строки используйте `re.fullmatch`: `re.match` проверяет только начало (см. [подвохи](expert.ru.md#подвохи)).

## Частые ошибки новичков

- ❌ Забывать, что DFA определён на каждый символ в каждом состоянии → ✅ добавьте «ловушку» (trap state) для невозможных продолжений.
- ❌ Считать, что у автомата есть счётчик → ✅ у него только состояния; считать до произвольного `n` он не умеет.
- ❌ Путать «подстрока» и «вся строка» в регулярном выражении → ✅ `fullmatch` или `^…$`.
- ❌ Не продумать пустую строку → ✅ решите, принимается ли `ε`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). Назад: [05 · Теория чисел](../05-number-theory/overview.ru.md).
- [Алгоритмы: строки](../../../algorithms/modules/13-string-algorithms/overview.ru.md); [JavaScript: регулярные выражения](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md).

## Источники

- [Sipser, Introduction to the Theory of Computation, глава 1](https://math.mit.edu/~sipser/book.html)
- [Python: модуль `re`](https://docs.python.org/3/library/re.html)
- [Wikipedia: Deterministic finite automaton](https://en.wikipedia.org/wiki/Deterministic_finite_automaton), [Nondeterministic finite automaton](https://en.wikipedia.org/wiki/Nondeterministic_finite_automaton)
