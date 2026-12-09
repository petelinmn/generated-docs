---
title: "Password storage: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Password storage: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A slow function raises the price of one guess. Iterations (PBKDF2) load only computation, and such operations parallelize cheaply on GPUs and ASICs. **Memory-hard functions** (scrypt, Argon2) also require a lot of memory per guess, which sharply limits parallelism.

Argon2 has three variants: **Argon2d** accesses memory depending on the password (resistant to GPUs, vulnerable to side channels), **Argon2i** independently of it, **Argon2id** combines both approaches.

scrypt's memory is about `128 · r · N` bytes:

```python
for n_log2, r in ((14, 8), (17, 8), (20, 8)):
    print(f"N=2^{n_log2}: {128 * r * 2**n_log2 // 2**20} MiB")
```

```text
N=2^14: 16 MiB
N=2^17: 128 MiB
N=2^20: 1024 MiB
```

## Reference

### RFC 9106 recommendations for Argon2id

| Option | Passes | Parallelism | Memory | Salt, tag |
|---|---|---|---|---|
| first | 1 | 4 | 2 GiB | 128 bits, 256 bits |
| second (little memory) | 3 | 4 | 64 MiB | 128 bits, 256 bits |

The OWASP minimums are lower and aimed at servers with many sign-ins.

### Key derivation functions

| Function | Input | Where |
|---|---|---|
| `Argon2id` | password | `cryptography.hazmat.primitives.kdf.argon2` |
| `hashlib.scrypt` | password | standard library |
| `hashlib.pbkdf2_hmac` | password | standard library |
| `HKDF`, `HKDFExpand` | random secret | `cryptography...kdf.hkdf` |

| `Argon2id` method | Purpose |
|---|---|
| `derive` | get raw bytes |
| `verify` | check raw bytes |
| `derive_phc_encoded` | a string with the algorithm, parameters and salt |
| `verify_phc_encoded` | check against such a string (class method) |

An encryption key can also be derived from a password: a slow function with a stored salt, and the result is the key for [AEAD](../03-symmetric-encryption/overview.en.md).

## Gotchas

### `hashlib.scrypt` is memory-limited by default

```python
import hashlib

try:
    hashlib.scrypt(b"pw", salt=b"0" * 16, n=2**17, r=8, p=1)
except ValueError:
    print("ValueError: memory limit")
```

```text
ValueError: memory limit
```

The recommended parameters need `maxmem` above the default.

### A long password and its hash give the same result in PBKDF2

```python
import hashlib

password = b"a" * 100
short = hashlib.sha256(password).digest()
print(hashlib.pbkdf2_hmac("sha256", password, b"salt", 1000)
      == hashlib.pbkdf2_hmac("sha256", short, b"salt", 1000))
```

```text
True
```

HMAC replaces a key longer than the block (64 bytes) with its hash. In practice this does not weaken random passwords, but it is surprising.

### One password, different bytes

```python
import unicodedata

a, b = "café", "café"
print(a.encode() == b.encode())
print(unicodedata.normalize("NFC", a).encode() == unicodedata.normalize("NFC", b).encode())
```

```text
False
True
```

Normalize before hashing, otherwise sign-in from another device will fail.

### `verify_phc_encoded` returns nothing

```python
import os
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

record = Argon2id(salt=os.urandom(16), length=32, iterations=1,
                  lanes=1, memory_cost=8192).derive_phc_encoded(b"pw")
print(Argon2id.verify_phc_encoded(b"pw", record))
```

```text
None
```

`if verify(...)` is always false. Success is the absence of an exception.

## Trade-offs and alternatives

- **Cost against availability:** expensive parameters protect the database but make denial of service by a flood of sign-ins easier.
- **Argon2id or PBKDF2:** the first is better against special hardware, the second is needed where FIPS is required.
- **Own passwords or none:** sign-in through a provider or passkeys removes the password database altogether.

## Interview questions

**1. Why a salt if it is not secret?**

<details><summary>Answer</summary>

So that equal passwords give different hashes and precomputed tables cannot be used.

</details>

**2. Why not SHA-256?**

<details><summary>Answer</summary>

It is fast, guessing is cheap.

</details>

**3. What is a pepper?**

<details><summary>Answer</summary>

A shared secret stored apart from the database.

</details>

**4. How do you raise the cost of hashes without knowing the passwords?**

<details><summary>Answer</summary>

Rehash on the next sign-in; for inactive users, wrap the old hash with the new function.

</details>

**5. How does HKDF differ from PBKDF2?**

<details><summary>Answer</summary>

HKDF is fast and meant for a random secret; PBKDF2 is deliberately slow.

</details>

**6. What limitation does bcrypt have?**

<details><summary>Answer</summary>

A password of at most 72 bytes.

</details>

**7. Should passwords be changed every three months?**

<details><summary>Answer</summary>

No: NIST forbids requiring periodic changes without signs of compromise.

</details>

**8. Why is Argon2id better than Argon2d and Argon2i?**

<details><summary>Answer</summary>

It combines resistance to GPU guessing with protection against some side channels.

</details>

**9. Will a slow hash protect the password `123456`?**

<details><summary>Answer</summary>

No: it is in the first lines of any dictionary. A blocklist is needed.

</details>

**10. Why compare in constant time?**

<details><summary>Answer</summary>

So that the response time does not hint how many bytes matched.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| store a password | `Argon2id.derive_phc_encoded` |
| no third-party libraries | `hashlib.scrypt` with `maxmem` |
| FIPS | PBKDF2, 600,000 iterations |
| keys from a secret | `HKDF` with different `info` |

## Related materials

- [JavaScript application security](../../../javascript/modules/20-security/overview.en.md)
- [Hash functions and MAC](../02-hashes-and-mac/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 9106: Argon2](https://www.rfc-editor.org/rfc/rfc9106)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [cryptography: Key derivation functions](https://cryptography.io/en/latest/hazmat/primitives/key-derivation-functions/)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
