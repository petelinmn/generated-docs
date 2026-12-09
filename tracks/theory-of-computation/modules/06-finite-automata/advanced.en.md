---
title: "Finite automata and regular languages: advanced"
lang: en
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

# Finite automata and regular languages: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

Examples were run on Python 3.15. The `DFA` and `NFA` classes come from the [basic level](basics.en.md).

## Subset construction

Any NFA turns into an equivalent DFA: a DFA state is a **set** of NFA states the automaton may be in. The start state is `{q₀}`, and the accepting ones are the sets that contain an accepting NFA state. We build only the reachable sets:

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

The columns are `k`, the number of NFA states (`k + 1`), and the number of reachable DFA states (`2ᵏ`). The language "the `k`-th symbol from the end is one" requires exactly `2ᵏ` DFA states: the automaton must remember the last `k` symbols. So the `2ⁿ` bound in the subset theorem is attainable.

## Closure of regular languages

If `L₁` and `L₂` are regular, then so are:

| Operation | How it is built |
|---|---|
| complement `Σ* \ L` | swap accepting and non-accepting states of a complete DFA |
| intersection `L₁ ∩ L₂` | product of automata, accepting pairs — both accept |
| union `L₁ ∪ L₂` | product, accepting pairs — at least one accepts |
| concatenation, Kleene star | via an NFA with ε-transitions |
| reversal, difference | with the same techniques |

The product runs two automata in parallel:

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

`both` accepts strings with an even number of `a` that end in `b`; `comp` is the complement of "even number of `a`" (odd). Knowing closure, you can prove non-regularity indirectly and check language equivalence: `L₁ = L₂` ⇔ the symmetric difference is empty, and emptiness is checked by searching for a reachable accepting state.

## Minimization

Every regular language has a unique (up to renaming states) **minimal DFA**. The partition algorithm (Moore's): first split the states into accepting and not, then repeatedly split those whose transitions lead to different blocks, until the blocks stop changing. States in one block are indistinguishable.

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

Of the four reachable states there are two distinguishable classes: an even and an odd number of `a`. A minimal DFA is needed to compare automata (minimal ones are isomorphic) and to save memory.

## The pumping lemma

How do you prove a language is **not** regular? The pumping lemma: if `L` is regular, there is a length `p` such that any string `w ∈ L` with `|w| ≥ p` can be split `w = xyz` with `|xy| ≤ p`, `|y| ≥ 1`, and **for all** `k ≥ 0` the string `xyᵏz ∈ L`. The idea: for length `≥ p` the automaton repeats a state, and the loop between the repeats can be walked any number of times.

Applied to `L = {aⁿbⁿ}`: take `w = aᵖbᵖ`; the part `y` lies entirely in the block of `a`, and pumping breaks the equality. Let us check all splits for `p = 4` and `p = 7`:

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

For both `p`, no admissible split can be pumped: the string `xyᵏz` leaves the language for at least one `k` from 0…3. So no `p` fits the lemma, and `{aⁿbⁿ}` is not regular. The brute force for two values is an illustration; the proof works for any `p` at once: `y` consists only of `a`, and `xy²z` has more `a` than `b`.

The lemma is a **necessary** condition for regularity: it can only prove non-regularity. That a language "can be pumped" does not imply it is regular.

## Common mistakes

- ❌ Building the complement of an incomplete DFA by just swapping the accepting states → ✅ first add a trap state so the automaton is complete.
- ❌ Choosing a convenient split in the pumping lemma → ✅ the split is chosen by the "adversary": you must show that **every** split with `|xy| ≤ p`, `|y| ≥ 1` breaks.
- ❌ Thinking the lemma proves regularity → ✅ it works in one direction only.
- ❌ Expecting the DFA after subset construction to stay small → ✅ it can grow to `2ⁿ`.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Algorithms: strings](../../../algorithms/modules/13-string-algorithms/overview.en.md), [compilers](../../../compilers/overview.en.md); the next module is [07 · Context-free languages](../07-context-free-languages/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, sections 1.2–1.4](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Powerset construction](https://en.wikipedia.org/wiki/Powerset_construction), [DFA minimization](https://en.wikipedia.org/wiki/DFA_minimization), [Pumping lemma for regular languages](https://en.wikipedia.org/wiki/Pumping_lemma_for_regular_languages)
