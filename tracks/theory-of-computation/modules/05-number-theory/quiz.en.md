---
title: "Quiz: number theory"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 05-number-theory
part: 2
tags: [number-theory, gcd, modular-arithmetic, chinese-remainder-theorem, rsa, miller-rabin]
status: draft
updated: 2026-12-09
---

# Quiz: number theory

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The marks: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is `-17 % 5` in Python?

- A) −2
- B) 2
- C) 3
- D) −3

<details><summary>Answer</summary>

**C.** `-17 = (-4)·5 + 3`: the remainder is always in `[0, 5)`. The value −2 is what C or Java gives.
→ [Basic theory](basics.en.md#divisibility-and-division-with-remainder)

</details>

## 2. 🟢 How many steps does Euclid's algorithm take in the worst case for `a, b ≤ n`?

- A) `O(n)`
- B) `O(√n)`
- C) `O(log n)`
- D) `O(1)`

<details><summary>Answer</summary>

**C.** The remainder at least halves every two steps.
→ [Basic theory](basics.en.md#gcd-and-euclids-algorithm)

</details>

## 3. 🟢 Up to which number is it enough to try divisors when testing `n` for primality?

- A) `n / 2`
- B) `√n`
- C) `log n`
- D) `n − 1`

<details><summary>Answer</summary>

**B.** If there is a divisor greater than `√n`, its partner is smaller than `√n`.
→ [Basic theory](basics.en.md#primes)

</details>

## 4. 🟢 What does `pow(3, 200, 13)` compute?

- A) `3²⁰⁰` in full
- B) `3²⁰⁰ mod 13` without building a giant number
- C) The inverse of 3 modulo 13
- D) A GCD

<details><summary>Answer</summary>

**B.** The result is 9. The inverse is obtained with exponent `-1`.
→ [Basic theory](basics.en.md#congruences)

</details>

## 5. 🟢 Is the number 1 prime?

- A) Yes
- B) No: a prime is greater than 1
- C) Only in binary
- D) Depends on the context

<details><summary>Answer</summary>

**B.** Otherwise the uniqueness of prime factorization would break.
→ [Basic theory](basics.en.md#primes)

</details>

## 6. 🟡 Under what condition does `a⁻¹ mod m` exist?

- A) `a` is prime
- B) `m` is prime
- C) `GCD(a, m) = 1`
- D) `a < m`

<details><summary>Answer</summary>

**C.** Primality of `m` is sufficient but not necessary: `7` modulo `26` has an inverse (15).
→ [Advanced theory](advanced.en.md#the-modular-inverse)

</details>

## 7. 🟡 How many solutions does `4x ≡ 3 (mod 8)` have?

- A) 4
- B) 1
- C) 2
- D) None

<details><summary>Answer</summary>

**D.** `GCD(4, 8) = 4` does not divide 3.
→ [Advanced theory](advanced.en.md#linear-congruences)

</details>

## 8. 🟡 What is the smallest `x ≥ 0` with `x ≡ 2 (mod 3)`, `x ≡ 3 (mod 5)`, `x ≡ 2 (mod 7)`?

- A) 8
- B) 23
- C) 52
- D) 105

<details><summary>Answer</summary>

**B.** The Chinese remainder theorem: the solution is unique modulo 105 and equals 23.
→ [Advanced theory](advanced.en.md#the-chinese-remainder-theorem)

</details>

## 9. 🟡 What is `φ(15)`?

- A) 15
- B) 14
- C) 8
- D) 4

<details><summary>Answer</summary>

**C.** `φ(3)·φ(5) = 2·4 = 8` (the numbers 1, 2, 4, 7, 8, 11, 13, 14).
→ [Advanced theory](advanced.en.md#eulers-totient-function)

</details>

## 10. 🟡 Why does RSA decryption return the message?

- A) Because `e = d`
- B) From Euler's theorem: `e·d ≡ 1 (mod φ(n))`, so `m^(ed) ≡ m (mod n)`
- C) Thanks to a secret Euclidean algorithm
- D) Only if `m` is prime

<details><summary>Answer</summary>

**B.** The condition `GCD(m, n) = 1` is used in the teaching derivation; the general case is proved separately (CRT).
→ [Advanced theory](advanced.en.md#rsa-in-miniature)

</details>

## 11. 🔴 Why is the number 561 important for primality testing?

- A) It is the smallest Mersenne prime
- B) It is a Carmichael number: composite, yet it passes the Fermat test for all coprime bases
- C) It is the first number for which Fermat's theorem fails
- D) It is the order of a group

<details><summary>Answer</summary>

**B.** `561 = 3·11·17`. The Miller–Rabin test recognizes it as composite.
→ [Expert theory](expert.en.md#internals)

</details>

## 12. 🔴 What does `int(n ** 0.5)` give for `n = (10⁸+7)² − 1`?

- A) The exact integer root
- B) An overestimate, 100000007: `float` loses precision, the correct `math.isqrt(n)` is 100000006
- C) `ZeroDivisionError`
- D) `OverflowError`

<details><summary>Answer</summary>

**B.** Python integers are exact, while `float` keeps only a 53-bit mantissa.
→ [Expert theory](expert.en.md#1-floating-point-division-loses-precision)

</details>
