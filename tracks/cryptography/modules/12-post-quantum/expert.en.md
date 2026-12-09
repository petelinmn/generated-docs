---
title: "Post-quantum cryptography: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Post-quantum cryptography: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

ML-KEM and ML-DSA rest on lattice problems — module learning with errors (LWE). Given a matrix `A` and a vector `b = A·s + e`, where `e` is small noise, finding `s` is hard. Without the noise it is an ordinary linear system.

A toy encryption of one bit built on this idea:

```python
import random

q, rng = 97, random.Random(1)             # toy parameters, fixed seed: not secure
s = [rng.randrange(q) for _ in range(4)]  # secret
A = [[rng.randrange(q) for _ in range(4)] for _ in range(8)]
b = [(sum(a * x for a, x in zip(row, s)) + rng.choice((-1, 0, 1))) % q for row in A]

def encrypt(bit):
    rows = [i for i in range(8) if rng.random() < 0.5]
    u = [sum(A[i][j] for i in rows) % q for j in range(4)]
    v = (sum(b[i] for i in rows) + bit * (q // 2)) % q
    return u, v

def decrypt(u, v):
    d = (v - sum(a * x for a, x in zip(u, s))) % q
    return int(q // 4 < d < 3 * q // 4)

bits = [0, 1, 1, 0, 1, 0, 0, 1]
print([decrypt(*encrypt(bit)) for bit in bits] == bits)
```

```text
True
```

SLH-DSA is built differently: its strength rests only on properties of hash functions, so signatures are large and assumptions minimal.

## Reference

| Set | Public key | Ciphertext or signature | NIST category |
|---|---|---|---|
| ML-KEM-512 | 800 | 768 | 1 |
| ML-KEM-768 | 1184 | 1088 | 3 |
| ML-KEM-1024 | 1568 | 1568 | 5 |
| ML-DSA-44 | 1312 | 2420 | 2 |
| ML-DSA-65 | 1952 | 3309 | 3 |
| ML-DSA-87 | 2592 | 4627 | 5 |
| SLH-DSA-128s | 32 | 7856 | 1 |
| SLH-DSA-128f | 32 | 17088 | 1 |

Sizes in bytes. The ML-KEM shared secret is 32 bytes. In SLH-DSA `s` means "small signature" and `f` "fast signing".

| Standard | Algorithm | Status |
|---|---|---|
| FIPS 203 | ML-KEM (Kyber) | published in 2024 |
| FIPS 204 | ML-DSA (Dilithium) | published in 2024 |
| FIPS 205 | SLH-DSA (SPHINCS+) | published in 2024 |
| — | FN-DSA (Falcon) | selected, being standardized |
| — | HQC | selected in March 2025 as a backup KEM, being standardized |

## Gotchas

### A damaged ciphertext raises no error

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
shared, ciphertext = receiver.public_key().encapsulate()
damaged = bytearray(ciphertext)
damaged[0] ^= 1

other = receiver.decapsulate(bytes(damaged))     # no exception
print(len(other), other == shared)
```

```text
32 False
```

This is "implicit rejection": a different secret comes out, and the error surfaces later when the AEAD check fails. The protocol must confirm the key.

### ML-DSA signatures differ

```python
from cryptography.hazmat.primitives.asymmetric import mldsa

key = mldsa.MLDSA65PrivateKey.generate()
print(key.sign(b"m") == key.sign(b"m"))
```

```text
False
```

Signing uses randomness by default, so a signature is not an identifier.

### A KEM is not a drop-in for Diffie-Hellman

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

key = mlkem.MLKEM768PrivateKey.generate()
print(hasattr(key, "exchange"), hasattr(key, "decapsulate"))
```

```text
False True
```

The roles are asymmetric: one encapsulates, the other decapsulates. Protocols built on static ECDH have to be redesigned.

### A KEM does not authenticate

ML-KEM, like Diffie-Hellman, does not say whose public key was received. A post-quantum exchange with classical signatures protects recorded traffic but not against a future active quantum middleman.

## Trade-offs and alternatives

- **ML-DSA or SLH-DSA:** the first is more compact and faster, the second more conservative in assumptions.
- **Hybrid or pure post-quantum:** a hybrid insures but is more complex.
- **Quantum key distribution:** needs special hardware and links and does not replace authentication; a different technology.

## Interview questions

**1. What does Shor's algorithm break?**

<details><summary>Answer</summary>

Factoring and discrete logarithms: RSA, DH, ECC.

</details>

**2. Is Grover dangerous to AES-256?**

<details><summary>Answer</summary>

Practically not.

</details>

**3. What does "harvest now, decrypt later" mean?**

<details><summary>Answer</summary>

Intercepting today to decrypt with a future quantum computer.

</details>

**4. Why are signatures less urgent than key exchange?**

<details><summary>Answer</summary>

Forging a signature matters once the computer exists, and past verifications are not undone. The exceptions are long-lived roots and firmware.

</details>

**5. What is a KEM?**

<details><summary>Answer</summary>

A mechanism giving a shared secret and a ciphertext from a public key.

</details>

**6. Why a hybrid?**

<details><summary>Answer</summary>

Strength remains if either part holds.

</details>

**7. What is crypto agility?**

<details><summary>Answer</summary>

The ability to change algorithms without rebuilding the system.

</details>

**8. What is the strength of ML-KEM based on?**

<details><summary>Answer</summary>

On the module learning with errors problem over lattices.

</details>

**9. Where do you start the migration?**

<details><summary>Answer</summary>

With an inventory of cryptography use and priorities by secrecy lifetime.

</details>

**10. Is it proven that post-quantum algorithms cannot be broken?**

<details><summary>Answer</summary>

No. These are hardness assumptions, as with classical ones; hence hybrids and agility.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| TLS key exchange | X25519MLKEM768 |
| encryption to a recipient | HPKE with MLKEM768_X25519 |
| signature | ML-DSA-65 |
| a conservative signature | SLH-DSA |
| symmetric encryption | AES-256 |

## Related materials

- [Theory of computation](../../../theory-of-computation/overview.en.md)
- [Key management](../10-key-management/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [FIPS 205: SLH-DSA](https://csrc.nist.gov/pubs/fips/205/final)
- [NIST: Post-Quantum Cryptography project](https://csrc.nist.gov/projects/post-quantum-cryptography)
- [NIST IR 8547](https://csrc.nist.gov/pubs/ir/8547/final)
