---
title: "Key management: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [symmetric encryption](../03-symmetric-encryption/basics.en.md) · **Time:** ~1 h

## Why it matters

The question "where is the key and who can read it" matters more than choosing between AES-128 and AES-256.

## Lifecycle

```mermaid
flowchart LR
    G["Generate"] --> S["Store"] --> U["Use"] --> R["Rotate"] --> D["Destroy"]
```

Keys are created only with a cryptographic generator, and from passwords only with a [slow function](../04-password-storage/overview.en.md).

## Where to store

| Place | Verdict |
|---|---|
| in code or a repository | never |
| a file next to the data | barely protects |
| an environment variable | acceptable, but visible to the process and often ends up in diagnostics |
| a secret store | good: access by identity, logging |
| KMS or HSM | best: the key never leaves the store |

## Rotation

New data is encrypted with the new key, old data stays readable until re-encrypted.

```python
from cryptography.fernet import Fernet, InvalidToken, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt(b"card 4242")

ring = MultiFernet([new, old])        # encrypts with the first, decrypts with any
rotated = ring.rotate(token)
print(ring.decrypt(token), new.decrypt(rotated))
try:
    old.decrypt(rotated)
except InvalidToken:
    print("old key cannot read rotated data")
```

```text
b'card 4242' b'card 4242'
old key cannot read rotated data
```

## Key identifier

To know what to decrypt with, the key number is stored next to the ciphertext and protected as AEAD associated data.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

KEYS = {1: AESGCM.generate_key(256), 2: AESGCM.generate_key(256)}
CURRENT = 2

def seal(data, key_id=CURRENT):
    header, nonce = bytes([key_id]), os.urandom(12)
    return header + nonce + AESGCM(KEYS[key_id]).encrypt(nonce, data, header)

def unseal(blob):
    header, nonce, body = blob[:1], blob[1:13], blob[13:]
    return AESGCM(KEYS[header[0]]).decrypt(nonce, body, header)

records = [seal(b"before rotation", key_id=1), seal(b"after rotation")]
print([unseal(r) for r in records])
```

```text
[b'before rotation', b'after rotation']
```

## Beginner mistakes

- ❌ A key in `appsettings.json` in git → ✅ a secret store; replace a leaked key, do not merely remove it from history.
- ❌ One key for everything → ✅ a separate one per purpose and environment.
- ❌ No backup of the master key → ✅ a recovery plan that has been tested.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

- [cryptography: Fernet and MultiFernet](https://cryptography.io/en/latest/fernet/)
- [OWASP: Key Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Key_Management_Cheat_Sheet.html)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
