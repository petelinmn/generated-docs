---
title: "Finite automata and regular languages"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 06-finite-automata
part: 2
levels: [1, 2, 3, 4]
tags: [finite-automata, dfa, nfa, regular-expressions, regular-languages, pumping-lemma, subset-construction, automaton-minimization]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Finite automata and regular languages

🌐 [Русский](overview.ru.md) · **English**

## In short

A finite automaton is the simplest model of computation: it has a finite number of states and no memory besides the current state. It reads a string symbol by symbol and at the end says "accept" or "reject". The sets of strings that such automata recognize are the regular languages; regular expressions describe the same sets. Lexers, pattern search, format validation and stateful protocols stand on this.

## Key ideas

- A deterministic automaton (DFA) has exactly one transition per symbol in each state; it runs in time linear in the length of the string.
- A nondeterministic automaton (NFA) may have several transitions or none; it accepts a string if at least one path leads to an accepting state.
- NFAs and DFAs recognize the same languages: nondeterminism adds no power, but can shrink the number of states (in the worst case the DFA is `2ⁿ` times larger).
- Regular expressions and finite automata are equally expressive.
- Regular languages are closed under union, intersection, complement, concatenation and Kleene star.
- An automaton can be minimized: every regular language has a unique minimal DFA.
- Not everything is regular: the language `aⁿbⁿ` requires counting, and an automaton has no memory; the pumping lemma proves it.

## Minimal example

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

## When to use it and when not to

- ✅ Lexical analysis, stateful protocols, format validation, pattern search.
- ✅ You need a guarantee of linear time in the input and no catastrophic backtracking.
- ❌ Nested parentheses, `aⁿbⁿ`, matching opening and closing tags — the automaton lacks memory; you need pushdown automata and context-free grammars ([the next module](../07-context-free-languages/overview.en.md)).
- ❌ Python's "regular expressions" with backreferences go beyond regular languages and can run exponentially long.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | alphabet and language, DFA, examples, NFA, regular expressions |
| [2. Advanced](advanced.en.md) | subset construction, closure, product of automata, minimization, the pumping lemma |
| [3. Expert](expert.en.md) | reference, the Myhill–Nerode theorem, equivalence of regular expressions and automata, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 06 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 06 level 6` |

## Related materials

- Prerequisites: [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md), [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md). Next: [07 · Context-free languages](../07-context-free-languages/overview.en.md).
- Applications: [algorithms: strings](../../../algorithms/modules/13-string-algorithms/overview.en.md) (substring search — the Aho–Corasick automaton), [JavaScript: regular expressions](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md), [compilers](../../../compilers/overview.en.md) (the lexer).
- Application: [lexical analysis](../../../compilers/modules/02-lexing/overview.en.md) — automata and regular expressions in a lexer
