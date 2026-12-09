---
title: "Exercises: post-quantum cryptography"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: post-quantum cryptography

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Is it time to start

**Task:** implement Mosca's rule: there is a risk if secrecy lifetime plus migration time exceeds the time until a quantum computer.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

One comparison.

</details>

<details><summary>Solution</summary>

```python
def at_risk(data_lifetime_years, migration_years, years_until_quantum):
    return data_lifetime_years + migration_years > years_until_quantum

print(at_risk(25, 5, 15), at_risk(1, 3, 15))
```

```text
True False
```

The time until a quantum computer is unknown: this is risk assessment, not a forecast.

</details>

## 2. 🟡 Inventory and priorities

**Task:** pick the vulnerable systems and sort by priority.

**Expected result:**

```text
['backup', 'jwt']
```

<details><summary>Hint</summary>

A set of vulnerable algorithms.

</details>

<details><summary>Solution</summary>

```python
VULNERABLE = {"RSA", "ECDSA", "ECDH", "Ed25519", "X25519", "DH"}

inventory = [("api-tls", "X25519MLKEM768"), ("backup", "RSA"), ("disk", "AES-256"), ("jwt", "ECDSA")]
priority = {"backup": 1, "jwt": 2}

todo = sorted((name for name, algorithm in inventory if algorithm in VULNERABLE), key=priority.get)
print(todo)
```

```text
['backup', 'jwt']
```

A real inventory covers libraries, protocols, certificates and vendors.

</details>

## 3. 🔴 A dual signature

**Task:** accept a document only if both signatures are valid.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Any verification error means refusal.

</details>

<details><summary>Solution</summary>

```python
from cryptography.hazmat.primitives.asymmetric import ed25519, mldsa
from cryptography.exceptions import InvalidSignature

classic, post = ed25519.Ed25519PrivateKey.generate(), mldsa.MLDSA65PrivateKey.generate()

def sign(data):
    return classic.sign(data), post.sign(data)

def verify(data, signatures):
    try:
        classic.public_key().verify(signatures[0], data)
        post.public_key().verify(signatures[1], data)
        return True
    except InvalidSignature:
        return False

good = sign(b"release")
print(verify(b"release", good), verify(b"release", (good[0], post.sign(b"other"))))
```

```text
True False
```

This is a teaching scheme. Standard composite signatures additionally bind the parts so that one cannot be detached and used on its own.

</details>
