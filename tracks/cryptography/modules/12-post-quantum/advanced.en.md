---
title: "Post-quantum cryptography: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Post-quantum cryptography: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sizes

```python
from cryptography.hazmat.primitives.asymmetric import ed25519, mldsa, mlkem, x25519

kx = x25519.X25519PrivateKey.generate().public_key().public_bytes_raw()
pq = mlkem.MLKEM768PrivateKey.generate().public_key().public_bytes_raw()
print("key exchange:", len(kx), "->", len(pq))

classic = ed25519.Ed25519PrivateKey.generate().sign(b"m")
post = mldsa.MLDSA65PrivateKey.generate().sign(b"m")
print("signature:   ", len(classic), "->", len(post))
```

```text
key exchange: 32 -> 1184
signature:    64 -> 3309
```

This affects handshakes, certificates, tokens and embedded devices.

## Hybrid schemes

The secret is derived from two independent exchanges: both must be broken to get it.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import mlkem, x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def combine(pq_secret, classic_secret):
    return HKDF(hashes.SHA256(), 32, None, b"hybrid-demo").derive(pq_secret + classic_secret)

server_pq = mlkem.MLKEM768PrivateKey.generate()
server_classic = x25519.X25519PrivateKey.generate()

client_classic = x25519.X25519PrivateKey.generate()
pq_secret, ciphertext = server_pq.public_key().encapsulate()
client_key = combine(pq_secret, client_classic.exchange(server_classic.public_key()))

server_key = combine(server_pq.decapsulate(ciphertext),
                     server_classic.exchange(client_classic.public_key()))
print(client_key == server_key)
```

```text
True
```

This is a teaching assembly. Real protocols specify the order and binding of values precisely; in [TLS](../09-tls/overview.en.md) it is the X25519MLKEM768 group (RFC 10024).

## Ready hybrid encryption

[HPKE](../05-asymmetric-encryption/advanced.en.md) in `cryptography` 51 supports a hybrid KEM:

```python
from cryptography.hazmat.primitives import hpke
from cryptography.hazmat.primitives.asymmetric import mlkem, x25519

private_key = hpke.MLKEM768X25519PrivateKey(mlkem.MLKEM768PrivateKey.generate(),
                                            x25519.X25519PrivateKey.generate())
suite = hpke.Suite(hpke.KEM.MLKEM768_X25519, hpke.KDF.HKDF_SHA256, hpke.AEAD.AES_256_GCM)

ciphertext = suite.encrypt(b"x" * 100, private_key.public_key())
print(len(ciphertext), suite.decrypt(ciphertext, private_key) == b"x" * 100)
```

```text
1236 True
```

## Crypto agility

The algorithm must be a parameter of the format, and the list of accepted ones a setting of the verifier.

```python
from cryptography.hazmat.primitives.asymmetric import ed25519, mldsa

SIGNERS = {"ed25519": ed25519.Ed25519PrivateKey.generate(), "mldsa65": mldsa.MLDSA65PrivateKey.generate()}

def sign(data, algorithm):
    return {"alg": algorithm, "sig": SIGNERS[algorithm].sign(data)}

def verify(data, envelope, allowed):
    if envelope["alg"] not in allowed:
        return False
    SIGNERS[envelope["alg"]].public_key().verify(envelope["sig"], data)
    return True

old, new = sign(b"doc", "ed25519"), sign(b"doc", "mldsa65")
print(verify(b"doc", old, {"ed25519", "mldsa65"}), verify(b"doc", new, {"ed25519", "mldsa65"}))
print(verify(b"doc", old, {"mldsa65"}))
```

```text
True True
False
```

## Timelines

NIST IR 8547 (October 2026): quantum-vulnerable public-key algorithms are deprecated after 2030 and disallowed under NIST standards after 2035. US federal systems also have earlier deadlines: the most sensitive ones need post-quantum key establishment by 31 December 2030 and signatures by 31 December 2031.

## Migration plan

1. Take an inventory: where RSA and curves are used and who controls them.
2. Prioritize: long-lived secrets and roots of trust first.
3. Update libraries and protocols, enable hybrid exchange.
4. Check that systems cope with large keys and signatures.
5. Then move signatures and PKI.

## Best practices

- Start with TLS key exchange: often it is just a library update.
- Do not hard-code key and signature sizes into database schemas and protocols.
- Use only standardized algorithms and proven implementations.

## Common mistakes

- ❌ Replacing X25519 with ML-KEM alone without a hybrid → ✅ a hybrid insures against flaws in the new scheme.
- ❌ Treating the migration as a one-off swap → ✅ algorithms will keep changing.
- ❌ A `VARBINARY(256)` column for a signature → ✅ 3309 bytes will not fit.

## Comparison with other tracks

In [system design](../../../system-design/modules/15-security-architecture/overview.en.md) this is a task of interface flexibility: a format version and a replaceable crypto provider.

## Related materials

- Next: [expert theory](expert.en.md)
- [TLS in practice](../09-tls/overview.en.md)

## Sources

- [NIST IR 8547: Transition to Post-Quantum Cryptography Standards](https://csrc.nist.gov/pubs/ir/8547/final)
- [RFC 10024: Hybrid Key Agreement for TLS 1.3](https://www.rfc-editor.org/rfc/rfc10024)
- [cryptography: HPKE](https://cryptography.io/en/latest/hazmat/primitives/hpke/)
