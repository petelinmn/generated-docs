---
title: "Context-free languages: advanced"
lang: en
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

# Context-free languages: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

Examples were run on Python 3.15. The `generate` function comes from the [basic level](basics.en.md).

## Palindromes

The grammar `S → aSa | bSb | a | b | ε` generates palindromes over `{a, b}`. An automaton has to "guess the middle" here, so the pushdown automaton is nondeterministic.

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

## Ambiguity

A grammar is **ambiguous** if some string has more than one parse tree. The classic example: `E → E + E | E * E | n`. The string `n+n*n` reads both as `(n+n)*n` and as `n+(n*n)`. Let us count the trees by dynamic programming over substrings: the root can be any operator.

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

The numbers 2, 5, 14 are Catalan numbers: there are as many trees as ways to place parentheses. For a compiler this is a disaster: `2+3*4` could be both 14 and 20. Ambiguity is removed by **encoding precedence in the grammar**: `E → E + T | T`, `T → T * F | F`, `F → n`. Multiplication sits deeper in the tree, so it is evaluated first; left recursion gives left associativity.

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

**The dangling else.** The grammar `S → if b then S | if b then S else S | s` is ambiguous: in `if b then if b then s else s` the `else` can belong to the inner or the outer `if`.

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

Programming languages resolve this with a rule: `else` belongs to the nearest `if`. There are **inherently ambiguous** languages: all their grammars are ambiguous (an example is `{aⁱbʲcᵏ : i = j or j = k}`); there are almost none in practice.

## Chomsky normal form

Any context-free grammar (without `ε` in the language) can be brought into **Chomsky normal form**: all rules have the form `A → BC` (two nonterminals) or `A → a` (one terminal). For `aⁿbⁿ`, `n ≥ 1`: `S → AB | AC`, `C → SB`, `A → a`, `B → b`. A derivation of any string of length `n` in this form takes exactly `2n − 1` steps, and the parse tree is binary.

## The CYK algorithm

The Cocke–Younger–Kasami algorithm checks whether a string belongs to the language of a grammar in Chomsky normal form by dynamic programming. `T[i][j]` is the set of nonterminals deriving the substring `w[i..j]`. For length 1 these are the rules `A → a`; for longer ones we try the split point `k` and the rules `A → BC`.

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

The time is `O(n³·|G|)`, the memory `O(n²)`. In practice, programming languages use linear LL and LR parsers on restricted classes of grammars, while CYK and its descendants (Earley) are needed where the grammar is arbitrary: for example, in parsing natural languages.

## The pumping lemma for context-free languages

If `L` is context-free, there is a `p` such that any string `w ∈ L`, `|w| ≥ p`, can be split as `w = uvxyz` with `|vxy| ≤ p`, `|vy| ≥ 1` and **for all** `k ≥ 0` the string `uvᵏxyᵏz ∈ L`. The idea: in a deep parse tree a nonterminal repeats on one path, and the part between the repeats can be "pumped" simultaneously on both sides.

Apply it to `L = {aⁿbⁿcⁿ}`. The part `vxy` is shorter than `p`, so it cannot contain both `a` and `c`; so pumping changes the count of at most two of the three letters. Let us check all splits for `p = 3` and `p = 4`:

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

No admissible split can be pumped, so `{aⁿbⁿcⁿ}` is not context-free: a stack can match two groups, but not three.

## Common mistakes

- ❌ Considering ambiguity harmless → ✅ for a compiler these are different programs; precedence and associativity must be built into the grammar.
- ❌ Applying CYK to a grammar not in Chomsky normal form → ✅ convert it first (remove `ε`-rules, unit rules, long right-hand sides).
- ❌ Choosing a convenient split in the pumping lemma → ✅ the split is chosen by the "adversary"; you must prove it for any one.
- ❌ Thinking one stack will match three groups → ✅ `aⁿbⁿcⁿ` is not a context-free language.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Compilers](../../../compilers/overview.en.md); [algorithms: dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md) (CYK is DP over substrings).

## Sources

- [Sipser, Introduction to the Theory of Computation, sections 2.1–2.3](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: CYK algorithm](https://en.wikipedia.org/wiki/CYK_algorithm), [Chomsky normal form](https://en.wikipedia.org/wiki/Chomsky_normal_form), [Ambiguous grammar](https://en.wikipedia.org/wiki/Ambiguous_grammar), [Pumping lemma for context-free languages](https://en.wikipedia.org/wiki/Pumping_lemma_for_context-free_languages)
