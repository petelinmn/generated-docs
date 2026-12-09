---
title: "Упражнения: контекстно-свободные языки"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 07-context-free-languages
part: 2
tags: [context-free-grammar, cyk-algorithm, recursive-descent, ambiguity, pumping-lemma]
status: draft
updated: 2026-12-09
---

# Упражнения: контекстно-свободные языки

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
import itertools
import re

def generate(grammar, start, max_len):
    out, seen, todo = set(), {start}, [start]
    while todo:
        form = todo.pop()
        nts = [i for i, ch in enumerate(form) if ch in grammar]
        if not nts:
            out.add(form)
            continue
        i = nts[0]
        for rhs in grammar[form[i]]:
            new = form[:i] + rhs + form[i + 1:]
            terminals = sum(1 for ch in new if ch not in grammar)
            if terminals <= max_len and new not in seen and len(new) <= max_len + 4:
                seen.add(new)
                todo.append(new)
    return out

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
```

## 1. Грамматика для `aⁿb²ⁿ`

Напишите грамматику для `{aⁿb²ⁿ : n ≥ 0}` и проверьте её перебором.

<details><summary>Подсказка</summary>

Каждая `a` порождает две `b`: `S → aSbb | ε`. См. [грамматики](basics.ru.md#грамматики).
</details>

<details><summary>Решение</summary>

```python
G = {"S": ["aSbb", ""]}
L = generate(G, "S", 9)
print(sorted(L, key=lambda s: (len(s), s)), L == {"a" * n + "b" * (2 * n) for n in range(4)})
```

```text
['', 'abb', 'aabbbb', 'aaabbbbbb'] True
```
</details>

## 2. Правильные скобки в нормальной форме Хомского

Задана грамматика `S → SS | LR | LT`, `T → SR`, `L → (`, `R → )`. Проверьте алгоритмом CYK, что она распознаёт ровно непустые правильные скобочные строки длиной до 10.

<details><summary>Подсказка</summary>

Сравните `cyk` со стековой проверкой. См. [алгоритм CYK](advanced.ru.md#алгоритм-cyk).
</details>

<details><summary>Решение</summary>

```python
rules = {"S": [("S", "S"), ("L", "R"), ("L", "T")], "T": [("S", "R")]}
term = {"L": "(", "R": ")"}

def balanced(w):
    d = 0
    for ch in w:
        d += 1 if ch == "(" else -1
        if d < 0:
            return False
    return d == 0

print(all(cyk(w, rules, term) == (len(w) > 0 and balanced(w))
          for n in range(0, 11) for w in map("".join, itertools.product("()", repeat=n))))
```

```text
True
```
</details>

## 3. Парсер арифметики

Напишите вычислитель выражений с `+ - * /` (целочисленное деление) и скобками методом рекурсивного спуска. Приоритет и левая ассоциативность — как в Python; ошибка во входе должна давать `SyntaxError`.

<details><summary>Подсказка</summary>

Три функции по уровням грамматики: `expr` (`+`, `-`), `term` (`*`, `/`), `factor` (число или скобки). Вместо левой рекурсии — цикл. См. [левая рекурсия](expert.ru.md#1-левая-рекурсия-вешает-рекурсивный-спуск).
</details>

<details><summary>Решение</summary>

```python
def evaluate(src):
    toks = re.findall(r"\d+|[-+*/()]", src)
    pos = 0

    def peek():
        return toks[pos] if pos < len(toks) else None

    def eat():
        nonlocal pos
        if pos >= len(toks):
            raise SyntaxError("unexpected end of input")
        pos += 1
        return toks[pos - 1]

    def expr():
        v = term()
        while peek() in ("+", "-"):
            op = eat()
            r = term()
            v = v + r if op == "+" else v - r
        return v

    def term():
        v = factor()
        while peek() in ("*", "/"):
            op = eat()
            r = factor()
            v = v * r if op == "*" else v // r
        return v

    def factor():
        t = eat()
        if t == "(":
            v = expr()
            if eat() != ")":
                raise SyntaxError("expected )")
            return v
        return int(t)

    v = expr()
    if pos != len(toks):
        raise SyntaxError("trailing input")
    return v

tests = ("2+3*4", "(2+3)*4", "2*(3+4)*5", "10-3-2", "100/10/5")
print([evaluate(s) for s in tests])
print([evaluate(s) == eval(s.replace("/", "//")) for s in tests])
try:
    evaluate("2+")
except SyntaxError as e:
    print("SyntaxError:", e)
```

```text
[14, 20, 70, 5, 2]
[True, True, True, True, True]
SyntaxError: unexpected end of input
```
</details>

## 4. Не регулярны ли скобки?

Покажите, что регулярное выражение `(\(\))*` не распознаёт правильные скобки: найдите строку из языка, которую оно отвергает.

<details><summary>Подсказка</summary>

Проверьте `(())`. См. [правильные скобки](basics.ru.md#правильные-скобки).
</details>

<details><summary>Решение</summary>

```python
print(bool(re.fullmatch(r"(\(\))*", "(())")), balanced("(())"))
```

```text
False True
```

Выражение принимает только повторения `()`, а `(())` — правильная последовательность, которую оно отвергает.
</details>

## 5. Накачка для `aⁿbⁿcⁿ`

Для `p = 3` проверьте перебором, что ни одно разбиение `a³b³c³ = uvxyz` с `|vxy| ≤ 3`, `|vy| ≥ 1` не накачивается при `t = 0…3`.

<details><summary>Подсказка</summary>

Переберите границы `i ≤ j ≤ k ≤ l`. См. [лемма о накачке для КС-языков](advanced.ru.md#лемма-о-накачке-для-кс-языков).
</details>

<details><summary>Решение</summary>

```python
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

print(cfl_pump_fails(3))
```

```text
True
```
</details>
