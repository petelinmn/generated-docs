---
title: "Exercises: cryptography basics"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Exercises: cryptography basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Password generator

**Task:** generate a password of length 20 containing at least one letter and one digit.

**Expected result:**

```text
length 20, has letter, has digit
```

<details><summary>Hint</summary>

Generate again until the condition holds.

</details>

<details><summary>Solution</summary>

```python
import secrets
import string

def password(length=20):
    alphabet = string.ascii_letters + string.digits
    while True:
        result = "".join(secrets.choice(alphabet) for _ in range(length))
        if any(c.isalpha() for c in result) and any(c.isdigit() for c in result):
            return result

p = password()
print(len(p), any(c.isalpha() for c in p), any(c.isdigit() for c in p))
```

```text
20 True True
```

Regenerating keeps the distribution uniform among suitable passwords.

</details>

## 2. 🟡 Breaking single-byte XOR

**Task:** a message is encrypted by XOR with one byte. It is known to contain `the`. Recover the text.

**Expected result:**

```text
meet at the bridge
```

<details><summary>Hint</summary>

There are only 256 keys.

</details>

<details><summary>Solution</summary>

```python
ciphertext = bytes(b ^ 0x5A for b in b"meet at the bridge")

for key in range(256):
    plain = bytes(b ^ key for b in ciphertext)
    if b"the" in plain:
        print(plain.decode())
        break
```

```text
meet at the bridge
```

A key space of 256 options is searched instantly: security requires an enormous number of keys.

</details>

## 3. 🔴 Estimating brute force

**Task:** compute how many years it takes to try half of the keys at `10¹²` checks per second for 56 and 128 bits.

**Expected result:**

```text
56 bits: 0.0011 years
128 bits: 5.4e+18 years
```

<details><summary>Hint</summary>

On average `2^(n−1)` attempts are needed.

</details>

<details><summary>Solution</summary>

```python
for bits in (56, 128):
    years = 2 ** (bits - 1) / 10**12 / (365 * 24 * 3600)
    print(f"{bits} bits: {years:.2g} years")
```

```text
56 bits: 0.0011 years
128 bits: 5.4e+18 years
```

Each added bit doubles the work, so the difference between 56 and 128 bits is astronomical.

</details>
