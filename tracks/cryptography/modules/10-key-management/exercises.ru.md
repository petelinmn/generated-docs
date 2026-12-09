---
title: "Упражнения: управление ключами"
lang: ru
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

# Упражнения: управление ключами

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Массовое перешифрование

**Задача:** перешифруй записи на новый ключ так, чтобы они читались только им.

**Ожидаемый результат:**

```text
[b'0', b'1', b'2']
```

<details><summary>Подсказка</summary>

`MultiFernet.rotate`.

</details>

<details><summary>Решение</summary>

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

В настоящей системе это фоновая задача: порциями, с возобновлением и учётом прогресса.

</details>

## 2. 🟡 Состояния ключа

**Задача:** реализуй переходы и разрешённые операции.

**Ожидаемый результат:**

```text
False True
deactivated -> active
```

<details><summary>Подсказка</summary>

Словарь разрешённых переходов.

</details>

<details><summary>Решение</summary>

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

Запрет возврата из деактивированного состояния в активное — часть модели. Модель здесь упрощена: без `suspended`.

</details>

## 3. 🔴 Мини-KMS

**Задача:** сделай `wrap`, `unwrap` и ротацию версий.

**Ожидаемый результат:**

```text
0 1 True
```

<details><summary>Подсказка</summary>

Номер версии в первом байте.

</details>

<details><summary>Решение</summary>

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

Настоящий KMS добавляет к этому проверку прав, журнал и защиту самих ключей.

</details>
