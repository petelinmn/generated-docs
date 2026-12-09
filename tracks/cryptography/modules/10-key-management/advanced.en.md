---
title: "Key management: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key management: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Envelope encryption

Every object is encrypted with its own data key (DEK), and the DEK with a key encryption key (KEK) that never leaves the KMS. The wrapped DEK is stored next to the object.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
from cryptography.hazmat.primitives.keywrap import aes_key_unwrap, aes_key_wrap

kek = os.urandom(32)                       # lives in the KMS, never next to the data

def encrypt(data):
    dek, nonce = os.urandom(32), os.urandom(12)
    return aes_key_wrap(kek, dek), nonce, AESGCM(dek).encrypt(nonce, data, None)

def decrypt(wrapped, nonce, body, key=kek):
    return AESGCM(aes_key_unwrap(key, wrapped)).decrypt(nonce, body, None)

wrapped, nonce, body = encrypt(b"medical record")
print(len(wrapped), decrypt(wrapped, nonce, body))

new_kek = os.urandom(32)                   # rotation touches only the wrapped key
rewrapped = aes_key_wrap(new_kek, aes_key_unwrap(kek, wrapped))
print(decrypt(rewrapped, nonce, body, new_kek))
```

```text
40 b'medical record'
b'medical record'
```

Benefits: large data is not sent to the KMS, rotating the KEK does not require re-encrypting data, a leaked DEK opens one object.

## KMS and HSM

An **HSM** is a device inside which a key is created and used but cannot be extracted. A **KMS** is a service over such storage: an API to encrypt, sign and unwrap keys, access rights and logging. The application authenticates with its own identity (managed identity, IAM role), not with yet another secret.

## Key separation

Independent keys per purpose and tenant are derived from a master secret.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def subkey(master, tenant, purpose):
    info = f"{purpose}/{tenant}".encode()
    return HKDF(hashes.SHA256(), 32, None, info).derive(master)

master = bytes(32)
keys = {subkey(master, t, p) for t in ("acme", "globex") for p in ("db", "files")}
print(len(keys))
```

```text
4
```

## Crypto-shredding

If each user's data is encrypted with their own key, deleting the key makes every copy unreadable, backups included.

```python
from cryptography.fernet import Fernet

user_keys = {"alice": Fernet.generate_key(), "bob": Fernet.generate_key()}
backup = {user: Fernet(key).encrypt(f"data of {user}".encode()) for user, key in user_keys.items()}

del user_keys["alice"]                     # "erase" alice, including every backup copy
for user, token in backup.items():
    key = user_keys.get(user)
    print(user, Fernet(key).decrypt(token) if key else "unrecoverable")
```

```text
alice unrecoverable
bob b'data of bob'
```

## Compromise

The steps: stop encrypting and signing with the key, issue a new one, re-encrypt the data, review the access log, revoke certificates and tokens. Re-encryption does not restore secrecy to copies already stolen.

## Best practices

- Exercise rotation regularly, not for the first time after an incident.
- Separate duties: managing a key and using it are different roles.
- Enable protection against accidental key deletion (soft delete, a delay).
- Scan the repository for secrets automatically.

## Common mistakes

- ❌ A DEK stored in clear next to the data → ✅ only wrapped.
- ❌ The old key version deleted right after rotation → ✅ first make sure nothing is encrypted with it.
- ❌ A secret in command line arguments → ✅ it is visible in the process list.

## Comparison with other tracks

A Kubernetes `Secret` by default only encodes the value in Base64; encryption in etcd is configured separately.

## Related materials

- Next: [expert theory](expert.en.md)
- [Security in Kubernetes](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Azure Key Vault: overview](https://learn.microsoft.com/en-us/azure/key-vault/general/overview)
- [AWS KMS: cryptography essentials](https://docs.aws.amazon.com/kms/latest/developerguide/kms-cryptography.html)
- [cryptography: Key wrapping](https://cryptography.io/en/latest/hazmat/primitives/keywrap/)
- [Kubernetes: Encrypting data at rest](https://kubernetes.io/docs/tasks/administer-cluster/encrypt-data/)
