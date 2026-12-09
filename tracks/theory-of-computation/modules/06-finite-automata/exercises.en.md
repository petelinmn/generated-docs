---
title: "Exercises: finite automata and regular languages"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 06-finite-automata
part: 2
tags: [dfa, nfa, subset-construction, regular-expressions, pumping-lemma]
status: draft
updated: 2026-12-09
---

# Exercises: finite automata and regular languages

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Setup (classes from the [basic](basics.en.md) and [advanced](advanced.en.md) levels):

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

## 1. Contains the substring `ab`

Build a DFA over `{a, b}` that accepts strings containing `ab`. Check it on all strings of length up to 8.

<details><summary>Hint</summary>

Three states: have not seen `a`; just saw `a`; already saw `ab` (absorbing). See [DFA](basics.en.md#the-deterministic-finite-automaton-dfa).
</details>

<details><summary>Solution</summary>

```python
d = {(0, "a"): 1, (0, "b"): 0, (1, "a"): 1, (1, "b"): 2, (2, "a"): 2, (2, "b"): 2}
dfa = DFA(d, 0, {2})
print(all(dfa.accepts(w) == ("ab" in w) for w in words("ab", 8)))
```

```text
True
```
</details>

## 2. Ends in `01`: an NFA and subsets

Build an NFA over `{0, 1}` for strings ending in `01`, check it, and count how many states you get after subset construction.

<details><summary>Hint</summary>

In state 0, reading `0`, the automaton goes to 0 and to 1 (it guesses the start of the suffix). See [subset construction](advanced.en.md#subset-construction).
</details>

<details><summary>Solution</summary>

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

The DFA has as many states as the NFA: nondeterminism saves nothing here.
</details>

## 3. A regular expression

Write a regular expression for strings over `{a, b}` with an even number of `a` that end in `b`, and check it against an automaton.

<details><summary>Hint</summary>

Pairs of `a` with any `b` between them repeat: `(b*ab*a)*`; after them `b*` and a mandatory final `b`. See [regular expressions](basics.en.md#regular-expressions).
</details>

<details><summary>Solution</summary>

```python
pat = re.compile(r"(?:b*ab*a)*b*b")
ev = DFA({(0, "a"): 1, (1, "a"): 0, (0, "b"): 0, (1, "b"): 1}, 0, {0})
print(all(bool(pat.fullmatch(w)) == (ev.accepts(w) and w.endswith("b")) for w in words("ab", 9)))
```

```text
True
```
</details>

## 4. Pumping for `aⁿbⁿ`

For `p = 4` check by brute force that no split `a⁴b⁴ = xyz` with `|xy| ≤ 4`, `|y| ≥ 1` can be pumped for `k = 0…3`.

<details><summary>Hint</summary>

Iterate over the boundaries `i < j ≤ p` and check that at least one `xyᵏz` leaves the language. See [the pumping lemma](advanced.en.md#the-pumping-lemma).
</details>

<details><summary>Solution</summary>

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

## 5. Minimization

For the four-state DFA "even number of `a`" (`δ(q, a) = (q+1) mod 4`, `δ(q, b) = q`, accepting — 0 and 2) find the number of states after minimization.

<details><summary>Hint</summary>

States `q` and `q + 2` behave the same. See [minimization](advanced.en.md#minimization).
</details>

<details><summary>Solution</summary>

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
