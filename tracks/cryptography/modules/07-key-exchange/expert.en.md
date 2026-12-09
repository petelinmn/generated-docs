---
title: "Key exchange: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key exchange: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Classic Diffie-Hellman works in the multiplicative group modulo a prime `p`. The equality `(g^a)^b = (g^b)^a` gives the shared secret, and the strength rests on the discrete logarithm problem.

ECDH replaces exponentiation with multiplying a point by a number: `a·(b·G) = b·(a·G)`. X25519 uses Curve25519 and only one coordinate of a point, so the public key is exactly 32 bytes and many input validation mistakes are impossible by construction.

For finite fields standard groups with "safe" primes (`p = 2q + 1`) are used, for example ffdhe2048 and ffdhe3072 from RFC 7919.

## Reference

| Variant | Public value | Classical strength |
|---|---|---|
| X25519 | 32 bytes | ~128 bits |
| ECDH P-256 | 65 bytes (uncompressed point) | 128 bits |
| ECDH P-384 | 97 bytes | 192 bits |
| ffdhe2048 | 256 bytes | ~112 bits |
| ffdhe3072 | 384 bytes | ~128 bits |
| X25519MLKEM768 | 1216 and 1120 bytes | hybrid with a post-quantum part |

| Operation | Call |
|---|---|
| X25519 | `private.exchange(peer_public)` |
| ECDH | `private.exchange(ec.ECDH(), peer_public)` |
| X448 | `x448.X448PrivateKey.generate()` |
| raw key bytes | `public_bytes_raw()`, `from_public_bytes()` |

Diffie-Hellman exchange is vulnerable to Shor's algorithm, so TLS is moving to the X25519MLKEM768 hybrid (RFC 10024): the secret is derived from both parts.

## Gotchas

### A public value of 1 or `p − 1`

```python
p = 23
for b in (1, p - 1):
    print(sorted({pow(b, secret, p) for secret in range(1, 100)}))
```

```text
[1]
[1, 22]
```

By sending such a value the peer makes the shared secret predictable. Received values must be validated; ready implementations do it.

### X25519 rejects the zero key

```python
from cryptography.hazmat.primitives.asymmetric import x25519

weak = x25519.X25519PublicKey.from_public_bytes(bytes(32))     # loading succeeds
try:
    x25519.X25519PrivateKey.generate().exchange(weak)
except ValueError:
    print("ValueError on exchange")
```

```text
ValueError on exchange
```

The error appears at exchange time, not at loading time.

### The order of keys in the transcript

```python
mine, theirs = b"AAAA", b"BBBB"
alice_view = mine + theirs
bob_view = theirs + mine
print(alice_view == bob_view)
print(b"".join(sorted([mine, theirs])) == b"".join(sorted([theirs, mine])))
```

```text
False
True
```

The order is set by role (client, server) or by sorting, not by "mine, theirs".

### The group of secrets is smaller than it looks

```python
p, g = 23, 2
print(len({pow(g, x, p) for x in range(1, p)}))
print(len({pow(5, x, p) for x in range(1, p)}))
```

```text
11
22
```

The generator `2` produces only half of the group. Parameters must not be chosen at random.

## Trade-offs and alternatives

- **Ephemeral against static:** ephemeral gives forward secrecy but needs both sides to take part in the session.
- **Exchange or HPKE:** for a message to an offline recipient HPKE is simpler, but without forward secrecy on the recipient's side.
- **PAKE:** when only a password is shared, protocols such as OPAQUE (RFC 9807) are needed, not a password hash used as a key.
- **Hybrid:** more bytes in the handshake, but traffic recorded today will not be decrypted by a future quantum computer.

## Interview questions

**1. What does an eavesdropper see and why can they not compute the secret?**

<details><summary>Answer</summary>

The parameters and public values. A discrete logarithm is needed, for which no efficient algorithm is known on classical computers.

</details>

**2. Does Diffie-Hellman protect against MITM?**

<details><summary>Answer</summary>

No, not without authentication.

</details>

**3. What is forward secrecy?**

<details><summary>Answer</summary>

Stealing a long-term key does not reveal past sessions.

</details>

**4. Why a KDF after the exchange?**

<details><summary>Answer</summary>

The secret has structure and is not a uniformly random string; a KDF gives uniform keys and separates purposes.

</details>

**5. Why is the peer's key signed too?**

<details><summary>Answer</summary>

So that the signature cannot be replayed in another session.

</details>

**6. Why is X25519 more convenient than ECDH on NIST curves?**

<details><summary>Answer</summary>

A short format and few opportunities to make mistakes in implementation and in validating input points.

</details>

**7. Is there forward secrecy if a server reuses an ephemeral key for a month?**

<details><summary>Answer</summary>

Only after it is deleted; all that time stealing the key reveals the sessions.

</details>

**8. What is a small subgroup attack?**

<details><summary>Answer</summary>

The peer sends an element of small order and learns something about the secret from the behavior, or forces a predictable value.

</details>

**9. Why a hybrid exchange?**

<details><summary>Answer</summary>

Protection holds if at least one of the two schemes stands.

</details>

**10. Can you do an exchange with a recipient who is offline?**

<details><summary>Answer</summary>

Yes, if they published public keys in advance — this is what HPKE and X3DH in messengers do.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| key exchange | X25519 + HKDF |
| protection against MITM | a transcript signature or TLS |
| forward secrecy | ephemeral keys |
| only a shared password | PAKE (OPAQUE) |

## Related materials

- [TLS in practice](../09-tls/overview.en.md)
- [Applied protocols](../13-protocols/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 7919: Finite Field Diffie-Hellman Ephemeral Parameters](https://www.rfc-editor.org/rfc/rfc7919)
- [RFC 10024: Post-Quantum Traditional Hybrid Key Agreement for TLS 1.3](https://www.rfc-editor.org/rfc/rfc10024)
- [RFC 9807: OPAQUE](https://www.rfc-editor.org/rfc/rfc9807)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
