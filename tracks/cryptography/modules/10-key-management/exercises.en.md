---
title: "Exercises: key management"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: key management

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Bulk re-encryption

**Task:** re-encrypt records to a new key so that it alone reads them.

**Expected result:**

```text
[b'0', b'1', b'2']
```

<details><summary>Hint</summary>

`MultiFernet.rotate`.

</details>

<details><summary>Solution</summary>

```python
from cryptography.fernet import Fernet, MultiFernet

def reencrypt(records, new_key, old_keys):
    ring = MultiFernet([Fernet(new_key)] + [Fernet(k) for k in old_keys])
    return [ring.rotate(r) for r in records]

old, new = Fernet.generate_key(), Fernet.generate_key()
records = [Fernet(old).encrypt(str(i).encode()) for i in range(3)]
fresh = reencrypt(records, new, [old])
print([Fernet(new).decrypt(r) for r in fresh])
```

```text
[b'0', b'1', b'2']
```

In a real system this is a background job: in batches, resumable, with progress tracking.

</details>

## 2. 🟡 Key states

**Task:** implement the transitions and permitted operations.

**Expected result:**

```text
False True
deactivated -> active
```

<details><summary>Hint</summary>

A dictionary of allowed transitions.

</details>

<details><summary>Solution</summary>

```python
class Key:
    ALLOWED = {"pre-active": {"active"}, "active": {"deactivated", "compromised"},
               "deactivated": {"destroyed", "compromised"}, "compromised": {"destroyed"}, "destroyed": set()}

    def __init__(self):
        self.state = "pre-active"

    def move(self, state):
        if state not in self.ALLOWED[self.state]:
            raise ValueError(f"{self.state} -> {state}")
        self.state = state

    def can(self, operation):
        if operation == "encrypt":
            return self.state == "active"
        return self.state in {"active", "deactivated", "compromised"}

key = Key()
key.move("active")
key.move("deactivated")
print(key.can("encrypt"), key.can("decrypt"))
try:
    key.move("active")
except ValueError as error:
    print(error)
```

```text
False True
deactivated -> active
```

Forbidding a return from deactivated to active is part of the model. The model is simplified here: no `suspended`.

</details>

## 3. 🔴 A mini KMS

**Task:** implement `wrap`, `unwrap` and version rotation.

**Expected result:**

```text
0 1 True
```

<details><summary>Hint</summary>

The version number in the first byte.

</details>

<details><summary>Solution</summary>

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

class Kms:
    def __init__(self):
        self._versions = [AESGCM.generate_key(256)]

    def rotate(self):
        self._versions.append(AESGCM.generate_key(256))

    def wrap(self, dek):
        version, nonce = len(self._versions) - 1, os.urandom(12)
        return bytes([version]) + nonce + AESGCM(self._versions[version]).encrypt(nonce, dek, None)

    def unwrap(self, blob):
        return AESGCM(self._versions[blob[0]]).decrypt(blob[1:13], blob[13:], None)

kms = Kms()
dek = os.urandom(32)
first = kms.wrap(dek)
kms.rotate()
second = kms.wrap(kms.unwrap(first))
print(first[0], second[0], kms.unwrap(second) == dek)
```

```text
0 1 True
```

A real KMS adds access checks, logging and protection of the keys themselves.

</details>
