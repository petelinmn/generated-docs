---
title: "Digital signatures: expert"
lang: en
track: cryptography
kind: module
doc: expert
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Digital signatures: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

All schemes first compress the message with a hash, so data of any length can be signed.

- **RSA-PSS:** the digest with a random salt is encoded and raised to the power `d`.
- **ECDSA:** every signature needs a one-time secret number `k`. If it repeats or is predictable, the private key can be computed from the signatures.
- **Ed25519:** the one-time number is derived from the private key and the message, so a bad random generator at signing time is not dangerous.

The strength of a signature rests on the hash too: if collisions are found (as with SHA-1), one signature fits two documents.

## Reference

| Algorithm | Standard | Signature | Deterministic |
|---|---|---|---|
| Ed25519 | RFC 8032, FIPS 186-5 | 64 bytes | yes |
| ECDSA P-256 | FIPS 186-5 | 64 bytes (`r‖s`) or ~70–72 in DER | no; yes per RFC 6979 |
| RSA-PSS 3072 | RFC 8017, FIPS 186-5 | 384 bytes | no (salted) |
| RSA PKCS#1 v1.5 | RFC 8017 | modulus size | yes |
| ML-DSA-65 | FIPS 204 (post-quantum) | 3309 bytes | depends on the variant |
| DSA | — | — | only verification of old signatures per FIPS 186-5 |

| JOSE `alg` | What |
|---|---|
| `HS256` | HMAC, not a signature |
| `RS256` | RSA PKCS#1 v1.5 |
| `PS256` | RSA-PSS |
| `ES256` | ECDSA P-256, signature exactly 64 bytes |
| `Ed25519` | EdDSA on Ed25519 (RFC 9864 deprecated the former name `EdDSA`) |
| `none` | no protection — reject |

For RSA in JWS the key must be at least 2048 bits.

## Gotchas

### ECDSA gives a new signature every time

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec

key = ec.generate_private_key(ec.SECP256R1())
random_a = key.sign(b"m", ec.ECDSA(hashes.SHA256()))
random_b = key.sign(b"m", ec.ECDSA(hashes.SHA256()))
fixed = ec.ECDSA(hashes.SHA256(), deterministic_signing=True)
print(random_a == random_b)
print(key.sign(b"m", fixed) == key.sign(b"m", fixed))
```

```text
False
True
```

A signature cannot be used as an identifier or an idempotency key.

### DER and the JWT format are different bytes

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec, utils

key = ec.generate_private_key(ec.SECP256R1())
der = key.sign(b"m", ec.ECDSA(hashes.SHA256()))
r, s = utils.decode_dss_signature(der)
raw = r.to_bytes(32, "big") + s.to_bytes(32, "big")
print(der[0] == 0x30, len(raw), utils.encode_dss_signature(r, s) == der)
```

```text
True 64 True
```

A common cause of incompatibility between libraries.

### The same JSON, different bytes

```python
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

key = ed25519.Ed25519PrivateKey.generate()
original = b'{"amount": 10, "to": "bob"}'
signature = key.sign(original)
reencoded = json.dumps(json.loads(original), separators=(",", ":")).encode()
try:
    key.public_key().verify(signature, reencoded)
except InvalidSignature:
    print("invalid after re-encoding")
```

```text
invalid after re-encoding
```

Verify the received bytes and only then parse them.

### Gluing fields without a separator

```python
def naive(user, role):
    return (user + role).encode()

print(naive("alice", "admin") == naive("alicea", "dmin"))
```

```text
True
```

One signature fits both variants. Use an unambiguous encoding.

## Trade-offs and alternatives

- **Ed25519 or RSA:** the first is more compact and simpler, the second is more widely supported by old systems.
- **A long-lived key or keyless:** Sigstore issues a short-lived certificate for an OIDC identity and records the event in a public log — nothing to steal or store.
- **Signature or HMAC:** without separate verifiers HMAC is simpler.

## Interview questions

**1. Is a signature encryption with the private key?**

<details><summary>Answer</summary>

No. It is a separate operation with its own padding; Ed25519 and ECDSA have no encryption at all.

</details>

**2. How does a signature differ from a MAC?**

<details><summary>Answer</summary>

Verification needs no secret, so the verifier cannot create a signature.

</details>

**3. What happens if `k` repeats in ECDSA?**

<details><summary>Answer</summary>

The private key is computed from the two signatures.

</details>

**4. What is the `alg: none` attack?**

<details><summary>Answer</summary>

The token declares itself unsigned, and a library that trusts the header accepts it.

</details>

**5. What is the RS256 → HS256 algorithm substitution?**

<details><summary>Answer</summary>

The attacker signs the token with HMAC using the RSA public key as the secret; a verifier that picks the algorithm from the header is vulnerable.

</details>

**6. Does a signature protect against replay?**

<details><summary>Answer</summary>

No: you need an expiry, a number or a nonce, and checks of them.

</details>

**7. Why sign a hash and not the whole file?**

<details><summary>Answer</summary>

The algorithms work on short inputs, and a strong hash represents the file unambiguously.

</details>

**8. What do you do if a signing key is stolen?**

<details><summary>Answer</summary>

Revoke the key, distribute a new one, re-sign the artifacts, check what was signed with the stolen one.

</details>

**9. Does a valid signature prove that code is safe?**

<details><summary>Answer</summary>

No, only who released it and that it has not changed.

</details>

**10. Why timestamps on a signature?**

<details><summary>Answer</summary>

To prove that the signature was made while the key and certificate were valid.

</details>

## Cheat sheet

| You need | Use |
|---|---|
| a new project | Ed25519 |
| compatibility | RSA-PSS or ECDSA P-256 |
| artifacts in CI | `cosign` |
| tokens | a proven library + an algorithm allow-list |

## Related materials

- [Security in JavaScript](../../../javascript/modules/20-security/overview.en.md)
- [Hash functions and MAC](../02-hashes-and-mac/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [FIPS 186-5: Digital Signature Standard](https://csrc.nist.gov/pubs/fips/186-5/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [RFC 6979: Deterministic ECDSA](https://www.rfc-editor.org/rfc/rfc6979)
- [RFC 7518: JSON Web Algorithms](https://www.rfc-editor.org/rfc/rfc7518)
- [RFC 9864: Fully-Specified Algorithms for JOSE and COSE](https://www.rfc-editor.org/rfc/rfc9864)
- [cryptography: ML-DSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mldsa/)
