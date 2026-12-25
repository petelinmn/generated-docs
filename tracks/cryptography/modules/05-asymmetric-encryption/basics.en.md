---
title: "Public-key cryptography: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Public-key cryptography: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [symmetric encryption](../03-symmetric-encryption/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 03](../03-symmetric-encryption/basics.en.md) encrypted with one shared key; the question remains how the sides get that key. Asymmetric cryptography solves it with a pair of keys. By the end of the module the reader can:

- explain the roles of the public and private keys;
- encrypt with RSA-OAEP and understand the message size limit;
- build a hybrid scheme: a symmetric cipher for data, an asymmetric one for the key;
- save keys in PEM and understand why the public key must be authenticated.

## The model: a mailbox with a slot

A **key pair** consists of a **public key** that can be handed out and a **private key** known only to the owner. The analogy is a mailbox: anyone can drop a letter through the slot, but only the key owner can take it out. The public key is computed from the private one, the reverse is practically impossible (this rests on [number theory](../../../theory-of-computation/modules/05-number-theory/overview.en.md)). **RSA** is historically the first such scheme. **OAEP** is a padding mode that adds randomness: one message gives a different ciphertext each time. Asymmetric operations are slow and limited in size, so in practice a **hybrid scheme** is used: data is encrypted with a random symmetric key, and that key — with the recipient's public key.

```mermaid
flowchart LR
  D["data"] --> S["AES-GCM"]
  K["random key"] --> S
  K --> R["RSA-OAEP<br/>(recipient's public key)"]
  S --> P["package: wrapped key + nonce + ciphertext"]
  R --> P
```

## Why it matters

Symmetric encryption needs a shared key, and it has to be delivered somehow. With a key pair the recipient publishes the public key, and the sender encrypts with it without knowing any secret in advance.

## A key pair

```python
from cryptography.hazmat.primitives.asymmetric import rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
numbers = private_key.public_key().public_numbers()
print(private_key.key_size, numbers.e, numbers.n.bit_length())
```

```text
2048 65537 2048
```

The public key is computed from the private one, the reverse is practically impossible. For RSA, 2048 or 4096 bits are reasonable default sizes.

## Encryption with OAEP

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

a = private_key.public_key().encrypt(b"yes", oaep)
b = private_key.public_key().encrypt(b"yes", oaep)
print(a == b)
print(private_key.decrypt(a, oaep), private_key.decrypt(b, oaep))
```

```text
False
b'yes' b'yes'
```

OAEP adds randomness: the ciphertext does not reveal that two messages are equal.

## Short messages only

For RSA-2048 with SHA-256 the limit is 190 bytes.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

public_key = rsa.generate_private_key(public_exponent=65537, key_size=2048).public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

print(len(public_key.encrypt(bytes(190), oaep)))
try:
    public_key.encrypt(bytes(191), oaep)
except ValueError:
    print("too long")
```

```text
256
too long
```

## Storing keys

The private key is saved encrypted with a password, the public one as is.

```python
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import rsa

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
pem = key.private_bytes(serialization.Encoding.PEM, serialization.PrivateFormat.PKCS8,
                        serialization.BestAvailableEncryption(b"passphrase"))
public = key.public_key().public_bytes(serialization.Encoding.PEM,
                                       serialization.PublicFormat.SubjectPublicKeyInfo)
print(pem.decode().splitlines()[0])
print(public.decode().splitlines()[0])
restored = serialization.load_pem_private_key(pem, password=b"passphrase")
print(restored.private_numbers() == key.private_numbers())
```

```text
-----BEGIN ENCRYPTED PRIVATE KEY-----
-----BEGIN PUBLIC KEY-----
True
```

## Beginner mistakes

- ❌ Encrypting a file directly with RSA → ✅ a hybrid scheme.
- ❌ Putting a private key into a repository → ✅ a secret store.
- ❌ Assuming a public key can be taken from anywhere because it is public → ✅ check authenticity.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. Generating RSA-2048 keys takes a fraction of a second.

## A scenario: sending a large report to a recipient with a public key

The sender wants to pass 17,000 bytes to a recipient with whom there is no shared secret, knowing only their RSA public key. RSA does not accept such volumes, so the data is encrypted with a random AES-GCM key, and that key itself with RSA-OAEP (a hybrid scheme). Then it is checked that a foreign private key opens nothing, and the danger of public key substitution is shown.

`app.py`:

```python
import os
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

OAEP = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()),
                    algorithm=hashes.SHA256(), label=None)

def encrypt_for(public_key, data):
    """Hybrid: random AES key for the data, RSA-OAEP for that key."""
    data_key = AESGCM.generate_key(bit_length=256)
    nonce = os.urandom(12)
    body = AESGCM(data_key).encrypt(nonce, data, None)
    return public_key.encrypt(data_key, OAEP), nonce, body

def decrypt_with(private_key, package):
    wrapped, nonce, body = package
    data_key = private_key.decrypt(wrapped, OAEP)
    return AESGCM(data_key).decrypt(nonce, body, None)

alice = rsa.generate_private_key(public_exponent=65537, key_size=2048)
mallory = rsa.generate_private_key(public_exponent=65537, key_size=2048)

report = b"quarterly report " * 1000
wrapped, nonce, body = encrypt_for(alice.public_key(), report)
print("data bytes:", len(report), "wrapped key bytes:", len(wrapped))
print("alice decrypts:", decrypt_with(alice, (wrapped, nonce, body)) == report)

try:
    decrypt_with(mallory, (wrapped, nonce, body))
except ValueError:
    print("another private key: ValueError")

# RSA alone cannot take the whole file
try:
    alice.public_key().encrypt(report, OAEP)
except ValueError:
    print("RSA direct on 17000 bytes: ValueError")

# a substituted public key: the sender cannot tell
fake_package = encrypt_for(mallory.public_key(), b"wire 100 to bob")
print("mallory reads it:", decrypt_with(mallory, fake_package))
try:
    decrypt_with(alice, fake_package)
except ValueError:
    print("alice cannot read it: ValueError")
```

```text
data bytes: 17000 wrapped key bytes: 256
alice decrypts: True
another private key: ValueError
RSA direct on 17000 bytes: ValueError
mallory reads it: b'wire 100 to bob'
alice cannot read it: ValueError
```

### Walkthrough

- The data is 17,000 bytes, and the wrapped key is 256 bytes: the size of an RSA block equals the length of the modulus (2048 bits), not of the data. The recipient decrypts the key with the private key and then the data — `True`.
- A foreign private key (`mallory`) does not decrypt the key: `ValueError`.
- Direct RSA encryption of the whole report is rejected (`ValueError`): for RSA-2048 with OAEP and SHA-256 the limit is 190 bytes. So data is encrypted with a fast symmetric cipher ([module 03](../03-symmetric-encryption/basics.en.md)), and RSA is used only for the key.
- If the sender took a wrong public key, encryption works without errors: the package is read by `mallory` (`wire 100 to bob`), and Alice gets `ValueError`. Encryption does not check whose key it is; the link between a key and its owner is given by the [certificate infrastructure](../08-pki-and-certificates/overview.en.md).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| passing data to someone with no shared secret | a hybrid scheme with a public key | sending a symmetric key in the open |
| encrypting a large file | a symmetric cipher ([module 03](../03-symmetric-encryption/basics.en.md)) | RSA directly: limit ~190 bytes |
| signing a document | a digital signature ([module 06](../06-digital-signatures/overview.en.md)) | encryption “backwards” |
| agreeing a session key | key exchange ([module 07](../07-key-exchange/overview.en.md)) | RSA encryption of a key without forward secrecy |
| making sure whose key it is | a certificate ([module 08](../08-pki-and-certificates/overview.en.md)) | a key “from anywhere” |
| resistance to quantum computers | post-quantum schemes ([module 12](../12-post-quantum/overview.en.md)) | RSA for a long time |

Comparison with analogues: Symmetric schemes are faster and without a size limit but need a shared key; asymmetric ones remove the problem of passing a key but are costlier and by themselves do not answer whose key it is. In modern protocols ([TLS](../09-tls/overview.en.md)) the session key is agreed by key exchange, and asymmetric keys serve signatures and certificates. Storing private keys is in [key management](../10-key-management/overview.en.md); in practice SSH keys ([Linux](../../../linux/modules/16-security/overview.en.md)) follow the same model.

## Try it yourself

1. Enlarge the report to 1,000,000 bytes. Does the size of the wrapped key change?
2. Create Alice's keys with `key_size=4096`. What is the size of the wrapped key?
3. Change one byte in `body` before decryption. Which exception appears?

<details>
<summary>Answers</summary>

1. No: the wrapped key is 32 bytes of the AES key in an RSA block whose size is set by the modulus (256 bytes), not by the data. Only the symmetric part grows.
2. 512 bytes: an RSA block equals the length of the modulus, 4096 bits. The key is slower to generate and use, but the safety margin is higher.
3. `cryptography.exceptions.InvalidTag`: authentication is done by AES-GCM, not by RSA. The key itself was decrypted normally, it is the body that is rejected.

</details>

## Summary

- The public key is handed out, the private one is kept; the second cannot practically be computed from the first.
- RSA-OAEP encrypts only short messages (190 bytes at 2048 bits and SHA-256).
- For data a hybrid scheme is used: a symmetric cipher for the body, RSA for the key.
- A private key is stored in a password-protected PEM and is not put in a repository.
- Encryption does not check whose public key it is: authentication through certificates is needed.

**Next:** how to prove that a message was written by the key owner — digital signatures — is in [module 06](../06-digital-signatures/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Linux security (SSH keys)](../../../linux/modules/16-security/overview.en.md)

## Sources

- [cryptography: RSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/)
- [cryptography: Key serialization](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/serialization/)
- [RFC 8017: PKCS #1](https://www.rfc-editor.org/rfc/rfc8017)
