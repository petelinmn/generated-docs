---
title: "Key exchange: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Key exchange: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [public-key cryptography](../05-asymmetric-encryption/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 05](../05-asymmetric-encryption/basics.en.md) showed how to encrypt data with a public key, and [module 06](../06-digital-signatures/basics.en.md) how to sign. Key exchange solves the task every secure channel begins with: obtaining a shared symmetric key over an open network. By the end of the module the reader can:

- explain the idea of the Diffie–Hellman exchange on small numbers;
- perform an X25519 exchange and derive keys through HKDF;
- explain the man-in-the-middle attack and the defence by a signature;
- understand what forward secrecy is.

## The model: mixing paints

**Key exchange** lets two sides compute a shared secret though everything they send is visible to an eavesdropper. The classic analogy is paints: both sides have a common yellow paint, each adds its own secret one; the mixtures are swapped, then each adds its own secret paint to the received mixture — the final colour is the same for both, and the secret paints cannot be extracted from the mixtures. In numbers, mixing is exponentiation modulo a number ([number theory](../../../theory-of-computation/modules/05-number-theory/overview.en.md)), and the irreversibility is the **discrete logarithm**. **X25519** does the same on an elliptic curve. The shared secret is passed through **HKDF** (a key derivation function), giving independent keys. But the exchange itself does not know whom it talks to: **authentication** is needed — a signature or a certificate.

```mermaid
sequenceDiagram
  participant C as Client
  participant S as Server
  S->>C: ephemeral public key + identity signature
  C->>C: verify the signature
  C->>S: client's ephemeral public key
  Note over C,S: both compute the shared secret and HKDF → keys
  C->>S: AES-GCM(message)
```

## Why it matters

Two programs need a shared encryption key, and between them is a network somebody may be listening to. The key cannot be sent openly, but each side can be made to compute it itself.

## The idea on small numbers

There are public `p` and `g`. Each side picks a secret number and sends `g` to that power modulo `p`.

```python
p, g = 23, 5                 # public
a, b = 6, 15                 # secrets of Alice and Bob
A, B = pow(g, a, p), pow(g, b, p)
print(A, B)
print(pow(B, a, p), pow(A, b, p))
```

```text
8 19
2 2
```

Both sides got `2`. An eavesdropper sees `23, 5, 8, 19`; finding the secret requires a discrete logarithm, which is practically impossible for large numbers.

## X25519

The modern version of the same on an elliptic curve:

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
print(len(alice.public_key().public_bytes_raw()))
print(alice.exchange(bob.public_key()) == bob.exchange(alice.public_key()))
```

```text
32
True
```

## Keys from the secret

The result of the exchange is not used as a key directly: it goes through [HKDF](../04-password-storage/advanced.en.md), which also yields a separate key for each direction.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
shared = alice.exchange(bob.public_key())

okm = HKDF(hashes.SHA256(), length=64, salt=None, info=b"chat-v1").derive(shared)
client_to_server, server_to_client = okm[:32], okm[32:]
print(len(client_to_server), client_to_server != server_to_client)
```

```text
32 True
```

## Man in the middle

If nothing vouches for the public values, an attacker runs two separate exchanges and forwards the messages, reading them.

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice, bob, mallory = (x25519.X25519PrivateKey.generate() for _ in range(3))

# Mallory replaces both public keys with her own
alice_secret = alice.exchange(mallory.public_key())
bob_secret = bob.exchange(mallory.public_key())

print(alice_secret == mallory.exchange(alice.public_key()))
print(bob_secret == mallory.exchange(bob.public_key()))
print(alice_secret == bob_secret)
```

```text
True
True
False
```

Alice and Bob think they are talking to each other, while in fact each is talking to Mallory.

## Beginner mistakes

- ❌ Using the shared secret as an AES key → ✅ a KDF first.
- ❌ Assuming a key exchange protects against substitution → ✅ authentication is needed.
- ❌ Inventing your own `p` and `g` → ✅ standard groups or X25519.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. Both sides work in one process, the network is replaced by function calls.

## A scenario: a secure channel with server authentication

The client and the server agree on keys by an X25519 exchange, and the server's authenticity is verified by an Ed25519 signature: the server signs its ephemeral public key with a long-term key which the client knows in advance. From the shared secret HKDF derives a key for each direction, then an AES-GCM message follows. Substitution of the key by an attacker and independence of sessions are checked.

`app.py`:

```python
import os
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ed25519, x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def raw(pub):
    return pub.public_bytes_raw()

# Server has a long-term signing identity known to the client in advance
server_identity = ed25519.Ed25519PrivateKey.generate()
KNOWN_SERVER = server_identity.public_key()

def server_hello(identity):
    eph = x25519.X25519PrivateKey.generate()      # new for each session
    pub = raw(eph.public_key())
    return eph, pub, identity.sign(pub)           # signature binds identity to key

def derive(secret):
    okm = HKDF(hashes.SHA256(), length=64, salt=None, info=b"chat-v1").derive(secret)
    return okm[:32], okm[32:]

def client_connect(server_pub, signature):
    try:
        KNOWN_SERVER.verify(signature, server_pub)
    except InvalidSignature:
        return None
    eph = x25519.X25519PrivateKey.generate()
    secret = eph.exchange(x25519.X25519PublicKey.from_public_bytes(server_pub))
    return raw(eph.public_key()), derive(secret)

# honest session
s_eph, s_pub, s_sig = server_hello(server_identity)
c_pub, (c2s, s2c) = client_connect(s_pub, s_sig)
server_keys = derive(s_eph.exchange(x25519.X25519PublicKey.from_public_bytes(c_pub)))
print("both sides derive the same keys:", server_keys == (c2s, s2c))
print("directions differ:", c2s != s2c)

nonce = os.urandom(12)
box = AESGCM(c2s).encrypt(nonce, b"hello server", None)
print("server reads:", AESGCM(server_keys[0]).decrypt(nonce, box, None))

# man in the middle swaps the server's key for her own
mallory = x25519.X25519PrivateKey.generate()
m_pub = raw(mallory.public_key())
print("MITM key with the server's signature:", client_connect(m_pub, s_sig))
mallory_identity = ed25519.Ed25519PrivateKey.generate()
print("MITM key signed by her own identity:",
      client_connect(m_pub, mallory_identity.sign(m_pub)))

# forward secrecy: two sessions, two unrelated keys
_, p2, sig2 = server_hello(server_identity)
print("session keys differ between sessions:", p2 != s_pub)
```

```text
both sides derive the same keys: True
directions differ: True
server reads: b'hello server'
MITM key with the server's signature: None
MITM key signed by her own identity: None
session keys differ between sessions: True
```

### Walkthrough

- Both sides derived the same keys (`True`), and the keys of the two directions differ: compromise of one does not reveal the other. The exchange secret is not used as a key directly, it is passed through HKDF.
- The client's message, encrypted with the “client → server” key, is read by the server: `hello server`.
- Mallory replaces the server's public key with her own. With the server's genuine signature the client refuses (`None`): the signature belongs to another key. With a signature of her own identity — also `None`: the client does not know that identity. A substitution without authentication (as in an exchange without a signature) would pass unnoticed.
- An ephemeral key is created anew at every session, so the public keys of sessions differ (`True`) and encryption keys are not related to each other. If the long-term key is stolen later, past sessions cannot be decrypted — this is **forward secrecy**.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a session with a new key for each connection | ephemeral X25519 + HKDF | one key for everything |
| making sure the right server answers | a signature or a certificate ([module 08](../08-pki-and-certificates/overview.en.md)) | an exchange without authentication |
| protecting past sessions if a key leaks | forward secrecy (ephemeral keys) | RSA encryption of the session key ([module 05](../05-asymmetric-encryption/basics.en.md)) |
| keys for two directions | one secret → HKDF → two keys | one key for both |
| a ready protocol | [TLS](../09-tls/overview.en.md), [SSH](../../../linux/modules/16-security/overview.en.md) | a home-made protocol |
| long-term protection from quantum computers | a hybrid with a post-quantum exchange ([module 12](../12-post-quantum/overview.en.md)) | X25519 only |

Comparison with analogues: Classic Diffie–Hellman over numbers needs large parameters (2048 bits and more), while X25519 gives the same strength with 32-byte keys and is faster. RSA key encryption is simpler but has no forward secrecy: a stolen private key reveals all recorded sessions. So TLS 1.3 uses only ephemeral exchanges. Details of a real protocol are in [module 09](../09-tls/overview.en.md), and storing long-term keys is in [key management](../10-key-management/overview.en.md).

## Try it yourself

1. Remove the signature check in `client_connect`. What does the client get with Mallory's key and what can Mallory read?
2. Change `info` in HKDF on the server side (`b"chat-v2"`). What happens to decryption?
3. Use the same ephemeral server key for two clients. What does it give an adversary who obtains that key later?

<details>
<summary>Answers</summary>

1. The client derives keys with Mallory and sends messages that she decrypts: an exchange without authentication does not tell the peer from a substitution. A signature binds the key to a known identity.
2. The keys diverge: the server derives other 64 bytes, and `AESGCM.decrypt` ends with `InvalidTag`. The `info` context takes part in key derivation and must match on both sides.
3. The key reveals the shared secrets of both sessions (and all future ones with the same key, if the adversary recorded the traffic). Ephemeral keys exist precisely so that a leak concerns one session.

</details>

## Summary

- Key exchange creates a shared secret though what is sent is visible to all.
- A secret is not used as a key: HKDF gives keys, one per direction.
- Without authentication the exchange is vulnerable to a man in the middle; a signature or a certificate binds the key to an identity.
- Ephemeral keys give forward secrecy: a leak of the long-term key does not reveal past sessions.
- In practice ready protocols (TLS, SSH) are taken, not home-made ones.

**Next:** how the client learns that a server key can be trusted — certificates — is in [module 08](../08-pki-and-certificates/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Computer networks](../../../networks/overview.en.md)

## Sources

- [cryptography: X25519 key exchange](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/x25519/)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
