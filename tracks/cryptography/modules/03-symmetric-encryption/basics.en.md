---
title: "Symmetric encryption: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Symmetric encryption: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cryptography basics](../01-crypto-basics/basics.en.md), `pip install cryptography` · **Time:** ~1 h

## What this module is about

[Module 01](../01-crypto-basics/basics.en.md) showed that encryption hides data, and [module 02](../02-hashes-and-mac/basics.en.md) that integrity needs a key. Symmetric encryption joins both tasks: one key both hides the data and protects it from substitution. By the end of the module the reader can:

- encrypt and decrypt data with AES-GCM, ChaCha20-Poly1305 and Fernet;
- explain why a nonce and an authentication tag are needed;
- bind a ciphertext to a context through associated data;
- avoid nonce reuse.

## The model: a safe with one key and a seal

**Symmetric encryption** uses the same key to encrypt and decrypt. The analogy is a safe: whoever has the key puts things in and takes them out, and without the key the contents are useless. Modern modes are called **AEAD** (authenticated encryption with associated data): they not only hide the text but also add an **authentication tag** — a seal that breaks on any change. A **nonce** (number used once) is a one-time number mixed into every encryption so that equal texts give different ciphertexts; it need not be hidden but must not be repeated under one key. **Associated data** is open information (a user id, a version) that takes part in the tag but is not encrypted.

```mermaid
flowchart LR
  K["key"] --> E["AES-GCM"]
  N["nonce (fresh)"] --> E
  P["plaintext"] --> E
  A["associated data"] --> E
  E --> C["ciphertext + tag"]
```

## Why it matters

A file, a backup or a database field must be stored so that without the key it is useless.

## AES-GCM

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
box = AESGCM(key)
nonce = os.urandom(12)
sealed = box.encrypt(nonce, b"balance=100", None)

tampered = bytes([sealed[0] ^ 1]) + sealed[1:]
try:
    box.decrypt(nonce, tampered, None)
except InvalidTag:
    print("InvalidTag")
print(box.decrypt(nonce, sealed, None))
```

```text
InvalidTag
b'balance=100'
```

One bit changed, and decryption rejects the whole message.

Decryption needs the key, the nonce and the ciphertext. The nonce is stored next to the ciphertext, the key apart.

## ChaCha20-Poly1305

The same interface, a different cipher; it is fast where there is no hardware AES support.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import ChaCha20Poly1305

box = ChaCha20Poly1305(ChaCha20Poly1305.generate_key())
nonce = os.urandom(12)
print(box.decrypt(nonce, box.encrypt(nonce, b"hi", None), None))
```

```text
b'hi'
```

## Fernet: everything already chosen

```python
from cryptography.fernet import Fernet, InvalidToken

f = Fernet(Fernet.generate_key())
token = f.encrypt(b"secret")
print(f.decrypt(token))
try:
    Fernet(Fernet.generate_key()).decrypt(token)
except InvalidToken:
    print("InvalidToken")
```

```text
b'secret'
InvalidToken
```

The library takes care of the nonce and the format.

## Beginner mistakes

- ❌ Using a password as a key → ✅ a key from `generate_key`, and from a password only through a key derivation function.
- ❌ One nonce for all messages → ✅ a new one for each.
- ❌ The key next to the encrypted data → ✅ store it apart.

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library are needed: `pip install cryptography`. The example runs with `python app.py`.

## A scenario: encrypting user records

A service stores users' payment fields encrypted. Each record is encrypted with AES-GCM and a fresh nonce, and the user id is passed as associated data: it is not encrypted but takes part in authentication. Then it is shown what happens if a nonce is repeated.

`app.py`:

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
box = AESGCM(key)

def seal(user_id, text):
    nonce = os.urandom(12)
    # user id is authenticated but not encrypted
    return nonce + box.encrypt(nonce, text.encode(), user_id.encode())

def open_(user_id, blob):
    return box.decrypt(blob[:12], blob[12:], user_id.encode()).decode()

blob = seal("alice", "card=4111")
print("overhead:", len(blob) - len("card=4111"), "bytes")
print("alice reads:", open_("alice", blob))
try:
    open_("bob", blob)
except InvalidTag:
    print("bob with alice's blob: InvalidTag")

print("same text, two seals differ:", seal("alice", "x") != seal("alice", "x"))
print("1000 random nonces unique:", len({os.urandom(12) for _ in range(1000)}) == 1000)

# nonce reuse: same key and nonce for two messages
n = bytes(12)
p1, p2 = b"pay 100 to alice", b"pay 999 to mallo"
c1 = box.encrypt(n, p1, None)[:len(p1)]
c2 = box.encrypt(n, p2, None)[:len(p2)]
x_c = bytes(a ^ b for a, b in zip(c1, c2))
x_p = bytes(a ^ b for a, b in zip(p1, p2))
print("c1 xor c2 == p1 xor p2:", x_c == x_p)
# knowing p1 gives p2 without the key
guess = bytes(a ^ b for a, b in zip(x_c, p1))
print("p2 recovered without key:", guess)
```

```text
overhead: 28 bytes
alice reads: card=4111
bob with alice's blob: InvalidTag
same text, two seals differ: True
1000 random nonces unique: True
c1 xor c2 == p1 xor p2: True
p2 recovered without key: b'pay 999 to mallo'
```

### Walkthrough

- The overhead is 28 bytes: 12 bytes of nonce and 16 bytes of the authentication tag. It does not depend on the text length.
- Alice reads her record. The same ciphertext given with the id `bob` is rejected (`InvalidTag`): the record cannot be moved into another row of the database because the associated data did not match.
- Two records of the same text differ (`True`): a random nonce is taken each time. 1000 random 12-byte values did not repeat — with random choice the chance of a match is small, but for a very large number of messages under one key it is taken into account (see the advanced theory).
- When the pair “key + nonce” is repeated, the result `c1 xor c2 == p1 xor p2` is `True`: the key stream is the same and cancels in the sum. Knowing one plaintext (`pay 100 to alice`), the adversary got the second one without the key: `pay 999 to mallo`. So a nonce must not be fixed in code; `bytes(12)` is used here only to show the mistake.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| encrypting database fields, files, backups | AES-GCM, ChaCha20-Poly1305 | home-made schemes |
| simple token protection without choosing parameters | Fernet | raw AES without authentication |
| no hardware AES support (weak devices) | ChaCha20-Poly1305 | AES without hardware acceleration |
| the key is a human's password | key derivation from a password ([module 04](../04-password-storage/overview.en.md)) | a password directly as a key |
| two sides have no shared key | an asymmetric scheme ([module 05](../05-asymmetric-encryption/overview.en.md)) | sending the key in the open |
| only integrity is needed | HMAC ([module 02](../02-hashes-and-mac/basics.en.md)) | encryption without need |

Comparison with analogues: In communication protocols symmetric encryption protects the data stream itself, and the key is agreed with asymmetric methods ([TLS](../09-tls/overview.en.md)). In databases and the cloud the key is stored apart from the data ([key management](../10-key-management/overview.en.md)). Fernet is more convenient but fixes the format and algorithms; AES-GCM gives control over the nonce and associated data; ChaCha20-Poly1305 is faster on devices without AES acceleration. Modes without authentication (for example CBC without a MAC) allow substitution and are not used in new systems.

## Try it yourself

1. Remove `user_id` from the associated data (pass `None` in both `seal` and `open_`). Can `bob` open Alice's record?
2. Replace `AESGCM` with `ChaCha20Poly1305`. Does the overhead change?
3. Flip one bit in `blob[20]` and decrypt. What happens?

<details>
<summary>Answers</summary>

1. Yes: the associated data is empty, there is no binding to the user, and decryption passes. Associated data protects exactly from moving a record into a foreign context.
2. No: ChaCha20-Poly1305 has the same 12-byte nonce and 16-byte tag, 28 bytes in total. The `encrypt`/`decrypt` interface of the two classes is the same.
3. `InvalidTag`: any change of the ciphertext or the tag breaks the check, and decryption rejects the whole message without returning partial text.

</details>

## Summary

- One key encrypts and decrypts; modern modes (AEAD) also check authenticity by a tag.
- A nonce is fresh for every message and stored beside the ciphertext; reuse under one key reveals data.
- Associated data binds a ciphertext to a context without encrypting it.
- For typical tasks AES-GCM or ChaCha20-Poly1305 are taken; Fernet — when parameters need not be chosen.
- A password is not used as a key; the key is stored apart from the data.

**Next:** how to store passwords safely and derive a key from a password is in [module 04](../04-password-storage/basics.en.md).

## Related materials

- [Python packages and uv](../../../python/modules/04-modules-and-packages/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [cryptography: Fernet](https://cryptography.io/en/latest/fernet/)
