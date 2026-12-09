---
title: "Number theory"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 05-number-theory
part: 2
levels: [1, 2, 3, 4]
tags: [number-theory, gcd, euclidean-algorithm, modular-arithmetic, prime-numbers, chinese-remainder-theorem, rsa, fermat-little-theorem]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Number theory

🌐 [Русский](overview.ru.md) · **English**

## In short

Number theory studies the integers: divisibility, primes, remainders. It used to be "pure" mathematics, and today hashing, pseudorandom number generators, error correction and all public-key cryptography — RSA, Diffie–Hellman, elliptic curves — stand on it.

## Key ideas

- Division with remainder: `a = q·b + r`, `0 ≤ r < |b|`. In Python `//` and `%` round down, so `−17 % 5` is 3, not −2.
- The greatest common divisor (GCD) is found by Euclid's algorithm in `O(log n)` steps; the extended algorithm also gives Bézout coefficients `a·x + b·y = GCD`.
- Every number greater than 1 factors uniquely into primes (the fundamental theorem of arithmetic).
- Congruences modulo `m`, `a ≡ b (mod m)`, agree with addition and multiplication, so long computations can be done modulo `m`; `pow(a, n, m)` exponentiates quickly.
- The modular inverse `a⁻¹` exists if and only if `GCD(a, m) = 1`.
- The Chinese remainder theorem assembles a number from its remainders modulo coprime moduli.
- Fermat's little theorem (`aᵖ⁻¹ ≡ 1 mod p`) and Euler's theorem underlie primality tests and RSA.

## Minimal example

```python
import math
print(divmod(-17, 5), math.gcd(48, 18), pow(7, -1, 26), pow(2, 100, 7))
```

```text
(-4, 3) 6 15 2
```

## When to use it and when not to

- ✅ You work with very large numbers modulo something, look for inverses, build hashes and keys.
- ✅ You prove properties of divisibility and periodicity.
- ❌ Your own RSA and other schemes — for learning only: real cryptography needs padding, side-channel defenses and vetted libraries (see the [asymmetric encryption module](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md)).
- ❌ These methods do not apply to floating-point numbers: all operations are integer.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | division with remainder, GCD and Euclid's algorithm, primes and the sieve, congruences |
| [2. Advanced](advanced.en.md) | extended Euclid, inverses, linear congruences, the Chinese remainder theorem, Euler's totient, Fermat's little theorem, RSA in miniature |
| [3. Expert](expert.en.md) | reference, the Miller–Rabin test, Carmichael numbers, primitive roots, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 05 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 05 level 6` |

## Related materials

- Prerequisites: [04 · Graph theory](../04-graph-theory/overview.en.md) (optional), [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md) (induction). Next: [06 · Finite automata](../06-finite-automata/overview.en.md).
- Applications: [cryptography: asymmetric encryption](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md), [digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md), [key exchange](../../../cryptography/modules/07-key-exchange/overview.en.md).
