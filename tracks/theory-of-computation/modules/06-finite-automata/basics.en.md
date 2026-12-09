---
title: "Finite automata and regular languages: basics"
lang: en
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

# Finite automata and regular languages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ works).

## Why this matters

Any program that "reads input and remembers a little about it" is an automaton: parsing a number, a handshake protocol, password entry with format checking, a turnstile. The theory tells what such "memory of a finite number of states" can and cannot do.

## Alphabets, strings, languages

An **alphabet** `Σ` is a finite set of symbols, for example `{0, 1}`. A **string** is a finite sequence of symbols; the empty string is written `ε`. A **language** is any set of strings over an alphabet, for example "strings ending in `01`". The recognition problem: given a string, say whether it belongs to the language.

## The deterministic finite automaton (DFA)

A DFA is a five-tuple `(Q, Σ, δ, q₀, F)`: a finite set of states `Q`, an alphabet `Σ`, a transition function `δ: Q × Σ → Q`, a start state `q₀` and a set of accepting states `F`. The automaton starts in `q₀`, moves to a new state on each symbol, and the string is accepted if it ends in a state from `F`.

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

The state is the remainder of the number read so far. Appending a bit `c` turns the number `v` into `2v + c`, so the new remainder is `(2r + c) mod 3`. A check over all strings of length up to 10:

```python
import itertools
ok = all(d3.accepts(w) == (int(w or "0", 2) % 3 == 0)
         for n in range(0, 11) for w in map("".join, itertools.product("01", repeat=n)))
print(ok)
```

```text
True
```

Note that the empty string is accepted here (the number 0 is divisible by 3). Such details must be discussed when building an automaton.

## The nondeterministic finite automaton (NFA)

In an NFA there may be several transitions on one symbol from a state, or none. A string is accepted if there **exists** a path ending in an accepting state. An NFA can be simulated by keeping the **set** of states the automaton could be in:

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

The automaton "guesses" that the current one is the third from the end and verifies the guess: in state 0, reading `1`, it goes to two states at once. For `0100` the last three symbols are `100`, and the first of them is `1`, so an accepting path exists.

An NFA is more compact: for "the `k`-th symbol from the end is 1" it needs `k + 1` states, while a DFA needs `2ᵏ` (see the [advanced level](advanced.en.md#subset-construction)).

## Regular expressions

A regular expression describes a language with three operations: **union** `a|b`, **concatenation** `ab` and the **Kleene star** `a*` (zero or more repetitions). Everything else in practical libraries (`+`, `?`, `[a-z]`, `\d`) is shorthand. The class of languages described by such expressions coincides with those of DFAs and NFAs: these are the **regular languages**.

```python
import re

# even number of 'a' over {a, b}
pat = re.compile(r"(?:b*ab*a)*b*")
print([w for w in ("", "b", "aa", "aba", "abab", "bab") if pat.fullmatch(w)])
```

```text
['', 'b', 'aa', 'aba', 'abab']
```

To test a whole string use `re.fullmatch`: `re.match` checks only the beginning (see [gotchas](expert.en.md#gotchas)).

## Common beginner mistakes

- ❌ Forgetting that a DFA is defined for every symbol in every state → ✅ add a trap state for impossible continuations.
- ❌ Assuming an automaton has a counter → ✅ it has only states; it cannot count to an arbitrary `n`.
- ❌ Confusing "substring" and "whole string" in a regular expression → ✅ `fullmatch` or `^…$`.
- ❌ Not thinking about the empty string → ✅ decide whether `ε` is accepted.

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [05 · Number theory](../05-number-theory/overview.en.md).
- [Algorithms: strings](../../../algorithms/modules/13-string-algorithms/overview.en.md); [JavaScript: regular expressions](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 1](https://math.mit.edu/~sipser/book.html)
- [Python: the `re` module](https://docs.python.org/3/library/re.html)
- [Wikipedia: Deterministic finite automaton](https://en.wikipedia.org/wiki/Deterministic_finite_automaton), [Nondeterministic finite automaton](https://en.wikipedia.org/wiki/Nondeterministic_finite_automaton)
