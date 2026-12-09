---
title: "Number theory: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 05-number-theory
part: 2
tags: [divisibility, division-with-remainder, gcd, euclidean-algorithm, prime-numbers, sieve-of-eratosthenes, modular-arithmetic]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Number theory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md) · **Time:** ~3 h

All examples were run on Python 3.15 (3.12+ works).

## Why this matters

Remainders and divisibility are everywhere: an index in a hash table is a remainder of a division, a ring buffer, clocks and calendars, checksums. And primes and modular arithmetic are the foundation of cryptography.

## Divisibility and division with remainder

A number `b` divides `a` (written `b | a`) if `a = b·k` for an integer `k`. For any integers `a` and `b > 0` there are a unique quotient `q` and remainder `r` with `a = q·b + r`, `0 ≤ r < b`.

In Python `//` rounds down and `%` always has the sign of the divisor; this is exactly how division with remainder works in mathematics:

```python
print(divmod(17, 5), divmod(-17, 5), divmod(17, -5), -17 // 5, -17 % 5)
```

```text
(3, 2) (-4, 3) (-4, -3) -4 3
```

`-17 = (-4)·5 + 3`: the remainder is 3, as the definition requires. In C, Java and JavaScript `-17 % 5` gives −2, so be careful when carrying formulas between languages.

## GCD and Euclid's algorithm

The **greatest common divisor** `GCD(a, b)` is the largest number that divides both `a` and `b`. Numbers are **coprime** if `GCD = 1`. Euclid's algorithm relies on the equality `GCD(a, b) = GCD(b, a mod b)` and stops when the remainder is zero.

```python
import math

def euclid(a, b):
    steps = []
    while b:
        steps.append((a, b))
        a, b = b, a % b
    return a, steps

print(euclid(252, 105))
print(math.gcd(48, 18), math.gcd(0, 5), math.gcd(0, 0), math.lcm(4, 6))
```

```text
(21, [(252, 105), (105, 42), (42, 21)])
6 5 0 12
```

The number of steps is at most `O(log min(a, b))`: the remainder at least halves every two steps. The least common multiple is `LCM(a, b) = a·b / GCD(a, b)`; the standard library has `math.gcd` and `math.lcm`.

## Primes

A **prime number** is divisible only by 1 and itself (and is greater than 1). Other numbers are composite. **The fundamental theorem of arithmetic:** every number greater than 1 factors into primes uniquely, up to order.

```python
def factor(n):
    f = {}
    d = 2
    while d * d <= n:
        while n % d == 0:
            f[d] = f.get(d, 0) + 1
            n //= d
        d += 1
    if n > 1:
        f[n] = f.get(n, 0) + 1
    return f

print(factor(360), factor(97), factor(2**10 * 3**4))
```

```text
{2: 3, 3: 2, 5: 1} {97: 1} {2: 10, 3: 4}
```

It is enough to try divisors up to `√n`: if `n` has a divisor greater than `√n`, it also has a smaller one. For large numbers this is too slow — factoring is considered a hard problem, and RSA rests on that.

The **sieve of Eratosthenes** finds all primes up to `n` in `O(n log log n)`: cross out the multiples of each prime found, starting from its square.

```python
def sieve(n):
    s = [True] * (n + 1)
    s[0:2] = [False, False]
    for i in range(2, math.isqrt(n) + 1):
        if s[i]:
            for j in range(i * i, n + 1, i):
                s[j] = False
    return [i for i, v in enumerate(s) if v]

print(sieve(50))
```

```text
[2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47]
```

There are infinitely many primes (Euclid): take the product of all known primes and add 1, and you get a number divisible by none of them.

## Congruences

`a ≡ b (mod m)` means `m | (a − b)`, that is, `a` and `b` leave the same remainder when divided by `m`. Congruences can be added, subtracted and multiplied, and you may take the remainder at any step:

```python
a, b, m = 123456789, 987654321, 97
print((a + b) % m == ((a % m) + (b % m)) % m, (a * b) % m == ((a % m) * (b % m)) % m)
print(pow(2, 10, 1000), pow(3, 200, 13), (2**100) % 7, pow(2, 100, 7))
```

```text
True True
24 9 2 2
```

The built-in `pow(a, n, m)` exponentiates modulo `m` quickly, without building a giant number: the powers stay below `m`. You cannot divide "normally" modulo something — you need an inverse element (see the [advanced level](advanced.en.md)).

**The divisibility test for 9** is a consequence of `10 ≡ 1 (mod 9)`: a number is congruent to the sum of its digits.

```python
print(123456789 % 9, sum(map(int, "123456789")) % 9)
```

```text
0 0
```

## Common beginner mistakes

- ❌ Assuming `%` in Python works as in C → ✅ the remainder has the sign of the divisor; the result is always in `[0, m)` for `m > 0`.
- ❌ Trying divisors up to `n` → ✅ up to `√n` is enough (`math.isqrt`).
- ❌ Computing `a ** n % m` for large `n` → ✅ `pow(a, n, m)`.
- ❌ Dividing modulo something with a plain `/` → ✅ multiply by the inverse element.
- ❌ Treating 1 as prime → ✅ a prime is greater than 1.

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [04 · Graph theory](../04-graph-theory/overview.en.md).
- [Algorithms: hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) — a remainder as an index; [cryptography: basics](../../../cryptography/modules/01-crypto-basics/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science, chapters on number theory](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `math.gcd`, `math.lcm`, `math.isqrt`](https://docs.python.org/3/library/math.html), [built-in `pow`](https://docs.python.org/3/library/functions.html#pow), [`divmod`](https://docs.python.org/3/library/functions.html#divmod)
- [Wikipedia: Euclidean algorithm](https://en.wikipedia.org/wiki/Euclidean_algorithm), [Sieve of Eratosthenes](https://en.wikipedia.org/wiki/Sieve_of_Eratosthenes)
