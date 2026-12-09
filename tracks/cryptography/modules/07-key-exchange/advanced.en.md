---
title: "Key exchange: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key exchange: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Authenticated exchange

Each side has a long-term signing key, creates an ephemeral exchange key for the session and signs it. This is how TLS and SSH work.

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519, x25519

server_identity = ed25519.Ed25519PrivateKey.generate()
trusted = server_identity.public_key()            # known to the client in advance

client_share = x25519.X25519PrivateKey.generate().public_key().public_bytes_raw()
server_ephemeral = x25519.X25519PrivateKey.generate()
server_share = server_ephemeral.public_key().public_bytes_raw()
signature = server_identity.sign(b"v1|" + client_share + server_share)

def accept(share):
    try:
        trusted.verify(signature, b"v1|" + client_share + share)
        return True
    except InvalidSignature:
        return False

mallory_share = x25519.X25519PrivateKey.generate().public_key().public_bytes_raw()
print(accept(server_share), accept(mallory_share))
```

```text
True False
```

Not only one's own key is signed but the peer's too: an old signature cannot be replayed in another session.

## Forward secrecy

**Forward secrecy**: stealing a long-term key does not reveal previously recorded sessions. It comes from ephemeral keys that are deleted after the session; the long-term key only signs.

```python
from cryptography.hazmat.primitives.asymmetric import x25519

def session():
    client, server = x25519.X25519PrivateKey.generate(), x25519.X25519PrivateKey.generate()
    return client.exchange(server.public_key())   # private keys are dropped on return

print(session() != session())
```

```text
True
```

| Scheme | Forward secrecy |
|---|---|
| session key encrypted with the server's public key (old RSA in TLS) | no |
| static ECDH on both sides | no |
| ephemeral ECDH with a signature | yes |

## Binding to the transcript

Everything the parties must agree on goes into `info`: the protocol version and both public keys in a fixed order. A mismatch gives different keys, and tampering is detected.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def keys(shared, version, client_share, server_share):
    info = b"|".join([version, client_share, server_share])
    return HKDF(hashes.SHA256(), length=32, salt=None, info=info).derive(shared)

shared, c, s = b"\x07" * 32, b"C" * 32, b"S" * 32
print(keys(shared, b"v2", c, s) == keys(shared, b"v2", c, s))
print(keys(shared, b"v2", c, s) == keys(shared, b"v1", c, s))
```

```text
True
False
```

## ECDH on NIST curves

```python
from cryptography.hazmat.primitives.asymmetric import ec

a = ec.generate_private_key(ec.SECP256R1())
b = ec.generate_private_key(ec.SECP256R1())
print(a.exchange(ec.ECDH(), b.public_key()) == b.exchange(ec.ECDH(), a.public_key()))
```

```text
True
```

## Best practices

- Ephemeral keys for every session.
- Take a ready protocol: TLS 1.3, SSH, Noise, HPKE.
- Delete ephemeral keys and never log secrets.

## Common mistakes

- ❌ Signing only your own ephemeral key → ✅ the whole transcript.
- ❌ One key for both directions → ✅ separate keys: less risk of nonce reuse.
- ❌ Reusing an "ephemeral" key for speed → ✅ forward secrecy is lost.

## Comparison with other tracks

SSH checks the server key against `known_hosts`, TLS against a [certificate](../08-pki-and-certificates/overview.en.md); the key exchange is ephemeral in both.

## Related materials

- Next: [expert theory](expert.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [NIST SP 800-56A Rev. 3: Key-Establishment Schemes](https://csrc.nist.gov/pubs/sp/800/56/a/r3/final)
- [cryptography: Elliptic curves](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ec/)
- [RFC 5869: HKDF](https://www.rfc-editor.org/rfc/rfc5869)
