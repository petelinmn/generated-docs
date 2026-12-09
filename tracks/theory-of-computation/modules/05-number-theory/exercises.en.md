---
title: "Exercises: number theory"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 05-number-theory
part: 1
tags: [number-theory, gcd, sieve, modular-inverse, chinese-remainder-theorem, rsa]
status: draft
updated: 2026-12-09
---

# Exercises: number theory

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Setup:

```python
import math
```

## 1. Two buses

Buses leave the depot every 12 and 18 minutes and depart together at 8:00. After how many minutes will they meet again?

<details><summary>Hint</summary>

This is the least common multiple. See [GCD and Euclid's algorithm](basics.en.md#gcd-and-euclids-algorithm).
</details>

<details><summary>Solution</summary>

```python
print(math.lcm(12, 18))
```

```text
36
```
</details>

## 2. Primes up to 1000 and Goldbach's conjecture

How many primes are at most 1000? Check that every even number from 4 to 100 is a sum of two primes.

<details><summary>Hint</summary>

The sieve of Eratosthenes returns a list of flags; for the sum check, try the first summand `p ≤ n/2`. See [primes](basics.en.md#primes).
</details>

<details><summary>Solution</summary>

```python
def sieve(n):
    s = [True] * (n + 1)
    s[0:2] = [False, False]
    for i in range(2, math.isqrt(n) + 1):
        if s[i]:
            for j in range(i * i, n + 1, i):
                s[j] = False
    return s

print(sum(sieve(1000)))
S = sieve(100)
print(all(any(S[p] and S[n - p] for p in range(2, n // 2 + 1)) for n in range(4, 101, 2)))
```

```text
168
True
```

Goldbach's conjecture for all even numbers is unproved; the check up to 100 is only an example.
</details>

## 3. A linear congruence

Solve `7x ≡ 3 (mod 26)`.

<details><summary>Hint</summary>

`GCD(7, 26) = 1`, so the inverse exists: `x ≡ 3·7⁻¹`. See [the modular inverse](advanced.en.md#the-modular-inverse).
</details>

<details><summary>Solution</summary>

```python
x = pow(7, -1, 26) * 3 % 26
print(x, 7 * x % 26)
```

```text
19 3
```
</details>

## 4. The Chinese remainder theorem

Find the smallest `x ≥ 0` with `x ≡ 1 (mod 4)`, `x ≡ 2 (mod 5)`, `x ≡ 3 (mod 7)`.

<details><summary>Hint</summary>

The moduli are pairwise coprime, `M = 140`. See [the Chinese remainder theorem](advanced.en.md#the-chinese-remainder-theorem).
</details>

<details><summary>Solution</summary>

```python
def crt(rs, ms):
    M = math.prod(ms)
    x = 0
    for r, m in zip(rs, ms):
        Mi = M // m
        x += r * Mi * pow(Mi, -1, m)
    return x % M, M

x, M = crt([1, 2, 3], [4, 5, 7])
print(x, M, x % 4, x % 5, x % 7)
```

```text
17 140 1 2 3
```
</details>

## 5. A teaching RSA

Take `p = 11`, `q = 13`, `e = 7`. Find `n`, `φ(n)`, `d`; encrypt and decrypt the message 42. What happens to the message 150?

<details><summary>Hint</summary>

`d = e⁻¹ mod φ(n)`. The message must be smaller than `n`. See [RSA in miniature](advanced.en.md#rsa-in-miniature).
</details>

<details><summary>Solution</summary>

```python
p, q, e = 11, 13, 7
n, ph = p * q, (p - 1) * (q - 1)
d = pow(e, -1, ph)
print(n, ph, d)
c = pow(42, e, n)
print(c, pow(c, d, n))
print(pow(pow(150, e, n), d, n))
```

```text
143 120 103
81 42
7
```

The message 150 ≥ `n = 143`, so decryption gives `150 mod 143 = 7`.
</details>
