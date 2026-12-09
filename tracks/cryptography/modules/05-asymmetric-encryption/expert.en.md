---
title: "Public-key cryptography: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Public-key cryptography: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

### RSA on small numbers

`n = p·q`; `e` is the public exponent; `d` is the inverse of `e` modulo `φ(n)`. Encryption is `m^e mod n`, decryption is `c^d mod n`. For understanding only, not for use:

```python
p, q, e = 61, 53, 17
n, phi = p * q, (p - 1) * (q - 1)
d = pow(e, -1, phi)
c = pow(65, e, n)
print(n, d, c, pow(c, d, n))
```

```text
3233 2753 2790 65
```

The strength rests on the difficulty of factoring `n`.

### Elliptic curves

Points of a curve over a finite field can be added. The private key is a number `k`, the public one is the point `k·G`. Recovering `k` from `k·G` is the elliptic-curve discrete logarithm problem.

### The quantum threat

Shor's algorithm on a large enough quantum computer solves both problems. The replacement is post-quantum schemes, for example ML-KEM (FIPS 203); see [post-quantum cryptography](../12-post-quantum/overview.en.md).

## Reference

| Algorithm | Encryption | Key exchange | Signature |
|---|---|---|---|
| RSA | yes (OAEP) | key transport | yes (PSS) |
| ECDH P-256, X25519 | no | yes | no |
| ECDSA, Ed25519 | no | no | yes |
| ML-KEM | no | key encapsulation | no |

| Strength | RSA, bits | Curves, bits |
|---|---|---|
| 112 | 2048 | 224–255 |
| 128 | 3072 | 256–383 |
| 192 | 7680 | 384–511 |
| 256 | 15360 | 512 and more |

| Operation in `cryptography` | Call |
|---|---|
| create RSA | `rsa.generate_private_key(public_exponent=65537, key_size=...)` |
| create X25519 | `x25519.X25519PrivateKey.generate()` |
| create on a NIST curve | `ec.generate_private_key(ec.SECP256R1())` |
| save | `private_bytes`, `public_bytes` |
| load PEM | `load_pem_private_key`, `load_pem_public_key` |

The OAEP length limit: `key size in bytes − 2·hash size − 2`.

## Gotchas

### "Textbook" RSA is deterministic and malleable

```python
n, e, d = 3233, 17, 2753
c = pow(65, e, n)
print(pow(65, e, n) == c)
forged = c * pow(2, e, n) % n
print(pow(forged, d, n))
```

```text
True
130
```

Without knowing the key the attacker doubled the plaintext. That is why RSA is never used without padding.

### OAEP parameters must match

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

def oaep(label=None):
    return padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=label)

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
c = key.public_key().encrypt(b"m", oaep(b"a"))
try:
    key.decrypt(c, oaep(b"b"))
except ValueError as error:
    print(error)
```

```text
Decryption failed
```

The message deliberately does not give the reason: details about the padding help an attacker.

### The hash in OAEP reduces the usable length

```python
for key_bits, hash_bytes in ((2048, 32), (2048, 64), (4096, 32)):
    print(key_bits, hash_bytes, key_bits // 8 - 2 * hash_bytes - 2)
```

```text
2048 32 190
2048 64 126
4096 32 446
```

### A curve key has no `encrypt`

```python
from cryptography.hazmat.primitives.asymmetric import ec

public_key = ec.generate_private_key(ec.SECP256R1()).public_key()
print(hasattr(public_key, "encrypt"))
```

```text
False
```

"ECC encryption" is always a hybrid: ECDH, key derivation, AEAD.

## Trade-offs and alternatives

- **RSA or curves:** RSA is compatible with old systems, curves are more compact and faster at key generation and private operations.
- **X25519 or P-256:** the first is easier to implement safely, the second is needed where NIST curves are required.
- **Public keys or a shared key:** if both sides already share a secret safely, a symmetric scheme is simpler and faster.

## Interview questions

**1. Why hybrid encryption?**

<details><summary>Answer</summary>

Public-key operations are slow and length-limited; the data is encrypted symmetrically and only the key asymmetrically.

</details>

**2. Can you decrypt with the public key?**

<details><summary>Answer</summary>

No. Signing is a separate operation, not "encryption with the private key".

</details>

**3. What does OAEP give?**

<details><summary>Answer</summary>

Randomness and protection against manipulating the ciphertext.

</details>

**4. Why curves rather than RSA?**

<details><summary>Answer</summary>

The same strength with much smaller keys.

</details>

**5. What prevents a man-in-the-middle attack?**

<details><summary>Answer</summary>

Only verifying the authenticity of the public key: a certificate, a fingerprint, pinning.

</details>

**6. What is forward secrecy, and does encrypting to the recipient's long-term key give it?**

<details><summary>Answer</summary>

It is the protection of past messages when a long-term key is stolen later. It does not: whoever steals the recipient's key decrypts everything recorded.

</details>

**7. Why does RSA-2048 with SHA-256 encrypt at most 190 bytes?**

<details><summary>Answer</summary>

Out of 256 bytes OAEP takes `2·32 + 2`.

</details>

**8. What is a KEM?**

<details><summary>Answer</summary>

Key encapsulation: from a public key you get a shared secret and its "wrapper", which the owner opens.

</details>

**9. Does a quantum computer break AES the way it breaks RSA?**

<details><summary>Answer</summary>

No. Grover's algorithm gives only a quadratic speed-up of exhaustive search, and AES-256 stays strong.

</details>

**10. Why different keys for signing and encryption?**

<details><summary>Answer</summary>

They have different lifetimes and risks; shared use opens attacks and prevents backing up the encryption key without the signing key.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| encrypt to a recipient | HPKE with X25519 |
| compatibility | RSA-OAEP + AES-GCM |
| check a key | SHA-256 fingerprint or a certificate |

## Related materials

- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- [Digital signatures](../06-digital-signatures/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 8017: PKCS #1](https://www.rfc-editor.org/rfc/rfc8017)
- [NIST SP 800-57 Part 1: Key Management](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [cryptography: RSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/)
