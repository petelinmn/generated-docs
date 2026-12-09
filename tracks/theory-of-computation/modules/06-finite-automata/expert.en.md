---
title: "Finite automata and regular languages: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 06-finite-automata
part: 2
tags: [myhill-nerode, kleene-theorem, thompson-construction, regex-backtracking, redos, regular-languages, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Finite automata and regular languages: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Models and their equivalence

| Model | State | Power |
|---|---|---|
| DFA | one | regular languages |
| NFA | a set | regular languages |
| NFA with ε-transitions | a set, transitions without reading | regular languages |
| regular expression (union, concatenation, star) | — | regular languages |
| regular expression with backreferences | — | wider than regular, matching is NP-hard |
| finite-state machine with output (Mealy, Moore) | one | transducers, not recognizers |

### Conversions and their cost

| Conversion | Size of the result |
|---|---|
| regular expression → NFA (Thompson's construction) | linear in the expression |
| NFA → DFA (subsets) | up to `2ⁿ` states |
| DFA → minimal DFA | no larger than the original; Moore's algorithm `O(n²·|Σ|)`, Hopcroft's `O(n·|Σ|·log n)` |
| DFA → regular expression (state elimination) | can grow exponentially |
| complement of a DFA | same number of states (the automaton is complete) |
| complement of an NFA | up to `2ⁿ` (through a DFA) |
| intersection of two DFAs | `n·m` states |

### Problems and complexity

| Problem | For a DFA |
|---|---|
| is a string in the language | `O(|w|)` |
| is the language empty | reachability of an accepting state, `O(n)` |
| is the language finite | look for a reachable cycle on a path to an accepting state |
| are two languages equivalent | minimization, or symmetric difference being empty |
| inclusion `L₁ ⊆ L₂` | `L₁ ∩ (Σ* \ L₂)` is empty |

## Internals

**The Myhill–Nerode theorem.** Two strings `u` and `v` are **indistinguishable** with respect to a language `L` if for every continuation `z` the strings `uz` and `vz` are either both in `L` or both not. A language is regular ⇔ the number of indistinguishability classes is finite, and that number is the size of the minimal DFA. For `{aⁿbⁿ}` the strings `aⁿ` are pairwise distinguishable (the continuation `bⁿ`), so there are infinitely many classes — the language is not regular. This is a stronger and more precise tool than the pumping lemma.

**Kleene's theorem.** The class of languages of regular expressions coincides with the class of languages of finite automata. The direction "expression → automaton" is given by Thompson's construction: for `a`, `ε`, `r|s`, `rs`, `r*` a small NFA with ε-transitions is built and the parts are glued. The direction "automaton → expression" is state elimination: states are replaced one by one with edges labeled by expressions.

**How `re` works in Python.** The `re` module is **not** an automaton but a backtracking search: it tries alternatives in order and backs up on failure. This gives backreferences, lazy quantifiers and capture groups, but makes matching time exponential on "bad" expressions. Automaton-based engines (RE2, Rust `regex`) guarantee linear time, but do not support backreferences.

## Gotchas

### 1. `$` matches before a trailing newline

```python
import re
print(bool(re.match(r"^a$", "a\n")), bool(re.fullmatch(r"a", "a\n")), bool(re.match(r"a\Z", "a\n")))
```

```text
True False False
```

Without the `re.MULTILINE` flag, `$` matches at the end of the string **and** before the final `\n`. For an exact check use `re.fullmatch` or `\Z`.

### 2. `\d` in Python 3 is any Unicode digit

```python
print(re.match(r"\d+", "٣٤٥").group(), re.match(r"[0-9]+", "٣٤٥"), re.match(r"\d+", "٣٤٥", re.ASCII))
```

```text
٣٤٥ None None
```

Arabic-Indic digits match `\d`; for ASCII use `[0-9]` or the `re.ASCII` flag.

### 3. The alternation picks the first matching branch, not the longest

```python
print(re.match("a|ab", "ab").group(), re.fullmatch("a|ab", "ab").group())
```

```text
a ab
```

A theoretical regular expression has no notion of "the first branch": the language is the same. In `re`, `match` takes the first successful match from left to right, so the result depends on the order of branches; `fullmatch` forces the engine to go back and take `ab`. POSIX engines return the longest match.

### 4. A backreference goes beyond regular languages

```python
print(bool(re.fullmatch(r"(.+)\1", "abab")), bool(re.fullmatch(r"(.+)\1", "aba")))
```

```text
True False
```

The language `{ww}` — "a string repeated twice" — is not regular (the whole `w` must be remembered), yet `re` recognizes it. Python expressions are wider than "regular" in the theoretical sense.

### 5. Backtracking gives exponential time

Let an NFA have two parallel `a` edges from state 0 to itself — the equivalent of `(a|a)*b`. A backtracking search tries all paths, while a set-of-states simulation holds at most one:

```python
edges = {(0, "a"): [0, 0], (0, "b"): [1]}

def backtrack(q, w, i, counter):
    counter[0] += 1
    if i == len(w):
        return q == 1
    return any(backtrack(t, w, i + 1, counter) for t in edges.get((q, w[i]), []))

def sets(w):
    S, peak = {0}, 1
    for ch in w:
        S = {t for q in S for t in edges.get((q, ch), [])}
        peak = max(peak, len(S))
    return 1 in S, peak

for n in (10, 12, 14, 16):
    w = "a" * n + "a"
    c = [0]
    print(len(w), backtrack(0, w, 0, c), c[0], sets(w))
```

```text
11 False 4095 (False, 1)
13 False 16383 (False, 1)
15 False 65535 (False, 1)
17 False 262143 (False, 1)
```

Each extra symbol doubles the work of backtracking (`2ⁿ⁺¹ − 1` calls), while the set-of-states automaton makes one step per symbol. This is how ReDoS (regular expression denial of service) works: `(a+)+$` on `aaaa…b`. Defenses: automaton-based engines, time limits, avoiding nested quantifiers.

## Trade-offs and alternatives

- Regular expressions versus a parser: expressions are good for flat formats; nested structures (JSON, HTML) need [context-free parsing](../07-context-free-languages/overview.en.md).
- A DFA is fast on input but may be huge; an NFA is compact but slower. A compromise is lazy on-demand DFA construction (how RE2 and grep work).
- Finite-state machines with output (Mealy, Moore) are the basis of digital logic and protocols.

## Interview questions

<details><summary>1. How does a DFA differ from an NFA, and which is more powerful?</summary>

A DFA has exactly one transition per symbol from a state, an NFA has any number. They are equal in power: both recognize regular languages. An NFA can be exponentially more compact.
</details>

<details><summary>2. How do you turn an NFA into a DFA, and what does it cost?</summary>

By subset construction; in the worst case `2ⁿ` states, and the example "the `k`-th symbol from the end is 1" shows the bound is attainable.
</details>

<details><summary>3. Which operations keep the class of regular languages closed?</summary>

Union, intersection, complement, difference, concatenation, Kleene star, reversal.
</details>

<details><summary>4. How do you prove that a language is not regular?</summary>

With the pumping lemma or the Myhill–Nerode theorem (infinitely many indistinguishability classes); also through closure (an intersection with a regular language giving a known non-regular language).
</details>

<details><summary>5. Trick: does the pumping lemma prove regularity?</summary>

No, it is only a necessary condition. There are non-regular languages that "can be pumped".
</details>

<details><summary>6. Why is `{aⁿbⁿ}` not regular?</summary>

The automaton would have to remember `n`, while there are finitely many states. Formally: by the pumping lemma `y` lies in the block of `a`, and pumping breaks the equality.
</details>

<details><summary>7. How do you check the equivalence of two DFAs?</summary>

Minimize both and compare (are they isomorphic), or build the DFA of the symmetric difference and check that no accepting state is reachable.
</details>

<details><summary>8. Trick: is a Python regular expression with a backreference regular?</summary>

No. `(.+)\1` recognizes `{ww}`, which is not regular; such expressions do not reduce to a finite automaton.
</details>

<details><summary>9. What is ReDoS and how do you defend against it?</summary>

Exponential time of a backtracking engine on a "bad" expression and input. Defenses: linear-time automaton engines, limiting length and time, avoiding nested quantifiers.
</details>

<details><summary>10. Trick: how does `re.match("a|ab", "ab")` differ from `re.fullmatch("a|ab", "ab")`?</summary>

`match` returns `a` (the first successful branch), `fullmatch` returns `ab` because it requires matching to the end.
</details>

<details><summary>11. What is a minimal DFA and is it unique?</summary>

The DFA with the fewest states for a given language; unique up to renaming of states.
</details>

<details><summary>12. How many states does the product of two DFAs have?</summary>

Up to `n·m`.
</details>

## Cheat sheet

- DFA = NFA = regular expressions in power; NFA → DFA up to `2ⁿ`.
- Not regular: `{aⁿbⁿ}`, `{ww}`, palindromes, balanced parentheses.
- Python `re` is backtracking, not an automaton: watch out for ReDoS and use `fullmatch`.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- Next module: [07 · Context-free languages](../07-context-free-languages/overview.en.md); [algorithms: strings](../../../algorithms/modules/13-string-algorithms/overview.en.md); [compilers](../../../compilers/overview.en.md); [JavaScript: regular expressions](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation](https://math.mit.edu/~sipser/book.html)
- [Python: the `re` module](https://docs.python.org/3/library/re.html), [Regular Expression HOWTO](https://docs.python.org/3/howto/regex.html)
- [Wikipedia: Myhill–Nerode theorem](https://en.wikipedia.org/wiki/Myhill%E2%80%93Nerode_theorem), [Kleene's theorem](https://en.wikipedia.org/wiki/Kleene%27s_theorem), [Thompson's construction](https://en.wikipedia.org/wiki/Thompson%27s_construction), [ReDoS](https://en.wikipedia.org/wiki/ReDoS)
- [RE2: syntax and guarantees](https://github.com/google/re2/wiki/Syntax)
