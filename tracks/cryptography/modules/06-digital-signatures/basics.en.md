---
title: "Digital signatures: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Digital signatures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [public-key cryptography](../05-asymmetric-encryption/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 05](../05-asymmetric-encryption/basics.en.md) encrypted data with a public key. A signature uses the key pair the other way round: the owner of the private key creates it, and anyone can verify it. By the end of the module the reader can:

- sign data and verify an Ed25519 signature;
- explain what a signature guarantees and what it does not;
- tell a signature from a MAC and choose between them;
- defend against substitution and rollback when verifying updates.

## The model: a personal seal

A **digital signature** is a value computed from data and a private key and verified with a public key. The analogy is a notary's personal seal: only the owner can stamp it, but anyone with a sample can recognise it. A signature is tied to the content: changing even one bit makes it invalid. Three properties follow: **authenticity** (the key owner signed), **integrity** (the data was not changed) and **non-repudiation** (the owner can hardly deny authorship since others could not sign). Unlike HMAC from [module 02](../02-hashes-and-mac/basics.en.md), the verifier needs no secret, so the verifier cannot forge a signature either. **Ed25519** is a modern scheme with short keys and a 64-byte signature.

```mermaid
flowchart LR
  D["data"] --> S["sign<br/>(private key)"] --> G["signature 64 bytes"]
  D --> V["verify<br/>(public key)"]
  G --> V
  V --> R["valid / invalid"]
```

## Why it matters

You downloaded an update. A hash next to the file does not help: whoever replaced the file replaces the hash too. A signature is verified with the publisher's public key that you already have, and it cannot be created without the private key.

## Signing and verifying

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

publisher = ed25519.Ed25519PrivateKey.generate()
trusted = publisher.public_key()

def is_authentic(public_key, data, signature):
    try:
        public_key.verify(signature, data)
        return True
    except InvalidSignature:
        return False

data = b"installer bytes"
signature = publisher.sign(data)
forger = ed25519.Ed25519PrivateKey.generate()
print(is_authentic(trusted, data, signature))
print(is_authentic(trusted, data + b"!", signature))
print(is_authentic(trusted, data, forger.sign(data)))
```

```text
True
False
False
```

## What a signature guarantees and what not

| Guarantees | Does not guarantee |
|---|---|
| the owner of the private key signed | that the owner is who they claim to be |
| the data has not changed | secrecy of the data |
| it is harder for the signer to deny authorship | that the message is fresh and not replayed |

## Signature or MAC

| | HMAC | Signature |
|---|---|---|
| Keys | one shared | a pair |
| Who can create | anyone who verifies | only the owner of the private key |
| Size for SHA-256 / Ed25519 | 32 bytes | 64 bytes |
| Speed | faster | slower |

## Beginner mistakes

- ❌ Taking the public key from the same archive as the signature → ✅ the trusted key is obtained in advance.
- ❌ Verifying after using the data → ✅ verify first.
- ❌ Catching the exception and carrying on → ✅ refuse on any verification error.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. The publisher's key is created in the script itself; in reality the private key stays with the publisher and the client gets only the public one.

## A scenario: a signed application update

A publisher releases an update together with a manifest (version and SHA-256 of the file) and signs the manifest with an Ed25519 key. The client keeps the publisher's public key in advance and accepts an update only if the signature is valid, the file matches the manifest and the version is newer than the installed one. Substitution of the file, editing of the manifest, a foreign signature and a rollback to an old release are checked.

`app.py`:

```python
import hashlib
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

publisher = ed25519.Ed25519PrivateKey.generate()
TRUSTED = publisher.public_key()  # shipped inside the installed client

def publish(version, payload):
    manifest = json.dumps({"version": version,
                           "sha256": hashlib.sha256(payload).hexdigest()},
                          sort_keys=True).encode()
    return manifest, publisher.sign(manifest)

def accept(manifest, signature, payload, installed_version):
    try:
        TRUSTED.verify(signature, manifest)
    except InvalidSignature:
        return "reject: bad signature"
    meta = json.loads(manifest)
    if hashlib.sha256(payload).hexdigest() != meta["sha256"]:
        return "reject: payload does not match manifest"
    if meta["version"] <= installed_version:
        return "reject: not newer than installed"
    return f"accept {meta['version']}"

v2 = b"app v2 bytes"
v3 = b"app v3 bytes"
m2, s2 = publish(2, v2)
m3, s3 = publish(3, v3)

print("signature size:", len(s3), "bytes")
print("deterministic:", publisher.sign(m3) == s3)
print("genuine v3:", accept(m3, s3, v3, 2))
print("swapped payload:", accept(m3, s3, b"evil bytes", 2))

# attacker edits the manifest to point at an evil payload
evil = b"evil bytes"
m_evil = json.dumps({"version": 3, "sha256": hashlib.sha256(evil).hexdigest()},
                    sort_keys=True).encode()
print("edited manifest, old signature:", accept(m_evil, s3, evil, 2))

# forged signature from a different key
forger = ed25519.Ed25519PrivateKey.generate()
print("forged signature:", accept(m_evil, forger.sign(m_evil), evil, 2))

# rollback: an old but genuinely signed release
print("old signed v2 on a v3 client:", accept(m2, s2, v2, 3))
```

```text
signature size: 64 bytes
deterministic: True
genuine v3: accept 3
swapped payload: reject: payload does not match manifest
edited manifest, old signature: reject: bad signature
forged signature: reject: bad signature
old signed v2 on a v3 client: reject: not newer than installed
```

### Walkthrough

- An Ed25519 signature takes 64 bytes and is deterministic: signing the same manifest again gives the same result (`True`). The signature needs no random nonce, unlike some other schemes.
- The genuine release is accepted: `accept 3`.
- Substitution of the file under the original manifest is rejected by the hash check: the signature protects the manifest, and the manifest is tied to the file through SHA-256 ([module 02](../02-hashes-and-mac/basics.en.md)).
- Editing the manifest with the old signature and a signature by another key give `bad signature`: the publisher's signature cannot be forged without the private key, even knowing the public one.
- The release of version 2 is genuinely signed, but a client at version 3 rejects it: a signature says nothing about freshness, so the version (or an expiry) is included in the signed data and checked separately.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| verifying an update, a package, an image | the publisher's signature, the key is in the client in advance | a hash beside the file |
| signing a webhook between two of your own services | HMAC ([module 02](../02-hashes-and-mac/basics.en.md)): faster, shared secret | a signature: excessive |
| third parties verifying who signed what | a digital signature | HMAC: the verifier could forge |
| certificates and trust chains | signatures of certificate authorities ([module 08](../08-pki-and-certificates/overview.en.md)) | self-signed without checking |
| protection from an old version | a version or an expiry inside the signed data | a signature without metadata |
| secrecy of the content | encryption ([module 03](../03-symmetric-encryption/basics.en.md)) | a signature: data stays open |

Comparison with analogues: HMAC and a signature both protect integrity, but with HMAC the verifier and the signer own one secret, and with a signature they do not; in exchange a signature is slower and longer. Ed25519 is simpler and safer to use than an RSA signature where a choice of padding and key size is needed ([module 05](../05-asymmetric-encryption/basics.en.md)). In delivery pipelines the signatures of artifacts are verified before running ([pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)); chains of signatures underlie [PKI](../08-pki-and-certificates/overview.en.md) and [TLS](../09-tls/overview.en.md).

## Try it yourself

1. Remove the version check from `accept`. What happens with the signed release of version 2 on a client of version 3?
2. Change one byte in the signature `s3`. What result does `accept` give?
3. Let the client take the public key from the same downloaded package as the signature. What can an attacker do?

<details>
<summary>Answers</summary>

1. `accept 2`: the signature is genuine, a rollback to a vulnerable version passes. A signature certifies authorship, not freshness.
2. `reject: bad signature`: the signature is checked over the whole manifest, any change makes it invalid.
3. The attacker puts into the package their own key, their own manifest and a signature made with that key — the check passes. The trusted public key must come in advance through an independent channel or through a certificate.

</details>

## Summary

- A signature is created by the private key owner and verified by anyone with the public key.
- A signature gives authenticity, integrity and non-repudiation, but not secrecy and not freshness.
- Freshness is provided by a version, an expiry or a nonce inside the signed data.
- It differs from HMAC in that the verifier needs no secret; at the cost of speed and size.
- The public key must be trusted in advance, and the signature is verified before the data is used.

**Next:** how two sides agree on a shared key over an open channel is in [module 07](../07-key-exchange/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

- [cryptography: Ed25519 signing](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ed25519/)
- [RFC 8032: EdDSA](https://www.rfc-editor.org/rfc/rfc8032)
