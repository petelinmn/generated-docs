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
updated: 2026-12-24
---

# Finite automata and regular languages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md) · **Time:** ~3 h

## What this module is about

[Module 02](../02-sets-relations-functions/basics.en.md) defined sets and functions, [module 04](../04-graph-theory/basics.en.md) directed graphs. A finite automaton is a graph whose arcs are labelled with symbols. From this module on the track moves from mathematics to computation: which tasks can be solved by a machine with limited memory. By the end of the module the reader can:

- define a language and build a DFA with a transition table;
- explain how an NFA differs from a DFA and why they recognise the same languages;
- connect automata with regular expressions;
- understand why an automaton has no counter and where the regular expression “explosion” comes from.

## The model: a machine with limited memory

An **alphabet** is a finite set of symbols, a **string** is a sequence of them, a **language** is a set of strings. A **finite automaton** reads a string symbol by symbol keeping only the current **state** from a finite set. The analogy is a turnstile: it “remembers” only whether it is open or closed; how many people have passed it does not know. An automaton accepts a string if after the last symbol it is in one of the **accepting** states. A **deterministic** one (DFA) has exactly one transition per symbol in each state; a **nondeterministic** one (NFA) allows several transitions or none and accepts a string if at least one accepting path exists. The languages recognised by such automata are called **regular**; the languages of **regular expressions** are among them.

```mermaid
stateDiagram-v2
  [*] --> locked
  locked --> unlocked: coin
  locked --> locked: push
  unlocked --> unlocked: coin
  unlocked --> locked: push
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. The last line compares times instead of printing seconds: absolute values depend on the machine.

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

## A scenario: a turnstile, number scanning and a regex “explosion”

An automaton is a table “state, symbol → state”. The first example is a turnstile, the second scans a number `-?\d+(\.\d+)?`: a missing transition in the table means a trap state, and the result is compared with the regular expression from `re`. The third shows a practical conclusion of the theory: the regular expression `(a+)+$` in a backtracking engine on the string `aaaa…ab` tries exponentially many splits, while an automaton for the same language makes one step per symbol.

`app.py`:

```python
import re
import time

# 1. A turnstile: states, input symbols, transition table
TURNSTILE = {
    ("locked", "coin"): "unlocked",
    ("locked", "push"): "locked",
    ("unlocked", "coin"): "unlocked",
    ("unlocked", "push"): "locked",
}

def run(table, start, symbols):
    state, trace = start, [start]
    for symbol in symbols:
        state = table[(state, symbol)]
        trace.append(state)
    return trace

print(" -> ".join(run(TURNSTILE, "locked", ["push", "coin", "coin", "push", "push"])))

# 2. A number scanner as a DFA: -?digits(.digits)?  with an explicit trap state
def classify(ch):
    return "digit" if ch.isdigit() else ch if ch in "-." else "other"

NUMBER = {
    ("start", "-"): "sign", ("start", "digit"): "int",
    ("sign", "digit"): "int",
    ("int", "digit"): "int", ("int", "."): "dot",
    ("dot", "digit"): "frac",
    ("frac", "digit"): "frac",
}

def is_number(text):
    state = "start"
    for ch in text:
        state = NUMBER.get((state, classify(ch)), "trap")      # missing transition -> trap
        if state == "trap":
            return False
    return state in {"int", "frac"}

for text in ("42", "-7.5", "3.", "--1", "1.2.3", ""):
    print(repr(text), is_number(text), bool(re.fullmatch(r"-?\d+(\.\d+)?", text)))

# 3. The same language, two engines: backtracking can blow up, a DFA cannot
ONLY_A = {("start", "a"): "ok", ("ok", "a"): "ok"}          # language a+ : (a+)+$ accepts the same strings

def dfa_accepts(text):
    state = "start"
    for ch in text:
        state = ONLY_A.get((state, ch), "trap")
        if state == "trap":
            return False
    return state == "ok"

def regex_seconds(n):
    began = time.perf_counter()
    re.match(r"(a+)+$", "a" * n + "b")                      # fails, but only after trying every split
    return time.perf_counter() - began

print("DFA, 50000 letters and a b:", dfa_accepts("a" * 50000 + "b"), "| 50000 letters:", dfa_accepts("a" * 50000))
print("regex time grows at least 3x when n grows by 2:", regex_seconds(24) > 3 * regex_seconds(22))
```

```text
locked -> locked -> unlocked -> unlocked -> locked -> locked
'42' True True
'-7.5' True True
'3.' False False
'--1' False False
'1.2.3' False False
'' False False
DFA, 50000 letters and a b: False | 50000 letters: True
regex time grows at least 3x when n grows by 2: True
```

### Walkthrough

- The turnstile: `locked → locked → unlocked → unlocked → locked → locked`. The sequence `push, coin, coin, push, push` shows that the state keeps everything the automaton needs to know about the past: open or closed; how many coins there were does not matter.
- The number scanner: `42` and `-7.5` are accepted, `3.` (no digit after the dot), `--1` (a repeated sign), `1.2.3` (a second dot) and the empty string are not. For every string the automaton's result matches `re.fullmatch`: this is one regular language written in two ways. The states `int` and `frac` are accepting, `dot` and `sign` are not, because a string cannot end correctly in them.
- The missing pairs in the `NUMBER` table are not a mistake: `.get(..., "trap")` sends the automaton into a trap from which there is no exit. A complete DFA is defined on every symbol in every state; the trap makes this explicit.
- The automaton for `a+` processes 50000 letters and a `b` in one pass and returns `False`, and for 50000 letters it returns `True`. The regular expression `(a+)+$` on `aaa…ab` tries the splits of the string into groups because of the nested repeat; when `n` grows by just 2 the time grows at least threefold. For regular languages such an “explosion” is not necessary: the language admits a linear automaton and a bad engine simply chose a bad way.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| format validation (number, date, identifier) | a regular expression or an automaton | manual character parsing with flags |
| lexical analysis, tokens | an automaton (scanner generators) | parsing nested brackets: a stack is needed |
| protocols and states (turnstile, session, order) | an explicit finite automaton | a scatter of boolean flags |
| searching a pattern in a stream | an automaton: one pass, constant memory | storing the whole stream and searching |
| balanced brackets, `aⁿbⁿ` | a context-free grammar ([module 07](../07-context-free-languages/overview.en.md)) | a regular expression: the languages are not regular |
| untrusted expressions from a user | an engine with linear time | a backtracking engine |

Comparison with analogues: Automata underlie [lexical analysis](../../../compilers/modules/02-lexing/overview.en.md) in compilers and regular expressions in [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md) and [Python](../../../python/overview.en.md). There are two kinds of engines: backtracking ones (Perl, Python, JavaScript) support backreferences but allow exponential time; automaton-based ones (Go `regexp`, RE2, Rust `regex`) guarantee linear time but lack some features. Finite automata for business process states are applied in [software design](../../../software-design/overview.en.md) (the State pattern), protocols ([networks](../../../networks/overview.en.md)) and workflows. More powerful models are pushdown automata and Turing machines ([module 08](../08-turing-machines/overview.en.md)).

## Try it yourself

1. Allow the sign `+` in `is_number`. What changes are needed in the table and in `classify`?
2. Replace `NUMBER.get((state, classify(ch)), "trap")` with `NUMBER[(state, classify(ch))]` and check `--1`. What happens?
3. Replace `(a+)+$` with `a+$` in the last line. How will the time grow?

<details>
<summary>Answers</summary>

1. `classify` must return `+` as a separate class (`ch if ch in "-+."`), and the entry `("start", "+"): "sign"` must be added to the table. The result: `+5` is accepted, `+-5` is not. Extending the language comes down to adding table rows.
2. A `KeyError: ('sign', '-')` is raised: there is no transition and the table cannot answer “no”. Without a trap the automaton stays partial; an explicit trap state makes it complete.
3. The time becomes linear in the string length: `a+$` has no nested repeat and on failure the engine tries only `n` lengths of the match, not exponentially many splits. The cause of the “explosion” is not the language itself but the ambiguity of the expression `(a+)+`.

</details>

## Summary

- An automaton keeps only the current state from a finite set; it has no counter and no stack.
- A DFA is defined by a transition table; a missing transition means a trap.
- An NFA accepts if an accepting path exists; it can be simulated with a set of current states.
- DFAs, NFAs and regular expressions describe one class — regular languages.
- Backtracking regular expressions can run exponentially long; an automaton for the same language reads the string in one pass.

**Next:** what to do when a language needs memory, for example for nested brackets, is in [module 07](../07-context-free-languages/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [05 · Number theory](../05-number-theory/overview.en.md).
- [Algorithms: strings](../../../algorithms/modules/13-string-algorithms/overview.en.md); [JavaScript: regular expressions](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapter 1](https://math.mit.edu/~sipser/book.html)
- [Python: the `re` module](https://docs.python.org/3/library/re.html)
- [Wikipedia: Deterministic finite automaton](https://en.wikipedia.org/wiki/Deterministic_finite_automaton), [Nondeterministic finite automaton](https://en.wikipedia.org/wiki/Nondeterministic_finite_automaton)
