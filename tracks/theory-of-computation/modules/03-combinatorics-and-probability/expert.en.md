---
title: "Combinatorics and probability: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, probability, distributions, markov, chebyshev, simpson-paradox, hash-collisions, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Combinatorics and probability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Counting formulas

| What | Formula | Python |
|---|---|---|
| permutations | `n!` | `math.factorial(n)` |
| arrangements without repeats | `n!/(n−k)!` | `math.perm(n, k)` |
| arrangements with repeats | `nᵏ` | `n ** k`, `itertools.product(..., repeat=k)` |
| combinations | `C(n, k)` | `math.comb(n, k)` |
| combinations with repeats | `C(n+k−1, k)` | — |
| permutations with repeats | `n!/(k₁!…kₘ!)` | — |
| solutions of `x₁+…+xₘ = n`, `xᵢ ≥ 0` | `C(n+m−1, m−1)` | — |
| derangements | `D(n) = Σ(−1)ᵏ n!/k!` | — |
| Catalan numbers | `C(2n, n)/(n+1)` | `math.comb(2*n, n)//(n+1)` |

Identities: `C(n, k) = C(n, n−k)`; `Σₖ C(n, k) = 2ⁿ`; `Σₖ (−1)ᵏ C(n, k) = 0` for `n ≥ 1`; the binomial theorem `(x+y)ⁿ = Σ C(n,k) xᵏ yⁿ⁻ᵏ`.

### Probability

| Concept | Formula |
|---|---|
| complement | `P(¬A) = 1 − P(A)` |
| union | `P(A ∪ B) = P(A) + P(B) − P(A ∩ B)` |
| conditional | `P(A\|B) = P(A ∩ B)/P(B)` |
| independence | `P(A ∩ B) = P(A)·P(B)` |
| total probability | `P(B) = Σ P(B\|Aᵢ)P(Aᵢ)` |
| Bayes | `P(A\|B) = P(B\|A)P(A)/P(B)` |
| expectation | `E[X] = Σ x·P(X=x)`, `E[X+Y] = E[X]+E[Y]` |
| variance | `Var(X) = E[X²] − E[X]²`; for independent ones `Var(X+Y) = Var(X)+Var(Y)` |

### Main distributions

| Distribution | What it describes | Expectation |
|---|---|---|
| discrete uniform | one of `n` outcomes | `(n+1)/2` for `1…n` |
| Bernoulli(p) | success/failure | `p` |
| binomial(n, p) | the number of successes in `n` trials | `n·p` |
| geometric(p) | the number of trials until the first success | `1/p` |

A check of the binomial: for `n = 10`, `p = 1/3` the probabilities sum to `1`, and the expectation is `10/3`, like `n·p`.

```python
n, p = 10, F(1, 3)
pm = [math.comb(n, k) * p ** k * (1 - p) ** (n - k) for k in range(n + 1)]
print(sum(pm), sum(k * q for k, q in enumerate(pm)), n * p)
```

```text
1 10/3 10/3
```

## Internals

### A probability space

Formally probability is a function `P` on events with the axioms: `P(S) = 1`, `P(A) ≥ 0`, and for pairwise mutually exclusive events `P(⋃Aᵢ) = ΣP(Aᵢ)`. Everything else (the complement, the union, Bayes) is derived from them.

### Linearity of expectation

`E[X + Y] = E[X] + E[Y]` follows from the definition of expectation as a sum over outcomes and does not need independence. For the maximum of two dice `E[max] = 161/36`, not `3.5` — the maximum is not linear.

### Inequalities

- **Markov:** for `X ≥ 0` and `a > 0`: `P(X ≥ a) ≤ E[X]/a`.
- **Chebyshev:** `P(|X − E[X]| ≥ a) ≤ Var(X)/a²`.

For the sum of two dice (`E = 7`, `Var = 35/6`): `P(X ≥ 10) = 1/6 ≤ 7/10` (Markov), `P(|X − 7| ≥ 3) = 1/3 ≤ 35/54` (Chebyshev). The bounds are valid but coarse.

### Bounds for hashes

A collision among `n` values in `d` cells is expected at `n ≈ √(2·d·ln 2)`: for `d = 365` that is `22.49`, for a 32-bit hash `d = 2³²` — `77 163`. The exact count: at `n = 77 163` the collision probability is `0.5`, at `n = 9 300` — `0.01`. That is why 32-bit hashes are unsuitable for identifying a large number of objects.

> ⚠️ Verify: the approximation `√(2·d·ln 2)` for probability 1/2 gives the right order; the derivation of the formula was not proved here.

## Gotchas

### 1. A false "fifty-fifty"

"I will win or lose" is not 1/2: equal likelihood of outcomes is needed.

### 2. The gambler's fallacy

After five heads in a row the probability of heads on the sixth flip stays `1/2` (enumerating all 6-flip series that start with five heads gives `1/2`).

### 3. The reverse conditional probability

`P(test+ | sick) = 0.95`, but `P(sick | test+) ≈ 0.16` at a prevalence of 1%.

### 4. Mutually exclusive and independent

The events "the first die shows 1" and "the first die shows 2" are mutually exclusive: `P(A ∩ B) = 0`, but `P(A)P(B) = 1/36 ≠ 0`, so they are dependent.

### 5. Simpson's paradox

Treatment A is better than B in each of two groups (`93.1%` against `86.7%` in mild cases, `73.0%` against `68.8%` in severe ones), but in total B is better (`78.0%` against `82.6%`): the groups differ in size. Aggregating over a hidden variable changes the conclusion.

### 6. `float` and precision

A loop `0.1 + 0.1 + …` ten times gives `0.9999999999999999`, while `sum([0.1]*10)` in Python 3.12+ gives `1.0` (built-in compensation); `math.fsum` is exact. For exact probabilities use `Fraction`.

### 7. Edge values of `math.comb`

`math.comb(5, 7)` is `0`, `math.comb(0, 0)` is `1`, `math.perm(5)` is `120`; for a negative `n` — `ValueError: n must be a non-negative integer`.

### 8. Big numbers are exact

`math.factorial(30)` is `265252859812191058636308480000000`, and `100!` has 158 digits: Python integers do not overflow, but computations grow in time.

### 9. The mean need not be a value

For a die `E[X] = 7/2`, and the value 3.5 never occurs.

### 10. Enumeration versus a formula

Enumeration suits checking on small `n`; for large ones only formulas: `C(52, 5) = 2 598 960` can still be enumerated, `C(100, 50)` cannot.

## Trade-offs and alternatives

| Approach | When | Cost |
|---|---|---|
| Formulas | an exact answer | must be derived and justified |
| Enumerating outcomes | checks, small problems | exponential growth |
| Simulation (Monte Carlo) | complex systems | statistical error |
| Bounds (Markov, Chebyshev, Chernoff) | an estimate without full knowledge | coarse estimates |
| Exact fractions (`Fraction`) | small computations without rounding errors | slower than `float` |

## Interview questions

<details><summary>1. How do arrangements differ from combinations?</summary>

In arrangements order matters (`P(n, k)`), in combinations it does not (`C(n, k) = P(n, k)/k!`).
</details>

<details><summary>2. How many subsets does an `n`-element set have and how is it related to `C(n, k)`?</summary>

`2ⁿ = Σ C(n, k)`: there are exactly `C(n, k)` subsets of size `k`.
</details>

<details><summary>3. How do you find the number of solutions of `x₁ + x₂ + x₃ = n` in non-negative integers?</summary>

"Stars and bars": `C(n + 2, 2)`.
</details>

<details><summary>4. What is inclusion–exclusion?</summary>

The size of a union: add the single sets, subtract the pairwise intersections, add the triple ones, and so on.
</details>

<details><summary>5. What are independent events?</summary>

`P(A ∩ B) = P(A)·P(B)`. Mutually exclusive events with non-zero probability are dependent.
</details>

<details><summary>6. State Bayes' formula.</summary>

`P(A|B) = P(B|A)·P(A)/P(B)`; the denominator comes from the total probability formula.
</details>

<details><summary>7. Why is switching doors advantageous in the Monty Hall problem?</summary>

The host opens an empty door knowing where the prize is: switching wins in `2/3` of cases.
</details>

<details><summary>8. What is linearity of expectation and when does it work?</summary>

`E[X + Y] = E[X] + E[Y]` always, even for dependent variables.
</details>

<details><summary>9. What is the average number of fixed points of a random permutation?</summary>

`1` for any `n`: each position is fixed with probability `1/n`.
</details>

<details><summary>10. What is the birthday paradox and why does it matter in computer science?</summary>

A collision appears at `n ≈ √(2·d·ln 2)`; so hashes of identifiers must be noticeably longer.
</details>

<details><summary>11. What is Simpson's paradox?</summary>

A trend in each group can disappear or reverse when groups of different sizes are merged.
</details>

<details><summary>12. How does expectation differ from the median and the mode?</summary>

Expectation is a weighted average; the median splits the distribution in half; the mode is the most probable value.
</details>

## Cheat sheet

```text
n! · P(n,k)=n!/(n-k)! · C(n,k) · C(n+k-1,k) (with repeats) · C(n+m-1,m-1) (stars & bars)
P(A|B)=P(A∩B)/P(B) · Bayes: P(A|B)=P(B|A)P(A)/P(B)
E[X+Y]=E[X]+E[Y] always · Var adds for independent · birthday: n ≈ sqrt(2 d ln 2)
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [Algorithms: probabilistic structures](../../../algorithms/modules/15-probabilistic-structures/overview.en.md); [04 · Graph theory](../04-graph-theory/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `math`](https://docs.python.org/3/library/math.html), [`sum`](https://docs.python.org/3/library/functions.html#sum)
- [Wikipedia: Simpson's paradox](https://en.wikipedia.org/wiki/Simpson%27s_paradox), [Markov's inequality](https://en.wikipedia.org/wiki/Markov%27s_inequality), [Chebyshev's inequality](https://en.wikipedia.org/wiki/Chebyshev%27s_inequality)
