---
title: "Cryptography basics: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Cryptography basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`secrets` takes bytes from the operating system's generator (`os.urandom`), which gathers entropy from hardware events. `random` uses the Mersenne Twister: good for simulation, but its state can be recovered from observed outputs.

A **security strength** of `n` bits means that the best known attack needs about `2ⁿ` operations.

## Reference

### Comparable strength (NIST SP 800-57)

| Bits of security | Symmetric | RSA | Elliptic curves |
|---|---|---|---|
| 112 | (3TDEA, obsolete) | 2048 | 224–255 |
| 128 | AES-128 | 3072 | 256–383 |
| 192 | AES-192 | 7680 | 384–511 |
| 256 | AES-256 | 15360 | 512 and more |

### Attack models

| Model | What the attacker has |
|---|---|
| ciphertext only | intercepted messages |
| known plaintext | plaintext-ciphertext pairs |
| chosen plaintext (CPA) | can encrypt anything |
| chosen ciphertext (CCA) | can submit ciphertexts for decryption and watch the reaction |

A modern encryption scheme must withstand CCA: the attacker learns nothing even while interacting with the system.

### Families of primitives

| Task | Primitive | Example |
|---|---|---|
| fingerprint | hash function | SHA-256, SHA-3 |
| integrity with a shared key | MAC | HMAC |
| encryption with a shared key | AEAD | AES-GCM, ChaCha20-Poly1305 |
| passwords | slow key derivation function | Argon2id, scrypt |
| key exchange | key agreement | X25519 |
| signature | asymmetric signature | Ed25519, ECDSA, RSA-PSS |

## Gotchas

### Equal data gives an equal hash

```python
import hashlib

pins = {hashlib.sha256(f"{i:04}".encode()).hexdigest(): f"{i:04}" for i in range(10_000)}
leaked = hashlib.sha256(b"4831").hexdigest()
print(pins[leaked])
```

```text
4831
```

A hash does not hide a value from a small set: all options can be tried.

### `zip` silently truncates

```python
def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

print(len(xor(b"long message", b"key")))
try:
    bytes(x ^ y for x, y in zip(b"long message", b"key", strict=True))
except ValueError:
    print("ValueError")
```

```text
3
ValueError
```

### The state of `random` can be copied

```python
import random

source = random.Random(99)
clone = random.Random()
clone.setstate(source.getstate())
print(source.getrandbits(64) == clone.getrandbits(64))
```

```text
True
```

For the Mersenne Twister the state can be derived from 624 consecutive 32-bit outputs.

## Trade-offs and alternatives

- **Key size against speed:** 128 bits are enough for symmetric ciphers today; 256 gives a margin, including against quantum attacks.
- **Low-level primitives against a ready protocol:** TLS or a high-level library is almost always better than your own assembly.
- **Client-side against server-side encryption:** it protects from the server itself but complicates search and access recovery.

## Interview questions

**1. How does encoding differ from encryption?**

<details><summary>Answer</summary>

Encoding is reversible without a key and does not protect; encryption requires a key.

</details>

**2. What does Kerckhoffs's principle say?**

<details><summary>Answer</summary>

A system must stay secure even if everything but the key is known.

</details>

**3. Why can't `random` be used for tokens?**

<details><summary>Answer</summary>

Its outputs are predictable: the state can be recovered.

</details>

**4. Does encryption give integrity?**

<details><summary>Answer</summary>

No, unless it is authenticated encryption.

</details>

**5. When is the one-time pad unbreakable?**

<details><summary>Answer</summary>

The key is truly random, at least as long as the message, secret and never reused.

</details>

**6. What are 128 bits of security?**

<details><summary>Answer</summary>

The best attack needs about `2¹²⁸` operations.

</details>

**7. Why is RSA-2048 not as strong as a 2048-bit symmetric key?**

<details><summary>Answer</summary>

Factoring has algorithms far faster than brute force; RSA-2048 gives about 112 bits.

</details>

**8. What is a chosen-ciphertext attack?**

<details><summary>Answer</summary>

The attacker submits modified ciphertexts and learns information from the system's reaction.

</details>

**9. Can hashing protect a four-digit PIN?**

<details><summary>Answer</summary>

No: there are only ten thousand options. You need an attempt limit and a secret not available together with the database.

</details>

**10. What is a threat model?**

<details><summary>Answer</summary>

A description of assets, adversaries, their capabilities and what counts as failure.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| a random token | `secrets.token_urlsafe` |
| a file fingerprint | SHA-256 |
| hide and protect from tampering | AEAD |
| send over a network | TLS |

## Related materials

- [Threat modeling in system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- [Number theory and RSA](../../../theory-of-computation/modules/05-number-theory/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [NIST SP 800-57 Part 1 Rev. 5](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
