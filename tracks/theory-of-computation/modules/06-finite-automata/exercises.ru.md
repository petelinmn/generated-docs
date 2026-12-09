---
title: "Упражнения: конечные автоматы и регулярные языки"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 06-finite-automata
part: 2
tags: [dfa, nfa, subset-construction, regular-expressions, pumping-lemma]
status: draft
updated: 2026-12-09
---

# Упражнения: конечные автоматы и регулярные языки

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка (классы из [базового](basics.ru.md) и [продвинутого](advanced.ru.md) уровней):

```python
import itertools
import re

class DFA:
    def __init__(self, delta, start, accepting):
        self.delta, self.start, self.accepting = delta, start, set(accepting)

    def accepts(self, w):
        q = self.start
        for ch in w:
            q = self.delta[(q, ch)]
        return q in self.accepting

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

words = lambda alphabet, n: ("".join(t) for k in range(n + 1) for t in itertools.product(alphabet, repeat=k))
```

## 1. Содержит подстроку `ab`

Постройте DFA над `{a, b}`, принимающий строки, содержащие `ab`. Проверьте его на всех строках длиной до 8.

<details><summary>Подсказка</summary>

Три состояния: ещё не видели `a`; только что видели `a`; уже видели `ab` (поглощающее). См. [DFA](basics.ru.md#детерминированный-конечный-автомат-dfa).
</details>

<details><summary>Решение</summary>

```python
d = {(0, "a"): 1, (0, "b"): 0, (1, "a"): 1, (1, "b"): 2, (2, "a"): 2, (2, "b"): 2}
dfa = DFA(d, 0, {2})
print(all(dfa.accepts(w) == ("ab" in w) for w in words("ab", 8)))
```

```text
True
```
</details>

## 2. Оканчивается на `01`: NFA и подмножества

Постройте NFA над `{0, 1}` для строк, оканчивающихся на `01`, проверьте его и посчитайте, сколько состояний получится после построения подмножеств.

<details><summary>Подсказка</summary>

В состоянии 0 при чтении `0` автомат идёт в 0 и в 1 (угадывает начало суффикса). См. [построение подмножеств](advanced.ru.md#построение-подмножеств).
</details>

<details><summary>Решение</summary>

```python
nfa = NFA({(0, "0"): {0, 1}, (0, "1"): {0}, (1, "1"): {2}}, 0, {2})
print(all(nfa.accepts(w) == w.endswith("01") for w in words("01", 8)))

start = frozenset({0})
seen, todo = {start}, [start]
while todo:
    S = todo.pop()
    for c in "01":
        T = nfa.step(S, c)
        if T not in seen:
            seen.add(T)
            todo.append(T)
print(len(seen), sorted(map(sorted, seen)))
```

```text
True
3 [[0], [0, 1], [0, 2]]
```

Состояний DFA столько же, сколько у NFA: недетерминизм здесь не экономит.
</details>

## 3. Регулярное выражение

Напишите регулярное выражение для строк над `{a, b}` с чётным числом `a`, оканчивающихся на `b`, и сверьте его с автоматом.

<details><summary>Подсказка</summary>

Пары `a` с любыми `b` между ними повторяются: `(b*ab*a)*`; после них — `b*` и обязательная последняя `b`. См. [регулярные выражения](basics.ru.md#регулярные-выражения).
</details>

<details><summary>Решение</summary>

```python
pat = re.compile(r"(?:b*ab*a)*b*b")
ev = DFA({(0, "a"): 1, (1, "a"): 0, (0, "b"): 0, (1, "b"): 1}, 0, {0})
print(all(bool(pat.fullmatch(w)) == (ev.accepts(w) and w.endswith("b")) for w in words("ab", 9)))
```

```text
True
```
</details>

## 4. Накачка для `aⁿbⁿ`

Для `p = 4` проверьте перебором, что ни одно разбиение `a⁴b⁴ = xyz` с `|xy| ≤ 4`, `|y| ≥ 1` не накачивается при `k = 0…3`.

<details><summary>Подсказка</summary>

Переберите границы `i < j ≤ p` и проверьте, что хотя бы одно `xyᵏz` выходит из языка. См. [лемма о накачке](advanced.ru.md#лемма-о-накачке).
</details>

<details><summary>Решение</summary>

```python
def in_L(s):
    return re.fullmatch(r"(a*)(b*)", s) and s.count("a") == s.count("b")

def pump_fails(p):
    w = "a" * p + "b" * p
    for i in range(0, p + 1):
        for j in range(i + 1, p + 1):
            x, y, z = w[:i], w[i:j], w[j:]
            if all(in_L(x + y * k + z) for k in range(0, 4)):
                return False
    return True

print(pump_fails(4))
```

```text
True
```
</details>

## 5. Минимизация

Для DFA «чётное число `a`» на четырёх состояниях (`δ(q, a) = (q+1) mod 4`, `δ(q, b) = q`, принимающие — 0 и 2) найдите число состояний после минимизации.

<details><summary>Подсказка</summary>

Состояния `q` и `q + 2` ведут себя одинаково. См. [минимизация](advanced.ru.md#минимизация).
</details>

<details><summary>Решение</summary>

```python
delta = {(q, c): (q + 1) % 4 if c == "a" else q for q in range(4) for c in "ab"}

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

print(minimize("ab", delta, 0, {0, 2}))
```

```text
(4, 2)
```
</details>
