---
title: "Cryptography"
lang: en
track: cryptography
kind: track
doc: overview
slug: cryptography
tags: [security, cryptography, encryption, hashing]
versions: "Python 3.15, cryptography 51"
default_level: 4
status: verified
updated: 2026-12-09
---

# Cryptography

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Cryptography protects data with mathematics: it hides content, detects tampering and confirms who sent a message. A developer almost never invents algorithms — they choose proven primitives and combine them correctly, and that is exactly where mistakes happen. The track goes from hashes and symmetric encryption to public keys, certificates and post-quantum algorithms.

**Prerequisites:** programming in any language; examples are written in [Python](../python/overview.en.md).

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Language of the examples | Python 3.15 |
| Library | [cryptography](https://cryptography.io/en/latest/) 51, `pip install cryptography` |
| Module code | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Run all module tests | `uv run pytest` inside `code/` |

> The examples are for learning. In real systems use ready protocols (TLS, proven libraries) and do not write your own cryptographic algorithms.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Default module detail level: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Basics and threat model](modules/01-crypto-basics/overview.en.md) — security goals, encoding, hashing and encryption, Kerckhoffs's principle, randomness
- [02 · Hash functions and message authentication](modules/02-hashes-and-mac/overview.en.md) — SHA-2, SHA-3, BLAKE2, collisions, HMAC, constant-time comparison
- [03 · Symmetric encryption](modules/03-symmetric-encryption/overview.en.md) — AES, modes, AEAD, GCM, ChaCha20-Poly1305, nonces
- [04 · Password storage and key derivation](modules/04-password-storage/overview.en.md) — salt, PBKDF2, scrypt, Argon2, HKDF

### Part 2. Advanced topics

- [05 · Public-key cryptography](modules/05-asymmetric-encryption/overview.en.md) — RSA, elliptic curves, hybrid encryption
- [06 · Digital signatures](modules/06-digital-signatures/overview.en.md) — RSA-PSS, ECDSA, Ed25519, signing artifacts and tokens
- [07 · Key exchange](modules/07-key-exchange/overview.en.md) — Diffie-Hellman, ECDH, X25519, forward secrecy
- [08 · PKI and certificates](modules/08-pki-and-certificates/overview.en.md) — X.509, certificate authorities, chain of trust, revocation, ACME
- [09 · TLS in practice](modules/09-tls/overview.en.md) — the TLS 1.3 handshake, cipher suites, mTLS, configuration and checks

### Part 3. Expert topics

- [10 · Key management](modules/10-key-management/overview.en.md) — life cycle, envelope encryption, KMS and HSM, rotation
- [11 · Attacks and common mistakes](modules/11-attacks-and-pitfalls/overview.en.md) — nonce reuse, padding oracle, side channels, downgrade
- [12 · Post-quantum cryptography](modules/12-post-quantum/overview.en.md) — Shor's algorithm, ML-KEM, ML-DSA, hybrid schemes
- [13 · Applied protocols](modules/13-protocols/overview.en.md) — end-to-end encryption, secret sharing, zero-knowledge proofs

## Related tracks

- [Architecture and system design](../system-design/overview.en.md) — where cryptography fits into an architecture
- [Computer networks](../networks/overview.en.md) — TLS on top of network protocols
- [Theory of computation](../theory-of-computation/overview.en.md) — number theory and the hard problems security rests on
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)

## Sources

- [pyca/cryptography: AEAD](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [NIST SP 800-57 Part 1 Rev. 5](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
