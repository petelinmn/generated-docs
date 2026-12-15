---
title: "Exercises: passwords and multi-factor authentication"
lang: en
track: identity
kind: module
doc: exercises
slug: 02-passwords-and-mfa
part: 1
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
status: draft
updated: 2026-12-15
---

# Exercises: passwords and multi-factor authentication

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Policy check

Run `check` for `Summer2026!` with and without MFA. What do you get and how does it agree with the NIST policy?

<details><summary>Hint</summary>

The string is 11 characters long.

</details>

<details><summary>Solution</summary>

Without MFA: `shorter than 15`; with MFA: `ok` (11 ≥ 8) unless it is on the blocklist. It would be good to add `summer2026!` to the blocklist: complexity does not make a password strong.

</details>

## 2. Your own TOTP

Implement `totp` and make sure that for the secret `12345678901234567890` at 1111111109 s with 8 digits you get `07081804`.

<details><summary>Hint</summary>

Use `hotp` with `counter = time // 30`.

</details>

<details><summary>Solution</summary>

```python
print(totp(b"12345678901234567890", 1111111109, digits=8))
```

Result: `07081804` (an RFC 6238 vector, confirmed in C# too).

</details>

## 3. The verification window

For the code issued at moment 1000000 decide whether it is accepted at moments 1000029, 1000060 and 1000090 with `window=1`.

<details><summary>Hint</summary>

Steps: `1000000 // 30 = 33333`.

</details>

<details><summary>Solution</summary>

The issue step is 33333. Moment 1000029 is step 33334 (neighbouring): accepted; 1000060 is step 33335 (two steps away): rejected; 1000090 is step 33336: rejected (verified for 1000090).

</details>

## 4. Recovery codes

How many bits does a code of 13 characters from a 31-character alphabet have? Are 10 characters enough?

<details><summary>Hint</summary>

`length · log2(31)`.

</details>

<details><summary>Solution</summary>

13 · log2 31 ≈ 64.4 bits; 10 characters is about 49.5 bits. 13 characters are needed for 64 bits; with limited attempts 10 characters also hinder brute force, but the margin is smaller.

</details>
