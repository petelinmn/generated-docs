---
title: "Number theory: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 05-number-theory
part: 2
tags: [extended-euclid, modular-inverse, chinese-remainder-theorem, euler-totient, fermat-little-theorem, rsa]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Number theory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

Examples were run on Python 3.15.

## The extended Euclidean algorithm

Bézout's identity: for any `a`, `b` there are integers `x`, `y` with `a·x + b·y = GCD(a, b)`. The extended algorithm finds them by walking back through Euclid's steps:

```python
import math

def egcd(a, b):
    if b == 0:
        return a, 1, 0
    g, x, y = egcd(b, a % b)
    return g, y, x - (a // b) * y

print(egcd(240, 46), 240 * (-9) + 46 * 47)
```

```text
(2, -9, 47) 2
```

## The modular inverse

`x` is the inverse of `a` modulo `m` (`a·x ≡ 1`) if `a·x + m·y = 1`. So an inverse exists if and only if `GCD(a, m) = 1`, and `x` is the coefficient from the extended algorithm. Since Python 3.8 it is computed by `pow(a, -1, m)`:

```python
print(pow(7, -1, 26), (7 * pow(7, -1, 26)) % 26)
try:
    pow(6, -1, 9)
except ValueError as e:
    print("ValueError:", e)
```

```text
15 1
ValueError: base is not invertible for the given modulus
```

`7·15 = 105 = 4·26 + 1`. For `6` modulo `9` there is no inverse: `GCD(6, 9) = 3`.

## Linear congruences

The equation `a·x ≡ b (mod m)`: let `g = GCD(a, m)`. There is no solution if `g ∤ b`; otherwise there are exactly `g` solutions modulo `m`. Divide everything by `g` and multiply by the inverse:

```python
def solve_lin(a, b, m):
    g = math.gcd(a, m)
    if b % g:
        return []
    a2, b2, m2 = a // g, b // g, m // g
    x0 = (b2 * pow(a2, -1, m2)) % m2
    return [x0 + k * m2 for k in range(g)]

print(solve_lin(14, 30, 100), solve_lin(4, 3, 8))
print([x for x in range(100) if 14 * x % 100 == 30])
```

```text
[45, 95] []
[45, 95]
```

Brute force confirms it: `14·45 = 630` and `14·95 = 1330` both end in 30. And `4x ≡ 3 (mod 8)` has no solutions: the left side is even, the right side odd.

## The Chinese remainder theorem

If the moduli `m₁, …, mₖ` are pairwise coprime, the system `x ≡ rᵢ (mod mᵢ)` has a unique solution modulo `M = m₁·…·mₖ`. Build it as the sum of `rᵢ·Mᵢ·(Mᵢ⁻¹ mod mᵢ)`, where `Mᵢ = M/mᵢ`:

```python
def crt(rs, ms):
    M = math.prod(ms)
    x = 0
    for r, m in zip(rs, ms):
        Mi = M // m
        x += r * Mi * pow(Mi, -1, m)
    return x % M, M

print(crt([2, 3, 2], [3, 5, 7]))
```

```text
(23, 105)
```

This is Sunzi's famous problem: the number that leaves remainder 2 on division by 3, 3 by 5 and 2 by 7 is 23. In practice CRT speeds up RSA: the computations run modulo `p` and `q` separately.

## Euler's totient function

`φ(n)` is the count of numbers from 1 to `n` that are coprime to `n`. For a prime `p`: `φ(p) = p − 1`. For `n = p^k`: `φ = p^k − p^(k−1)`. It is multiplicative: `φ(ab) = φ(a)·φ(b)` when `GCD(a, b) = 1`.

```python
def phi(n):
    return sum(1 for k in range(1, n + 1) if math.gcd(k, n) == 1)

print([phi(n) for n in (1, 7, 12, 15, 36)])
```

```text
[1, 6, 4, 8, 12]
```

Check: `φ(12) = φ(4)·φ(3) = 2·2 = 4`, `φ(15) = 2·4 = 8`, `φ(36) = φ(4)·φ(9) = 2·6 = 12`.

## Fermat's little theorem and Euler's theorem

**Fermat:** if `p` is prime and `p ∤ a`, then `aᵖ⁻¹ ≡ 1 (mod p)`. **Euler** generalizes it: if `GCD(a, n) = 1`, then `a^φ(n) ≡ 1 (mod n)`.

```python
p = 101
print(all(pow(a, p - 1, p) == 1 for a in range(1, p)))
print(all(pow(a, phi(36), 36) == 1 for a in range(1, 36) if math.gcd(a, 36) == 1))
```

```text
True
True
```

Consequence: `a⁻¹ ≡ a^(p−2) (mod p)` for prime `p`, and exponents can be reduced modulo `p − 1` (or `φ(n)`).

## RSA in miniature

Choose primes `p`, `q`, `n = p·q`, `φ = (p−1)(q−1)`, a public exponent `e` with `GCD(e, φ) = 1` and a private `d = e⁻¹ mod φ`. Encryption is `c = mᵉ mod n`, decryption is `cᵈ mod n`. Correctness follows from Euler's theorem: `eᵈ ≡ 1 (mod φ)`.

```python
p, q = 61, 53
n = p * q
ph = (p - 1) * (q - 1)
e = 17
d = pow(e, -1, ph)
msg = 65
c = pow(msg, e, n)
print(n, ph, d, c, pow(c, d, n))
```

```text
3233 3120 2753 2790 65
```

> **Important:** this is a teaching model. Real RSA uses primes of 1024+ bits, padding (OAEP/PSS) and vetted libraries — see [asymmetric encryption](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md). "Textbook" RSA is insecure.

## Common mistakes

- ❌ Looking for an inverse without checking `GCD(a, m) = 1` → ✅ otherwise `ValueError`.
- ❌ Applying CRT with moduli that share divisors → ✅ pairwise coprimality is required.
- ❌ Applying Fermat's little theorem to a composite modulus → ✅ for composites use Euler's theorem (and it works only when `GCD(a, n) = 1`).
- ❌ Encrypting with textbook RSA a message that is greater than or equal to `n` → ✅ the message must be smaller than the modulus.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Cryptography: asymmetric encryption](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md), [digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md), [key exchange](../../../cryptography/modules/07-key-exchange/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: built-in `pow` (modular inverse, version 3.8+)](https://docs.python.org/3/library/functions.html#pow), [`math.prod`](https://docs.python.org/3/library/math.html#math.prod)
- [Wikipedia: Chinese remainder theorem](https://en.wikipedia.org/wiki/Chinese_remainder_theorem), [Euler's totient function](https://en.wikipedia.org/wiki/Euler%27s_totient_function), [RSA (cryptosystem)](https://en.wikipedia.org/wiki/RSA_cryptosystem)
