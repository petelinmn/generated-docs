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
updated: 2026-12-24
---

# Number theory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md) · **Time:** ~3 h

## What this module is about

[Module 01](../01-logic-and-proofs/basics.en.md) gave the language of proofs, [module 03](../03-combinatorics-and-probability/basics.en.md) the counting of variants. Here integers are studied: divisibility, remainders and prime numbers. Hash tables, checksums and cryptography stand on them. By the end of the module the reader can:

- use division with remainder and understand how it differs between languages;
- compute the GCD with Euclid's algorithm and factor numbers into primes;
- compute modulo and exponentiate quickly;
- understand when a number has an inverse modulo.

## The model: numbers on a circle

**Divisibility**: `b | a` if `a = b·k` for an integer `k`. The **remainder** is what is left after division, and it defines the “position on a circle”: a clock modulo 12, days of the week modulo 7, an index in a ring buffer modulo its size. The analogy is a clock hand: 13 hours after 5 it shows 6 because `(5 + 13) mod 12 = 6`. A **congruence** `a ≡ b (mod m)` means `a` and `b` have the same remainder; such numbers are indistinguishable in the “ring of residues modulo `m`”, where one can add and multiply, taking the remainder at any step. **Prime numbers** (divisible only by 1 and themselves) are the “atoms” from which all numbers are built by multiplication; the **GCD** (greatest common divisor) finds the common part of two numbers. These two tools — remainders and primes — are the basis of modern cryptography.

```mermaid
flowchart LR
  N["integers"] --> D["division with remainder<br/>a = q·b + r"]
  D --> G["GCD and Euclid's algorithm"]
  D --> M["modular arithmetic<br/>ring of residues"]
  N --> P["primes<br/>and factorisation"]
  M --> C["hashes, check digits,<br/>cryptography"]
  P --> C
```

## Preparation

Python 3.8 or newer is needed (`pow(a, -1, m)` appeared in 3.8); the example runs with `python app.py` and needs no libraries. The times in the `pow` line depend on the machine, so only a comparison is printed.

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

## A scenario: a ring buffer, a check digit and a key exchange

Remainders in five practical roles. A ring log of 5 records overwrites old ones by the index `event % 5`. The ISBN-10 check digit verifies input with the sum `Σ (10 − i)·digit` modulo 11. Fast modular exponentiation is compared with building the huge number. A toy key exchange (the Diffie–Hellman idea) gives two parties a shared secret without sending it. The last experiment shows why division modulo is not always possible.

`app.py`:

```python
import math
import time

# 1. A ring buffer: the index wraps around with the remainder
size, log = 5, [None] * 5
for event in range(1, 9):
    log[event % size] = event
print("ring buffer after 8 writes:", log)

# 2. A check digit (ISBN-10): the weighted sum must be divisible by 11
def isbn10_valid(code):
    total = sum((10 - i) * (10 if c == "X" else int(c)) for i, c in enumerate(code))
    return total % 11 == 0

print("valid:", isbn10_valid("0306406152"), "| one digit changed:", isbn10_valid("0306406153"),
      "| two digits swapped:", isbn10_valid("0036406152"))

# 3. Fast modular exponentiation versus building the huge number
a, n, m = 7, 200_000, 1_000_000_007
start = time.perf_counter(); slow = (a ** n) % m; t_slow = time.perf_counter() - start
start = time.perf_counter(); fast = pow(a, n, m);  t_fast = time.perf_counter() - start
print("same result:", slow == fast, "| pow(a, n, m) is at least 100x faster:", t_slow > 100 * t_fast)

# 4. A toy key exchange: two sides agree on a secret without sending it
p, g = 23, 5                       # public: prime modulus and base
alice_secret, bob_secret = 6, 15   # private numbers
A = pow(g, alice_secret, p)        # sent by Alice
B = pow(g, bob_secret, p)          # sent by Bob
print("public:", A, B, "| shared:", pow(B, alice_secret, p), pow(A, bob_secret, p))

# 5. Why division needs an inverse: 6 * x = 1 (mod 9) has no solution, mod 7 it does
print("inverse of 6 mod 9:", [x for x in range(9) if 6 * x % 9 == 1],
      "| mod 7:", pow(6, -1, 7), "| gcd(6, 9) =", math.gcd(6, 9))
```

```text
ring buffer after 8 writes: [5, 6, 7, 8, 4]
valid: True | one digit changed: False | two digits swapped: False
same result: True | pow(a, n, m) is at least 100x faster: True
public: 8 19 | shared: 2 2
inverse of 6 mod 9: [] | mod 7: 6 | gcd(6, 9) = 3
```

### Walkthrough

- After 8 writes into a buffer of 5 cells the events `[5, 6, 7, 8, 4]` remain: events 5–8 overwrote cells 0–3 because `5 % 5 = 0`, `6 % 5 = 1`, and so on; event 4 survived. The remainder turns an infinite sequence into a ring.
- A correct ISBN passes the check (`True`). Changing one digit (`…153`) and swapping two adjacent digits (`0036…`) both give `False`: the primality of the modulus 11 and different position weights make it possible to find such input errors.
- `pow(a, n, m)` gives the same result as `(a ** n) % m` but hundreds of times faster: it takes the remainder at every step and never builds a number of almost 170 thousand digits (binary exponentiation takes about `log n` steps).
- Alice sends `A = 5⁶ mod 23 = 8`, Bob `B = 5¹⁵ mod 23 = 19`; each raises the received value to the power of their own secret and gets the shared `2`. Having overheard `8` and `19`, finding the secrets requires a discrete logarithm, which is a hard problem for a large prime modulus. The values 23 and 5 are far too small for real protection.
- The equation `6·x ≡ 1 (mod 9)` has no solutions because `gcd(6, 9) = 3`; modulo 7 the inverse `6⁻¹ = 6` exists (`6·6 = 36 = 5·7 + 1`). An inverse exists only if the number is coprime to the modulus.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a cyclic index (buffer, hash bucket) | the remainder | `if i == size: i = 0` in every place |
| input validation (ISBN, card number) | a check digit modulo | no validation at all |
| a big power modulo | `pow(a, n, m)` | `a ** n % m` |
| a shared secret over an open channel | a key exchange modulo a prime | sending the secret |
| a fraction modulo | the inverse element (if `gcd = 1`) | ordinary division `/` |
| is `n` prime (up to a billion) | trial division up to `√n` or a sieve | probabilistic tests — for big numbers |

Comparison with analogues: The remainder in [hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) picks a bucket; in [cryptography](../../../cryptography/modules/01-crypto-basics/overview.en.md) modular arithmetic gives RSA and key exchange, and strength rests on the hardness of factoring and of the discrete logarithm. Compare with ordinary numbers: integer types in [C#](../../../csharp/overview.en.md) and [Go](../../../golang/overview.en.md) overflow modulo `2ⁿ`, while Python integers are unbounded. The sign of the remainder also differs: in Python `-17 % 5 = 3`, in C, Java and JavaScript it is `-2`. For sums and products that do not fit a machine word, arithmetic modulo a big prime is used instead of floating-point numbers, which lose precision.

## Try it yourself

1. Change the log size to 3 and write the same 8 events. What remains in the log?
2. Change `p` in the key exchange to 29 (with the same `g` and secrets). Are the shared values still equal?
3. Find `pow(4, -1, 9)` and check the product. Why does an inverse exist here but not for 6 modulo 9?

<details>
<summary>Answers</summary>

1. The remainder modulo 3 gives `[6, 7, 8]`: cells 0, 1, 2 get the last records 6, 7, 8 (`6 % 3 = 0`, `7 % 3 = 1`, `8 % 3 = 2`). The last `size` events always remain; this is the behaviour of a ring log.
2. Yes: both sides get `g^(ab) mod p`, and the equality holds for any prime `p` because `(g^a)^b = (g^b)^a`. The specific number changes but both sides still arrive at one value.
3. `pow(4, -1, 9) = 7` because `4·7 = 28 = 3·9 + 1`. The inverse exists because `gcd(4, 9) = 1`; for 6, `gcd(6, 9) = 3` and the product `6·x` modulo 9 is always a multiple of 3, so equality with one is impossible.

</details>

## Summary

- Division with remainder `a = q·b + r` underlies indexes, hashes and cyclic structures; the sign of the remainder differs between languages.
- Euclid's algorithm finds the GCD in `O(log min(a, b))` steps; numbers with `gcd = 1` are coprime.
- Every number greater than 1 factors uniquely into primes; factoring big numbers is hard, which is the basis of RSA.
- Modular arithmetic lets the remainder be taken at any step; `pow(a, n, m)` computes a power quickly.
- An inverse modulo `m` exists only for numbers coprime to `m`.

**Next:** after arithmetic we can move to models of computation: how to describe a “program” formally and which languages it recognises is in [module 06](../06-finite-automata/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [04 · Graph theory](../04-graph-theory/overview.en.md).
- [Algorithms: hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) — a remainder as an index; [cryptography: basics](../../../cryptography/modules/01-crypto-basics/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science, chapters on number theory](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `math.gcd`, `math.lcm`, `math.isqrt`](https://docs.python.org/3/library/math.html), [built-in `pow`](https://docs.python.org/3/library/functions.html#pow), [`divmod`](https://docs.python.org/3/library/functions.html#divmod)
- [Wikipedia: Euclidean algorithm](https://en.wikipedia.org/wiki/Euclidean_algorithm), [Sieve of Eratosthenes](https://en.wikipedia.org/wiki/Sieve_of_Eratosthenes)
