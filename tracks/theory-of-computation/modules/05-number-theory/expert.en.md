---
title: "Number theory: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 05-number-theory
part: 1
tags: [miller-rabin, carmichael-numbers, primitive-root, discrete-logarithm, rsa, modular-arithmetic, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Number theory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Core facts

| What | Formula or statement |
|---|---|
| division with remainder | `a = q·b + r`, `0 ≤ r < b` |
| Euclid's algorithm | `GCD(a, b) = GCD(b, a mod b)`, `O(log n)` steps |
| Bézout's identity | `a·x + b·y = GCD(a, b)` |
| GCD and LCM | `GCD(a, b)·LCM(a, b) = a·b` |
| modular inverse | exists ⇔ `GCD(a, m) = 1` |
| linear congruence `ax ≡ b (mod m)` | `g = GCD(a, m)`: `g` solutions if `g | b`, otherwise none |
| Chinese remainder theorem | for pairwise coprime `mᵢ` the solution is unique modulo `∏mᵢ` |
| Fermat | `p` prime, `p ∤ a` ⇒ `aᵖ⁻¹ ≡ 1 (mod p)` |
| Euler | `GCD(a, n) = 1` ⇒ `a^φ(n) ≡ 1 (mod n)` |
| Wilson | `p` is prime ⇔ `(p − 1)! ≡ −1 (mod p)` |
| `φ(n)` | `n·∏(1 − 1/p)` over primes `p | n` |
| number of divisors | if `n = ∏pᵢ^kᵢ`, then `∏(kᵢ + 1)` |
| density of primes | `π(n) ≈ n / ln n` (the prime number theorem) |

### Python functions

| Task | Function |
|---|---|
| GCD, LCM | `math.gcd`, `math.lcm` (3.9+; accept several arguments) |
| integer root | `math.isqrt` |
| power modulo | `pow(a, n, m)` |
| modular inverse | `pow(a, -1, m)` (3.8+) |
| quotient and remainder | `divmod(a, b)` |
| product | `math.prod` |

## Internals

**Why Euclid's algorithm is fast.** Every two steps the remainder at least halves. The worst case is consecutive Fibonacci numbers: they take the most steps (Lamé's theorem).

**Fast exponentiation.** `pow(a, n, m)` uses `O(log n)` multiplications: the binary expansion of `n` and repeated squaring. That is why `pow(3, 10**18, m)` returns instantly.

**The Miller–Rabin test.** Let `n − 1 = 2ˢ·d` with `d` odd. For prime `n` the sequence `a^d, a^(2d), …, a^(2^(s−1) d)` modulo `n` either starts with 1 or contains −1. If this fails for a base `a`, `n` is composite. For composite `n` at most a quarter of the bases lie, so several random bases make the error probability arbitrarily small. The set of the first twelve prime bases (2…37) is deterministically correct for all `n < 3.3·10²⁴`.

```python
def mr(n, bases=(2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37)):
    if n < 2:
        return False
    for p in bases:
        if n % p == 0:
            return n == p
    d, s = n - 1, 0
    while d % 2 == 0:
        d //= 2
        s += 1
    for a in bases:
        x = pow(a, d, n)
        if x in (1, n - 1):
            continue
        for _ in range(s - 1):
            x = x * x % n
            if x == n - 1:
                break
        else:
            return False
    return True

print(mr(561), mr(2**61 - 1), mr(2**67 - 1))
```

```text
False True False
```

`2⁶¹ − 1` is a Mersenne prime, while `2⁶⁷ − 1` is composite (Cole's famous factorization, 1903).

**Carmichael numbers** are composite `n` for which `aⁿ⁻¹ ≡ 1 (mod n)` for all `a` coprime to `n`. The smallest is 561 `= 3·11·17`: the Fermat test cannot tell them from primes, while Miller–Rabin can.

```python
import math
print(pow(2, 560, 561), all(pow(a, 560, 561) == 1 for a in range(2, 561) if math.gcd(a, 561) == 1))
```

```text
1 True
```

A **primitive root** modulo a prime `p` is a number `g` whose powers run through all nonzero residues (order `p − 1`). Diffie–Hellman rests on them, and the discrete logarithm problem (find `x` from `gˣ ≡ h`) is considered hard.

```python
def order(a, n):
    k, x = 1, a % n
    while x != 1:
        x = x * a % n
        k += 1
    return k

print([g for g in range(1, 11) if math.gcd(g, 11) == 1 and order(g, 11) == 10])
```

```text
[2, 6, 7, 8]
```

## Gotchas

### 1. Floating-point division loses precision

```python
import math
print(10**20 / 3, 10**20 // 3, int(10**20 / 3) == 10**20 // 3)
k = 10**8 + 7
n = k * k - 1
print(int(n ** 0.5), math.isqrt(n))
```

```text
3.333333333333333e+19 33333333333333333333 False
100000007 100000006
```

A `float` has a 53-bit mantissa; large integers lose their low digits. For integers use `//` and `math.isqrt`.

### 2. A negative exponent in `pow` without a modulus

```python
print(pow(2, -1, 5), 2 ** -1)
```

```text
3 0.5
```

With a modulus you get the inverse element; without it, a floating-point number.

### 3. `%` and `math.fmod` treat negatives differently

```python
print(-7 % 3, math.fmod(-7, 3))
```

```text
2 -1.0
```

`%` returns a remainder with the sign of the divisor, `math.fmod` with the sign of the dividend (as in C) and always a `float`.

### 4. `math.gcd(0, 0)` is 0

```python
print(math.gcd(0, 5), math.gcd(0, 0))
```

```text
5 0
```

Formally the GCD of two zeros is undefined; Python returns 0. This matters for functions such as "reduce a fraction".

### 5. A composite number passes the Fermat test

The number 561 (a Carmichael number) gives `a⁵⁶⁰ ≡ 1 (mod 561)` for all coprime bases, although `561 = 3·11·17`. You cannot check primality with Fermat's little theorem alone; you need Miller–Rabin.

### 6. Textbook RSA

If the message `m ≥ n`, decryption returns `m mod n`:

```python
p, q, e = 11, 13, 7
n, ph = p * q, (p - 1) * (q - 1)
d = pow(e, -1, ph)
print(n, ph, d, pow(pow(150, e, n), d, n))
```

```text
143 120 103 7
```

`150 mod 143 = 7`. Moreover, deterministic textbook RSA lets you compare ciphertexts and guess messages; real schemes add random padding.

## Trade-offs and alternatives

- Miller–Rabin versus the deterministic AKS: AKS is provably polynomial, but much slower in practice.
- RSA versus elliptic curves: the same security levels are reached with keys several times shorter.
- Factoring: simple trial division is fine up to ~10¹², beyond that — Pollard's `ρ`, the quadratic sieve, the number field sieve.
- The post-quantum era: Shor's algorithm breaks both RSA and the discrete logarithm — see [post-quantum cryptography](../../../cryptography/modules/12-post-quantum/overview.en.md).

## Interview questions

<details><summary>1. How do you find the GCD of two numbers and how many steps does it take?</summary>

With Euclid's algorithm, `O(log min(a, b))` steps.
</details>

<details><summary>2. When does a modular inverse modulo `m` exist?</summary>

When `GCD(a, m) = 1`. It is found with the extended Euclidean algorithm or `pow(a, -1, m)`.
</details>

<details><summary>3. Why is `pow(a, n, m)` faster than `a ** n % m`?</summary>

It squares and takes the remainder at every step, so the numbers do not grow and there are `O(log n)` multiplications. The expression `a ** n % m` first builds a giant number.
</details>

<details><summary>4. State Fermat's little theorem and its conditions.</summary>

If `p` is prime and `p ∤ a`, then `aᵖ⁻¹ ≡ 1 (mod p)`. For a composite modulus you need Euler's theorem with `φ(n)` and the condition `GCD(a, n) = 1`.
</details>

<details><summary>5. How does RSA work and what does its security rest on?</summary>

`n = pq`, `e·d ≡ 1 (mod φ(n))`; encryption `mᵉ mod n`, decryption `cᵈ mod n`. Correctness is Euler's theorem; security is the difficulty of factoring `n` without knowing `p` and `q`.
</details>

<details><summary>6. Trick: does the number 561 pass the Fermat test, and why?</summary>

Yes, for all coprime bases: it is a Carmichael number. Miller–Rabin identifies it as composite.
</details>

<details><summary>7. What does the Chinese remainder theorem do and when is it inapplicable?</summary>

It reconstructs a number from remainders under pairwise coprime moduli. If the moduli share a divisor, a solution may not exist or may not be unique.
</details>

<details><summary>8. How many solutions does `14x ≡ 30 (mod 100)` have?</summary>

`GCD(14, 100) = 2`, `2 | 30`, so there are two solutions: 45 and 95.
</details>

<details><summary>9. Trick: what is `-17 % 5` in Python and in C?</summary>

In Python — 3, in C (and Java) — −2. Python rounds the quotient down.
</details>

<details><summary>10. How do you test whether a number around 10²⁰ is prime?</summary>

Trial division up to `√n` (10¹⁰) is too slow; use Miller–Rabin with several bases.
</details>

<details><summary>11. Why does the sieve of Eratosthenes start crossing out at `p²`?</summary>

The smaller multiples `p·k` with `k < p` have already been crossed out by smaller primes.
</details>

<details><summary>12. Trick: why must `int(n ** 0.5)` not be used for large `n`?</summary>

A `float` does not hold all the digits of a large integer. For an exact integer root there is `math.isqrt`.
</details>

## Cheat sheet

- `GCD` — Euclid; the inverse is `pow(a, -1, m)` when `GCD = 1`.
- Fermat: `aᵖ⁻¹ ≡ 1`; Euler: `a^φ(n) ≡ 1`; CRT — for pairwise coprime moduli.
- Primality of large numbers is tested with Miller–Rabin, not Fermat.
- In Python `%` is non-negative for `m > 0`; integers do not overflow — be careful only with `float`.

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [Cryptography: asymmetric encryption](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md), [key exchange](../../../cryptography/modules/07-key-exchange/overview.en.md), [post-quantum cryptography](../../../cryptography/modules/12-post-quantum/overview.en.md); next: [06 · Finite automata](../06-finite-automata/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Miller–Rabin primality test](https://en.wikipedia.org/wiki/Miller%E2%80%93Rabin_primality_test), [Carmichael number](https://en.wikipedia.org/wiki/Carmichael_number), [Primitive root modulo n](https://en.wikipedia.org/wiki/Primitive_root_modulo_n), [Wilson's theorem](https://en.wikipedia.org/wiki/Wilson%27s_theorem), [Lamé's theorem](https://en.wikipedia.org/wiki/Euclidean_algorithm#Algorithmic_efficiency)
- [Python: `math`](https://docs.python.org/3/library/math.html), [`pow`](https://docs.python.org/3/library/functions.html#pow)
