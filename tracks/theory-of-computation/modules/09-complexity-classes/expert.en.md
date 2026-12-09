---
title: "Complexity classes: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 09-complexity-classes
part: 3
tags: [pspace, exptime, co-np, np-hard, savitch-theorem, ladner-theorem, polynomial-hierarchy, relativization, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Complexity classes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### The main classes

| Class | Definition | Typical problems |
|---|---|---|
| L | deterministic TM, memory `O(log n)` | palindromes, adding numbers |
| NL | nondeterministic, memory `O(log n)` | reachability in a directed graph (NL-complete) |
| P | deterministic polynomial time | shortest paths, spanning tree, matching, primality (AKS) |
| NP | a certificate is verified in polynomial time | SAT, clique, Hamiltonian cycle |
| co-NP | complements of problems in NP | tautology of a formula (co-NP-complete), primality of a number |
| PSPACE | polynomial memory | TQBF (quantified Boolean formulas), many games |
| EXPTIME | time `2^poly(n)` | generalized chess and checkers on an `n × n` board |
| BPP | probabilistic polynomial time, bounded error | polynomial identity testing; believed equal to P |
| BQP | quantum polynomial time | factoring (Shor's algorithm) |

### Known inclusions

`L ⊆ NL ⊆ P ⊆ NP ⊆ PSPACE ⊆ EXPTIME`; `P ⊆ co-NP ⊆ PSPACE`; `P ⊆ BPP ⊆ PSPACE`.

| Statement | Status |
|---|---|
| `NL = co-NL` (Immerman, Szelepcsényi, 1987) | proved |
| `PSPACE = NPSPACE` (Savitch's theorem) | proved: nondeterminism in memory gives a quadratic, not an exponential, gain |
| `P ≠ EXPTIME`, `NL ≠ PSPACE` (hierarchy theorems) | proved |
| `P = NP`? | open |
| `NP = co-NP`? | open (`NP ≠ co-NP` implies `P ≠ NP`) |
| `P = PSPACE`? | open |
| `P = BPP`? | open, but believed equal |

The hierarchy theorems: with a larger time or memory budget strictly more problems are solvable (for example, `DTIME(n) ⊊ DTIME(n²)`).

### Complete problems

| Class | Typical complete problem | Reduction |
|---|---|---|
| NP | SAT, 3-SAT, clique, vertex cover, Hamiltonian cycle, subset sum | polynomial-time |
| co-NP | TAUT (a formula is identically true) | polynomial-time |
| PSPACE | TQBF, generalized geography | polynomial-time |
| EXPTIME | generalized chess | polynomial-time |
| P | Boolean circuit value (CVP) | in memory `O(log n)` |
| NL | reachability in a directed graph | in memory `O(log n)` |

### Two kinds of reductions

| Kind | What is allowed | Where it is used |
|---|---|---|
| Karp (many-one) | one oracle call, the answer unchanged | the definition of NP-completeness |
| Cook (Turing) | many oracle calls | search and optimization problems |

## Internals

**The verifier.** A problem in NP is a machine `V(x, c)` running in polynomial time; `x` is in the language ⇔ there is a `c` of length `poly(|x|)` for which `V` accepts. The definition through a nondeterministic TM is equivalent: it "guesses" `c`.

**The computation tableau (the Cook–Levin theorem).** The configurations of a TM are written as rows of a table of size `poly(n) × poly(n)`; Boolean variables describe the contents of the cells; "locally correct" formulas check that neighboring rows differ by one allowed step. The formula has polynomial size.

**The polynomial hierarchy.** `Σ₁ = NP`, `Π₁ = co-NP`; the next levels are problems of the form "there exists `x` such that for all `y` …". If `P = NP`, the whole hierarchy collapses to P.

**Ladner's theorem.** If `P ≠ NP`, there are problems in NP that are neither in P nor NP-complete ("intermediate"). Candidates: integer factoring, the discrete logarithm, graph isomorphism (for which Babai obtained a quasi-polynomial algorithm in 2015–2017).

**Barriers to proofs.** Three results explain why `P` versus `NP` is so hard: relativization (Baker, Gill, Solovay, 1975: there are oracles relative to which `P = NP` and `P ≠ NP`), natural proofs (Razborov, Rudich, 1994) and algebrization (Aaronson, Wigderson, 2008).

## Gotchas

### 1. Trial division is exponential in the input size

```python
def trial_steps(n):
    steps = 0
    d = 2
    while d * d <= n:
        steps += 1
        if n % d == 0:
            return False, steps
        d += 1
    return True, steps

for bits, p in ((20, 1048573), (30, 1073741789), (40, 1099511627689)):
    print(bits, p, trial_steps(p))
```

```text
20 1048573 (True, 1022)
30 1073741789 (True, 32766)
40 1099511627689 (True, 1048574)
```

For every 10 extra bits the number of steps is multiplied by about 32 (`2⁵`): there are about `2^(bits/2)` steps. Primality testing by the AKS algorithm is polynomial in the number of bits, while trial division is not. "Primality testing is fast" is true only of genuinely polynomial algorithms.

### 2. The number of traveling-salesman routes

```python
import math
print([math.factorial(n - 1) // 2 for n in (5, 10, 15, 20)])
```

```text
[12, 181440, 43589145600, 60822550204416000]
```

There are `(n − 1)!/2` distinct cycles through `n` cities. For 20 cities that is 6·10¹⁶, so enumeration is impossible; exact methods (the Held–Karp dynamic programming in `O(n²·2ⁿ)`, branch and bound) cope with tens or hundreds of cities, and heuristics with millions ([module 10](../10-coping-with-hardness/overview.en.md)).

### 3. NP-hard does not mean membership in NP

The halting problem is NP-hard (every problem in NP reduces to it) but is not in NP: it is undecidable. NP-hard problems can be much harder than NP-complete ones.

### 4. For "no" there may be no certificate

NP speaks of a short proof of "yes". A short proof of "no" (for SAT, unsatisfiability) is unknown: that is the class co-NP. The question `NP = co-NP` is open.

### 5. Polynomial does not mean fast

An algorithm `O(n¹⁰⁰)` is polynomial but useless; conversely, an exponential algorithm with a small base (`1.1ⁿ`) is fine for `n` in the hundreds. Complexity classes describe worst-case asymptotics, not practice.

## Trade-offs and alternatives

- In practice the average case, the structure of inputs and parameters often matter more: see [module 10](../10-coping-with-hardness/overview.en.md) (parameterized complexity, SAT solvers, approximation).
- Probabilistic algorithms (BPP, RP) and quantum ones (BQP) do not remove NP-hardness in general: BQP is believed not to contain NP.
- Circuit complexity (`P/poly`) and communication complexity are other approaches to lower bounds.

## Interview questions

<details><summary>1. What are P and NP?</summary>

P — decision problems solvable in polynomial time; NP — problems whose "yes" answers have a certificate verifiable in polynomial time.
</details>

<details><summary>2. What does "NP-complete" mean?</summary>

The problem is in NP, and every problem in NP reduces to it in polynomial time.
</details>

<details><summary>3. What happens if a polynomial algorithm is found for one NP-complete problem?</summary>

`P = NP` is proved: all problems in NP are solved in polynomial time.
</details>

<details><summary>4. Trick: is "NP" "non-polynomial"?</summary>

No, it is "nondeterministic polynomial". P ⊆ NP.
</details>

<details><summary>5. How do you prove the NP-completeness of a new problem?</summary>

Show that it is in NP (a certificate), and reduce a known NP-complete problem to it in polynomial time.
</details>

<details><summary>6. What is co-NP and how does it differ from NP?</summary>

The complements of problems in NP: a "no" answer has a short certificate. It is unknown whether NP and co-NP coincide.
</details>

<details><summary>7. How does an NP-hard problem differ from an NP-complete one?</summary>

NP-hard — no easier than any problem in NP, but may not be in NP (for example, the halting problem). NP-complete — NP-hard and in NP.
</details>

<details><summary>8. Trick: is the dynamic-programming algorithm for subset sum in `O(n·T)` polynomial?</summary>

No, it is pseudo-polynomial: `T` is exponential in the number of bits of its encoding.
</details>

<details><summary>9. What is PSPACE and how does it relate to NP?</summary>

Problems solvable in polynomial memory. `NP ⊆ PSPACE`; equality is unknown. `PSPACE = NPSPACE` (Savitch's theorem).
</details>

<details><summary>10. What are a Karp reduction and a Cook reduction?</summary>

Karp — one transformation of the input without changing the answer; Cook — a polynomial algorithm with repeated oracle calls.
</details>

<details><summary>11. Trick: "2-SAT and 3-SAT are the same, just with more literals"?</summary>

No: 2-SAT is solved in linear time (through an implication graph), while 3-SAT is NP-complete.
</details>

<details><summary>12. Why has `P ≠ NP` not been proved?</summary>

Known techniques run into three barriers: relativization, natural proofs and algebrization. Fundamentally new ideas are needed.
</details>

## Cheat sheet

- `P ⊆ NP ⊆ PSPACE ⊆ EXPTIME`; `P ≠ EXPTIME`; `P = NP?` is open.
- NP-completeness = in NP + NP-hardness; it is proved by reducing a **known** hard problem to the new one.
- The input size is bits: `O(N)` in the value of a number is exponential.
- Easy variants: 2-SAT, 2-coloring, Euler circuit; hard ones: 3-SAT, 3-coloring, Hamiltonian cycle.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- Next: [10 · Coping with hard problems](../10-coping-with-hardness/overview.en.md); [08 · Turing machines](../08-turing-machines/overview.en.md); [05 · Number theory](../05-number-theory/overview.en.md) (factoring, RSA); [cryptography: post-quantum](../../../cryptography/modules/12-post-quantum/overview.en.md).

## Sources

- [Sipser, Introduction to the Theory of Computation, chapters 7–10](https://math.mit.edu/~sipser/book.html)
- [Arora, Barak, Computational Complexity: A Modern Approach](https://theory.cs.princeton.edu/complexity/)
- [Wikipedia: Complexity class](https://en.wikipedia.org/wiki/Complexity_class), [Savitch's theorem](https://en.wikipedia.org/wiki/Savitch%27s_theorem), [Immerman–Szelepcsényi theorem](https://en.wikipedia.org/wiki/Immerman%E2%80%93Szelepcs%C3%A9nyi_theorem), [Ladner's theorem](https://en.wikipedia.org/wiki/Ladner%27s_theorem), [Polynomial hierarchy](https://en.wikipedia.org/wiki/Polynomial_hierarchy), [Time hierarchy theorem](https://en.wikipedia.org/wiki/Time_hierarchy_theorem)
- [Babai, Graph Isomorphism in Quasipolynomial Time](https://arxiv.org/abs/1512.03547)
