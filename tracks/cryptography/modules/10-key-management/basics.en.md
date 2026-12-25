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
status: draft
updated: 2026-12-24
---

# Key management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [symmetric encryption](../03-symmetric-encryption/basics.en.md) · **Time:** ~1 h

## What this module is about

The previous modules gave algorithms: [encryption](../03-symmetric-encryption/basics.en.md), [signatures](../06-digital-signatures/basics.en.md), [TLS](../09-tls/basics.en.md). Their strength is determined by where the keys lie and who can read them. By the end of the module the reader can:

- describe the lifecycle of a key and choose a place to store it;
- change a key without stopping the service;
- apply envelope encryption with a master key and data keys;
- store a key identifier beside the data.

## The model: a bunch of keys in a safe

Keys are the most valuable and the most vulnerable element: the algorithm is open, the secret is only the key. The **key lifecycle** — creation, storage, use, rotation, destruction. **Rotation** is replacing a key with a new one on a schedule or after a leak; old data stays readable until it is re-encrypted. So that rotation does not require re-encrypting terabytes, **envelope encryption** is used: data is encrypted with a data key (**DEK**), which is stored beside it, encrypted with a master key (**KEK**); the KEK lives in a **KMS** (key management service) or an **HSM** (hardware security module) and does not leave it: the application asks “wrap” and “unwrap”. The analogy is keys to rooms in a common safe: each room is opened by its own key, and the safe by the master one.

```mermaid
flowchart LR
  P["record"] -->|DEK| C["ciphertext"]
  D["DEK"] -->|KEK| W["wrapped DEK"]
  K["KMS / HSM<br/>(KEK never leaves)"] --> W
  C --- R["storage: ciphertext + wrapped DEK + KEK number"]
  W --- R
```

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

## Preparation for the scenario

Python 3.12 or newer and the `cryptography` library (`pip install cryptography`) are needed. Run: `python app.py`. The dictionary `KMS` replaces an external key store; in a real store the key material is not available to the application code.

## A scenario: envelope encryption and master key rotation

The service encrypts each record with its own data encryption key (DEK) and keeps the DEK beside it, encrypted with a master key (key encryption key, KEK) from a “key store” — in the example a dictionary, in reality a KMS or an HSM. The KEK is rotated: only the short DEKs are rewrapped, the data itself is not touched. After the rotation the old KEK is deleted, and then the key of one record is destroyed.

`app.py`:

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

# Key-encryption keys (KEK) live in a "KMS"; data never meets them
KMS = {1: AESGCM.generate_key(256)}
CURRENT = 1

def wrap(dek, kek_id):
    nonce = os.urandom(12)
    return kek_id, nonce + AESGCM(KMS[kek_id]).encrypt(nonce, dek, bytes([kek_id]))

def unwrap(kek_id, wrapped):
    return AESGCM(KMS[kek_id]).decrypt(wrapped[:12], wrapped[12:], bytes([kek_id]))

def store(text):
    """Envelope encryption: a fresh data key per record."""
    dek = AESGCM.generate_key(256)
    nonce = os.urandom(12)
    body = nonce + AESGCM(dek).encrypt(nonce, text.encode(), None)
    return {"kek_id": CURRENT, "wrapped": wrap(dek, CURRENT)[1], "body": body}

def load(rec):
    dek = unwrap(rec["kek_id"], rec["wrapped"])
    return AESGCM(dek).decrypt(rec["body"][:12], rec["body"][12:], None).decode()

db = [store(f"record {i}") for i in range(3)]
print("read:", [load(r) for r in db])
print("data keys differ:", len({r["wrapped"] for r in db}) == 3)

def rotate_kek(db):
    """New KEK: only the small wrapped keys are rewrapped, bodies untouched."""
    global CURRENT
    new_id = max(KMS) + 1
    KMS[new_id] = AESGCM.generate_key(256)
    for r in db:
        dek = unwrap(r["kek_id"], r["wrapped"])
        r["kek_id"], r["wrapped"] = wrap(dek, new_id)
    CURRENT = new_id

bodies_before = [r["body"] for r in db]
sizes = [len(r["wrapped"]) for r in db]
rotate_kek(db)
print("rewrapped bytes per record:", sizes[0])
print("bodies unchanged:", bodies_before == [r["body"] for r in db])
print("now under KEK:", {r["kek_id"] for r in db})
print("read after rotation:", [load(r) for r in db])

# retire the old KEK: nothing needs it any more
del KMS[1]
print("still readable without old KEK:", [load(r) for r in db] == [f"record {i}" for i in range(3)])

# crypto-shredding: destroy one record's wrapped key
victim = db[0]
victim["wrapped"] = bytes(len(victim["wrapped"]))
try:
    load(victim)
except InvalidTag:
    print("shredded record: InvalidTag")
print("others still readable:", [load(r) for r in db[1:]])
```

```text
read: ['record 0', 'record 1', 'record 2']
data keys differ: True
rewrapped bytes per record: 60
bodies unchanged: True
now under KEK: {2}
read after rotation: ['record 0', 'record 1', 'record 2']
still readable without old KEK: True
shredded record: InvalidTag
others still readable: ['record 1', 'record 2']
```

### Walkthrough

- Every record is read, and all records have different DEKs (`True`): compromise of one data key reveals one record.
- The KEK rotation rewrapped 60 bytes per record (12 bytes of nonce, 32 bytes of DEK, 16 bytes of tag), and the bodies of the records did not change (`bodies unchanged: True`). Rotation does not depend on the data volume: millions of records mean millions of short keys, not terabytes of ciphertext.
- After the rotation all records refer to KEK number 2 and are read as before.
- The old KEK is removed from the store, records are still read (`True`): they refer only to the new one. If a record had not been rewrapped, it would be left without a key (`KeyError`), so deletion follows verification.
- A destroyed wrapped key makes the record unreadable (`InvalidTag`), the others work. This is **crypto-shredding**: there is no need to erase the record from all copies and backups, it is enough to destroy its key.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| encrypting database fields and files | envelope encryption, KEK in a KMS | one key for everything |
| application credentials | a secret store with access by identity | a file in a repository |
| changing a key without downtime | a key identifier in the data, `MultiFernet` | a key hard-coded |
| “right to be forgotten”, deletion from backups | crypto-shredding: destroy the record's key | searching for the record in all copies |
| keys for signing certificates | an HSM, an offline root ([module 08](../08-pki-and-certificates/overview.en.md)) | a key on the application server |
| encryption “on the fly” in a channel | [TLS](../09-tls/overview.en.md) | keys in the application itself |

Comparison with analogues: A secret in an environment variable is simplest but visible to the process and diagnostics; a secret store (cloud or own) adds access by identity and an audit log; a KMS and an HSM give the strongest property — the key never leaves the store, and encryption is done by it on request. Envelope encryption reduces the number of calls to the KMS and allows changing the KEK without re-encrypting data. Delivery pipelines ([pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)) and passwords ([module 04](../04-password-storage/overview.en.md)) follow the same rules: a secret does not lie in code.

## Try it yourself

1. Create 10,000 records and run `rotate_kek`. How many bytes are rewrapped and do the bodies change?
2. Delete the key (`del KMS[1]`) before `rotate_kek`. What happens when reading?
3. Use one DEK for all records. What becomes impossible?

<details>
<summary>Answers</summary>

1. About 600 KB of keys (60 bytes per record), and the bodies stay the same: rotation depends on the number of records, not on the data volume.
2. Reading ends with `KeyError`: records refer to KEK number 1, which is not in the store, and the data is lost. An old key is deleted only after all records are rewrapped and checked.
3. Crypto-shredding of a single record: destroying the shared DEK would make all records unreadable, and revealing one DEK would open them all.

</details>

## Summary

- Security is determined by key storage: keys must not be in code and repositories.
- A key goes through a lifecycle: creation, storage, use, rotation, destruction.
- Envelope encryption: data is encrypted by a DEK, and the DEK is protected by a KEK in a KMS or an HSM.
- A key number is stored beside the data so that rotation does not break reading.
- Destroying a record's key makes it unreadable — crypto-shredding.

**Next:** which mistakes are made most often and how they look in code is in [module 11](../11-attacks-and-pitfalls/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

- [cryptography: Fernet and MultiFernet](https://cryptography.io/en/latest/fernet/)
- [OWASP: Key Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Key_Management_Cheat_Sheet.html)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
