---
title: "Post-quantum cryptography: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Post-quantum cryptography: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [public-key cryptography](../05-asymmetric-encryption/basics.en.md) · **Time:** ~1 h

## What this module is about

The algorithms of [asymmetric encryption](../05-asymmetric-encryption/basics.en.md), [signatures](../06-digital-signatures/basics.en.md) and [key exchange](../07-key-exchange/basics.en.md) rest on problems that a quantum computer of sufficient size solves easily. Post-quantum cryptography replaces them with schemes that run on ordinary processors. By the end of the module the reader can:

- explain which algorithms are at risk and which are not;
- use ML-KEM (key exchange) and ML-DSA (signature);
- build a hybrid exchange of a classical and a post-quantum one;
- assess the urgency of migration by the secrecy lifetime of data.

## The model: a lock and a new kind of lock pick

A quantum computer is not a fast version of an ordinary one but a machine with different abilities. **Shor's algorithm** breaks RSA, Diffie–Hellman and elliptic curves in polynomial time; **Grover's algorithm** speeds up brute force quadratically, that is “shortens” a key by half in bits: AES-256 stays with a reserve, AES-128 weakens. The analogy is a lock for which a new kind of lock pick was invented: part of the locks (asymmetric) open easily, the rest (symmetric, hashes) just need to be made with a margin. **Post-quantum cryptography** (PQC) are schemes that run on ordinary hardware, based on other problems (lattices) and resistant to the known quantum attacks. NIST standards: **ML-KEM** (FIPS 203) — key exchange through encapsulation, **ML-DSA** (FIPS 204) — signature. The main reason to hurry is the “harvest now, decrypt later” attack: traffic is recorded today.

```mermaid
flowchart LR
  A["X25519<br/>(classical)"] --> H["HKDF"]
  B["ML-KEM-768<br/>(post-quantum)"] --> H
  H --> K["session key<br/>safe while either<br/>of the two is intact"]
```

## Why it matters

A quantum computer able to break RSA-2048 does not exist yet. But traffic intercepted today can be stored and decrypted once it does, and replacing algorithms in large systems takes years.

## What is at risk

| Algorithm | Quantum attack | Outcome |
|---|---|---|
| RSA, DH, ECDH, ECDSA, Ed25519 | Shor | broken |
| AES, ChaCha20 | Grover | strength in bits is roughly halved in theory |
| SHA-2, SHA-3 | Grover and collision search | a long enough output holds |

```python
for bits in (128, 256):
    print(f"AES-{bits}: about 2^{bits // 2} quantum steps")
```

```text
AES-128: about 2^64 quantum steps
AES-256: about 2^128 quantum steps
```

This estimate favours the attacker: Grover's algorithm parallelizes poorly. AES-256 leaves a wide margin.

## ML-KEM: key encapsulation

From a public key the sender obtains a shared secret and a ciphertext; the receiver recovers the same secret with the private key.

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
public_key = receiver.public_key()

shared, ciphertext = public_key.encapsulate()
print(len(public_key.public_bytes_raw()), len(ciphertext), len(shared))
print(receiver.decapsulate(ciphertext) == shared)
```

```text
1184 1088 32
True
```

## ML-DSA: signatures

The interface is the same as for an [ordinary signature](../06-digital-signatures/overview.en.md).

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import mldsa

key = mldsa.MLDSA65PrivateKey.generate()
signature = key.sign(b"firmware 2.0")
print(len(key.public_key().public_bytes_raw()), len(signature))
key.public_key().verify(signature, b"firmware 2.0")
try:
    key.public_key().verify(signature, b"firmware 2.1")
except InvalidSignature:
    print("tampered")
```

```text
1952 3309
tampered
```

## Beginner mistakes

- ❌ "There are no quantum computers, no need to think" → ✅ consider how long data must stay secret.
- ❌ "AES must be replaced too" → ✅ the public-key part is the urgent one.
- ❌ Confusing post-quantum with quantum cryptography → ✅ the former runs on ordinary hardware.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed: the examples ran on version 51.0.1, which has the modules `mlkem` and `mldsa`. Run: `python app.py`.

## A scenario: a hybrid key exchange and the secrecy lifetime of data

The client and the server get a session key from two independent exchanges: X25519 (classical) and ML-KEM-768 (post-quantum). The secrets are combined through HKDF, so the result is safe while at least one of the exchanges is intact. Then the sizes of the data are compared and a simple rule is applied to assess the “store now, decrypt later” risk: the secrecy lifetime plus the migration time against the time when a quantum computer appears. The numbers in the assessment are assumptions of the example, not a forecast.

`app.py`:

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ed25519, mlkem, mldsa, x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def combine(*secrets):
    """Hybrid: the result is safe if ANY of the inputs is unbroken."""
    return HKDF(hashes.SHA256(), length=32, salt=None,
                info=b"hybrid-v1").derive(b"".join(secrets))

# server side: both a classical and a post-quantum key
x_priv = x25519.X25519PrivateKey.generate()
k_priv = mlkem.MLKEM768PrivateKey.generate()

# client side: one exchange of each kind
x_client = x25519.X25519PrivateKey.generate()
classical = x_client.exchange(x_priv.public_key())
pq_secret, pq_ct = k_priv.public_key().encapsulate()
client_key = combine(classical, pq_secret)

# server finishes
server_key = combine(x_priv.exchange(x_client.public_key()), k_priv.decapsulate(pq_ct))
print("hybrid keys match:", client_key == server_key)

# an attacker who breaks X25519 still lacks the ML-KEM secret
print("key recoverable from the classical secret alone:", combine(classical, bytes(32)) == client_key)

# the price: bytes on the wire
print("key exchange bytes: X25519", len(x_client.public_key().public_bytes_raw()),
      "| ML-KEM public key", len(k_priv.public_key().public_bytes_raw()),
      "+ ciphertext", len(pq_ct))

ed = ed25519.Ed25519PrivateKey.generate().sign(b"m")
dsa = mldsa.MLDSA65PrivateKey.generate().sign(b"m")
print("signature bytes: Ed25519", len(ed), "| ML-DSA-65", len(dsa))

# how long must data stay secret? (Mosca's inequality)
def at_risk(shelf_life, migration, years_to_quantum):
    return shelf_life + migration > years_to_quantum

for name, shelf in (("session cookie", 0.01), ("medical record", 30)):
    print(name, "at risk if quantum arrives in 15 years, migration 5:",
          at_risk(shelf, 5, 15))
```

```text
hybrid keys match: True
key recoverable from the classical secret alone: False
key exchange bytes: X25519 32 | ML-KEM public key 1184 + ciphertext 1088
signature bytes: Ed25519 64 | ML-DSA-65 3309
session cookie at risk if quantum arrives in 15 years, migration 5: False
medical record at risk if quantum arrives in 15 years, migration 5: True
```

### Walkthrough

- The sides' keys match (`True`): the client got the X25519 secret by computation and the ML-KEM secret by encapsulation, the server by exchange and decapsulation, and both combined them through HKDF.
- The key cannot be recovered from the classical secret alone (`False`): an adversary who broke X25519 on a quantum computer still lacks the ML-KEM secret. The reverse is true too: if a weakness is found in ML-KEM, the protection of X25519 remains. So the transition is done with a hybrid.
- The price is size. The ML-KEM-768 public key is 1184 bytes, the ciphertext 1088 bytes, against 32 bytes of X25519. An ML-DSA-65 signature is 3309 bytes against 64 of Ed25519. This enlarges the handshake and can hit limits of protocols and devices.
- The rule “secrecy lifetime + migration time > time to a quantum computer” marks a risk for a medical record (30 years: `True`) but not for a session cookie (`False`): data with a long lifetime is protected first because it can be recorded today.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| data must stay secret for decades | a hybrid X25519 + ML-KEM right now | a classical exchange only |
| signing long-lived artifacts (firmware, root keys) | ML-DSA or a hybrid signature | RSA/ECDSA without a replacement plan |
| encrypting data | AES-256, ChaCha20-Poly1305 ([module 03](../03-symmetric-encryption/basics.en.md)) | no need to change the symmetric cipher |
| short-lived data (sessions for minutes) | a classical exchange is acceptable | urgent migration |
| constrained channels and devices | account for the growth of sizes | inserting ML-KEM without checking limits |
| ready channel protection | [TLS](../09-tls/overview.en.md) with a hybrid exchange | a home-made protocol |

Comparison with analogues: Symmetric ciphers and hashes change little: a long enough key (256 bits) and output suffice. The asymmetric part is replaced entirely, and it creates the “debt” for long-lived data. ML-KEM and ML-DSA rest on lattice problems (other than factoring), so their sizes and performance profiles differ; a hybrid approach insures both against quantum attacks and against mistakes in young algorithms. In parallel the move of trust roots ([PKI](../08-pki-and-certificates/overview.en.md)) and key management ([module 10](../10-key-management/overview.en.md)) is developing.

## Try it yourself

1. Change the secrecy lifetime of `medical record` to 3 years. Does the conclusion change?
2. Return from `combine` the result only for `classical`. What happens to protection if X25519 is broken?
3. What sizes does the key exchange take if ML-KEM-1024 is used instead of 768?

<details>
<summary>Answers</summary>

1. `False`: 3 + 5 = 8 is not greater than 15 — by these assumptions the data becomes irrelevant before a quantum computer appears. The secrecy lifetime and the migration time define the urgency, not the kind of data.
2. Protection reduces to X25519: an adversary with a quantum computer restores the key. A hybrid is useful exactly because the secrets are combined, not substituted for each other.
3. Larger: ML-KEM-1024 has a 1568-byte public key and a 1568-byte ciphertext (checked by running).

</details>

## Summary

- Quantum computers break RSA, Diffie–Hellman and elliptic curves (Shor); symmetric ciphers and hashes weaken by half in bits (Grover).
- Replacement standards: ML-KEM for key exchange and ML-DSA for signature.
- The most urgent is to protect the key exchange of long-lived data: it can be recorded today.
- A hybrid scheme combines classical and post-quantum secrets through HKDF.
- The price of the transition is sizes of keys and signatures and the load on protocols and devices.

**Next:** how all these primitives assemble in protocols is in [module 13](../13-protocols/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Key exchange](../07-key-exchange/overview.en.md)

## Sources

- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [cryptography: ML-KEM](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mlkem/)
- [cryptography: ML-DSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mldsa/)
