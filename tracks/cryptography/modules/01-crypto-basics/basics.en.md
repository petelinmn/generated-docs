---
title: "Cryptography basics: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Cryptography basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** bytes and strings in Python · **Time:** ~1 h

## What this module is about

The cryptography track starts with the basic notions: what protects data and how operations that look alike differ. The module assumes knowledge of bytes and strings in Python. By the end of the module the reader can:

- name the four security properties: confidentiality, integrity, authenticity, non-repudiation;
- distinguish encoding, hashing and encryption;
- explain Kerckhoffs's principle and use a secure source of randomness;
- estimate strength as the size of the search space.

## The model: a lock, a seal and a key

**Cryptography** protects data that travels over foreign networks and lies on foreign disks. Protection is made of four properties: **confidentiality** (only the permitted one can read), **integrity** (the data has not been changed), **authenticity** (it is known who sent it) and **non-repudiation** (the sender cannot deny it). The analogy is a letter: an envelope with a complex lock hides the content (encryption), a wax seal shows the letter was not opened (integrity), and a signature on it shows who wrote it. Three operations look similar but solve different tasks: **encoding** (Base64) changes the form and is reversible by anyone; **hashing** (SHA-256) gives a “fingerprint” of data and is irreversible; **encryption** (AES) hides data and is reversible only with a key. By **Kerckhoffs's principle** the strength of a system must rest only on the secrecy of the key, not of the algorithm: the algorithm is assumed known to the attacker.

```mermaid
flowchart LR
  D["data"] --> E["encoding<br/>Base64: form"]
  D --> H["hash<br/>SHA-256: fingerprint"]
  D --> C["encryption<br/>AES + key: secret"]
```

## Preparation

Python 3.12 or newer and the `cryptography` package are needed: `pip install cryptography`. The example runs with `python app.py`; it was checked with `cryptography` 51.

## Why it matters

Data travels over other people's networks and sits on other people's disks. It must not be read or changed.

| Property | Question | Achieved with |
|---|---|---|
| confidentiality | who can read it? | encryption |
| integrity | was it changed? | MAC, signature, AEAD |
| authenticity | who sent it? | MAC, signature, certificates |
| non-repudiation | can the sender deny it? | digital signature |

## Three different operations

```python
import base64
import hashlib

data = b"card=4111"
encoded = base64.b64encode(data)
print(encoded, base64.b64decode(encoded))
print(hashlib.sha256(data).hexdigest()[:32])
```

```text
b'Y2FyZD00MTEx' b'card=4111'
c4391dbf1a3e98b112af757abec5e24f
```

| Operation | Key | Reversible | Purpose |
|---|---|---|---|
| encoding | no | yes, by anyone | carry bytes as text |
| hashing | no | no | a fingerprint of data |
| encryption | yes | yes, with the key | hide content |

## Kerckhoffs's principle

Assume the attacker knows the algorithm and the code. Only the key must be secret. Public algorithms such as AES have been examined by the whole world for years.

## Randomness

The `random` module is predictable: knowing the state, you can repeat all values.

```python
import random

random.seed(1234)
first = [random.randrange(100) for _ in range(5)]
random.seed(1234)
print(first == [random.randrange(100) for _ in range(5)])
```

```text
True
```

For secrets there is `secrets`:

```python
import secrets
import string

token = secrets.token_urlsafe(32)
password = "".join(secrets.choice(string.ascii_letters + string.digits) for _ in range(16))
print(len(token), len(password), len(secrets.token_hex(16)))
```

```text
43 16 32
```

## Beginner mistakes

- ❌ "The data is in Base64, so it is hidden" → ✅ that is only a notation.
- ❌ `random.randint` for a confirmation code → ✅ `secrets.randbelow`.
- ❌ A secret "own algorithm" → ✅ a standard algorithm and a secret key.

## A scenario: encoding, hashing, encryption and randomness on the same data

The string `card=4111` passes three operations: Base64 encoding, SHA-256 hashing and AES-GCM encryption (the `cryptography` library). Then it is checked that a wrong key and a changed byte are detected, not accepted silently. The `random` module is compared with `secrets`: for the first one the same seed gives the same sequence. At the end the duration of a password and key search is estimated. The key and nonce in the example are fixed only to make the output repeatable: in real code they are generated randomly and the nonce is never repeated.

`app.py`:

```python
import base64
import hashlib
import random
import secrets

from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

data = b"card=4111"

# Three different operations on the same bytes
print("encoding :", base64.b64encode(data), "-> reversible by anyone")
print("hashing  :", hashlib.sha256(data).hexdigest()[:16], "-> one way, no key")
key = bytes(range(16))                    # a fixed key only to make the output repeatable; real keys are random
nonce = bytes(12)                         # a fixed nonce for the same reason: never reuse a nonce in real code
box = AESGCM(key)
sealed = box.encrypt(nonce, data, None)
print("encrypted:", sealed.hex(), "| length", len(data), "->", len(sealed))
print("decrypted:", box.decrypt(nonce, sealed, None))

# A wrong key or a modified byte is detected, not silently accepted
try:
    AESGCM(bytes(16)).decrypt(nonce, sealed, None)
except InvalidTag:
    print("wrong key: InvalidTag")
tampered = bytes([sealed[0] ^ 1]) + sealed[1:]
try:
    box.decrypt(nonce, tampered, None)
except InvalidTag:
    print("changed byte: InvalidTag")

# random is reproducible from its seed, secrets is not
random.seed(1234); first = [random.randrange(100) for _ in range(5)]
random.seed(1234); second = [random.randrange(100) for _ in range(5)]
print("random with the same seed repeats:", first == second)
print("secrets differ between calls:", secrets.token_hex(16) != secrets.token_hex(16), "| length:", len(secrets.token_hex(16)))

# Strength is the size of the search space
def years(bits, guesses_per_second=10**12):
    return 2**bits / guesses_per_second / 3600 / 24 / 365

print(f"8 lowercase letters (37.6 bits): {2**37.6 / 1e12:.1f} s at 10^12 guesses/s")
print(f"128-bit key: {years(128):.2e} years at 10^12 guesses/s")
```

```text
encoding : b'Y2FyZD00MTEx' -> reversible by anyone
hashing  : c4391dbf1a3e98b1 -> one way, no key
encrypted: 2ab7f537a4af97bdd20d684e1527eb9a7004baabd6cc25d60a | length 9 -> 25
decrypted: b'card=4111'
wrong key: InvalidTag
changed byte: InvalidTag
random with the same seed repeats: True
secrets differ between calls: True | length: 32
8 lowercase letters (37.6 bits): 0.2 s at 10^12 guesses/s
128-bit key: 1.08e+19 years at 10^12 guesses/s
```

### Walkthrough

- Base64 gave `Y2FyZD00MTEx` and anyone can recover the original bytes: this is encoding, not protection. SHA-256 returned a fingerprint without a key from which the data cannot be restored. AES-GCM with a key gave the ciphertext `2ab7…`: 9 bytes of plaintext became 25 — a 16-byte authentication tag is added to the data, which AES-GCM computes and checks on decryption.
- Decryption with the right key returned `b'card=4111'`. With a wrong key and after changing one byte AES-GCM raises `InvalidTag`: this mode protects both confidentiality and integrity. Encryption without an integrity check would let an attacker silently substitute data.
- Two runs of `random` with one seed gave identical sequences (`True`), so tokens and keys from `random` are predictable. `secrets` takes randomness from the operating system: two calls differ and `token_hex(16)` gives 32 characters (16 bytes, two characters per byte).
- A password of 8 lowercase letters is 37.6 bits; at 10¹² guesses per second it is searched in about 0.2 seconds. A 128-bit key would take about 10¹⁹ years. Strength is measured by the size of the search space; all numbers here are order-of-magnitude estimates, not promises.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| passing binary data as text (JSON, mail) | encoding (Base64) | encryption: not needed |
| checking that a file has not changed | a hash (SHA-256) | encoding |
| storing passwords | dedicated slow functions (Argon2, bcrypt) | an ordinary hash or encryption |
| hiding data and protecting from tampering | AEAD encryption (AES-GCM, ChaCha20-Poly1305) | encryption without an integrity check |
| generating a token, a key, a salt | `secrets`, `os.urandom` | the `random` module |
| inventing your own algorithm | never; ready proven libraries | a “secret” algorithm |

Comparison with analogues: Cryptography relies on [number theory](../../../theory-of-computation/modules/05-number-theory/overview.en.md) (RSA, key exchange) and on estimating the [probability of collisions](../../../theory-of-computation/modules/03-combinatorics-and-probability/overview.en.md). In application code it appears as [authentication and tokens](../../../identity/overview.en.md), [TLS](../../../networks/modules/06-tls/overview.en.md) in networks and data protection in [application security](../../../application-security/overview.en.md). Libraries: `cryptography` and `hashlib` in [Python](../../../python/overview.en.md), `System.Security.Cryptography` in [C#](../../../csharp/overview.en.md), `crypto` in Go. Instead of inventing their own scheme people use ready protocols and AEAD modes.

## Try it yourself

1. Change one byte in `nonce` during decryption. What happens?
2. How many bits does a password of 12 characters from an alphabet of 62 symbols (letters and digits) have, and how many years of search at 10¹² guesses per second?
3. Replace `secrets.token_hex(16)` with `str(random.random())` and repeat the comparison. What changes in essence?

<details>
<summary>Answers</summary>

1. `InvalidTag`: the nonce takes part in the tag check, so it cannot be decrypted with another nonce. The nonce is not secret but must match at encryption and decryption and never repeat with the same key.
2. `12 · log₂ 62 ≈ 71.5` bits and about 100 years at 10¹² guesses per second. Length and alphabet size grow the search space exponentially, but real passwords are guessed from dictionaries, not by brute force, so real strength is lower.
3. The call looks the same but a token from `random` is predictable: knowing the generator state, the sequence can be repeated (as in the seed experiment). Access and session tokens must come from a source made for cryptography, `secrets` or `os.urandom`.

</details>

## Summary

- Data protection is confidentiality, integrity, authenticity and non-repudiation; different tools solve different tasks.
- Encoding is reversible by anyone, a hash is irreversible, encryption is reversible only with a key.
- AEAD modes (AES-GCM) encrypt and check integrity: a changed byte is detected.
- The algorithm is considered known, only the key stays secret (Kerckhoffs's principle); own algorithms are not invented.
- Randomness for keys and tokens comes from `secrets` or `os.urandom`, not from `random`.

**Next:** how hash functions and message authentication codes work is in [module 02](../02-hashes-and-mac/basics.en.md).

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [Python: base64](https://docs.python.org/3/library/base64.html)
