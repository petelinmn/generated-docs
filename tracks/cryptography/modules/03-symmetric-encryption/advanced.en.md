---
title: "Symmetric encryption: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Symmetric encryption: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Why not ECB

ECB mode encrypts every block independently, so equal blocks are visible:

```python
import os
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

encryptor = Cipher(algorithms.AES(os.urandom(32)), modes.ECB()).encryptor()
out = encryptor.update(b"A" * 16 + b"A" * 16 + b"B" * 16) + encryptor.finalize()
print(out[:16] == out[16:32], out[:16] == out[32:48])
```

```text
True False
```

## Modes

| Mode | Integrity | Note |
|---|---|---|
| ECB | no | reveals structure, do not use |
| CBC | no | needs a random unpredictable IV, padding and a separate MAC |
| CTR | no | turns a block cipher into a stream cipher |
| GCM | yes | CTR plus authentication |

## Nonce reuse

This is the most dangerous mistake with GCM and ChaCha20-Poly1305: the same "key, nonce" pair gives the same keystream, and the XOR of the ciphertexts reveals the XOR of the messages.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

box = AESGCM(AESGCM.generate_key(128))
nonce = os.urandom(12)                         # reused on purpose
c1 = box.encrypt(nonce, b"attack", None)[:6]
c2 = box.encrypt(nonce, b"defend", None)[:6]
print(xor(c1, c2) == xor(b"attack", b"defend"))
```

```text
True
```

For GCM reuse also makes it possible to forge tags.

## Associated data

AAD binds a ciphertext to its context: one user's record cannot be substituted into another's.

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(256))
nonce = os.urandom(12)
sealed = box.encrypt(nonce, b"salary=100", b"user=1")
try:
    box.decrypt(nonce, sealed, b"user=2")
except InvalidTag:
    print("InvalidTag")
```

```text
InvalidTag
```

## Record format and key rotation

Store the key identifier and the nonce together with the ciphertext:

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

keys = {1: AESGCM.generate_key(256)}

def seal(data, key_id):
    nonce = os.urandom(12)
    header = bytes([key_id])
    return header + nonce + AESGCM(keys[key_id]).encrypt(nonce, data, header)

def unseal(blob):
    header, nonce, body = blob[:1], blob[1:13], blob[13:]
    return AESGCM(keys[header[0]]).decrypt(nonce, body, header)

old = seal(b"v1 data", 1)
keys[2] = AESGCM.generate_key(256)              # rotate
new = seal(b"v2 data", 2)
print(unseal(old), unseal(new))
```

```text
b'v1 data' b'v2 data'
```

The header is passed as AAD, so it cannot be swapped unnoticed.

## Best practices

- AEAD only.
- The encryption function generates the nonce, not the calling code.
- Limit the amount of data per key and change keys.

## Common mistakes

- ❌ A nonce counter that resets after a restart → ✅ persist the state, or use a random nonce with scheduled new keys.
- ❌ Telling the user why decryption failed → ✅ one common error.
- ❌ Compressing a secret together with someone else's data before encryption → ✅ the length gives the content away.

## Comparison with other tracks

In .NET these are the `AesGcm` and `ChaCha20Poly1305` classes: the tag is returned there in a separate buffer rather than appended to the ciphertext.

## Related materials

- Next: [expert theory](expert.en.md)
- [Secrets in Kubernetes](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)

## Sources

- [cryptography: Symmetric encryption modes](https://cryptography.io/en/latest/hazmat/primitives/symmetric-encryption/)
- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [.NET: AesGcm](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm)
