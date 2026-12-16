---
title: "Discrete mathematics and theory of computation"
lang: en
track: theory-of-computation
kind: track
doc: overview
slug: theory-of-computation
tags: [computer-science, discrete-math, automata, computability]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-08
---

# Discrete mathematics and theory of computation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Discrete mathematics gives the language for stating and proving properties of programs, and the theory of computation answers what can be computed at all and at what cost. The track goes from logic and sets to automata, Turing machines and the classes P and NP. The practical payoff is knowing why a regular expression cannot parse nested brackets and when looking for a fast exact solution is pointless.

**Prerequisites:** school mathematics.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Language of the examples | Python 3.12+ |
| Project manager | [uv](https://docs.astral.sh/uv/) |
| Module code | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Run all module tests | `uv run pytest` inside `code/` |
| Run one example | `uv run python examples/ex01_name.py` |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Default module detail level: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Logic and proofs](modules/01-logic-and-proofs/overview.en.md) — propositions, predicates, induction, loop invariants
- [02 · Sets, relations, functions](modules/02-sets-relations-functions/overview.en.md) — operations, equivalence and order relations, cardinality
- [03 · Combinatorics and probability](modules/03-combinatorics-and-probability/overview.en.md) — permutations, combinations, pigeonhole principle, expected value, birthday paradox
- [04 · Graph theory](modules/04-graph-theory/overview.en.md) — degrees, trees, Euler and Hamilton paths, coloring, planarity

### Part 2. Advanced topics

- [05 · Number theory and cryptography](modules/05-number-theory/overview.en.md) — divisibility, modular arithmetic, Euclid's algorithm, RSA
- [06 · Finite automata and regular languages](modules/06-finite-automata/overview.en.md) — DFA, NFA, regular expressions, pumping lemma
- [07 · Context-free languages](modules/07-context-free-languages/overview.en.md) — grammars, pushdown automata, ambiguity

### Part 3. Expert topics

- [08 · Turing machines and computability](modules/08-turing-machines/overview.en.md) — Church-Turing thesis, halting problem, Rice's theorem
- [09 · Complexity classes](modules/09-complexity-classes/overview.en.md) — P, NP, reductions, NP-completeness, PSPACE
- [10 · Coping with hard problems](modules/10-coping-with-hardness/overview.en.md) — approximation algorithms, heuristics, parameterization, SAT solvers

## Related tracks

- [Algorithms and data structures](../algorithms/overview.en.md) — applications: complexity estimates and graph algorithms
- [Compilers](../compilers/overview.en.md) — automata and grammars in practice
- [Post-quantum cryptography](../cryptography/modules/12-post-quantum/overview.en.md)
- [Unity](../unity/overview.en.md)

## Sources

- [MIT 6.042J Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [MIT 18.404J Theory of Computation](https://ocw.mit.edu/courses/18-404j-theory-of-computation-fall-2020/)
- [Python: re](https://docs.python.org/3/library/re.html)
