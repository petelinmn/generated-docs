---
title: "Упражнения: хранение паролей"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: хранение паролей

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Запись в одну строку

**Задача:** закодируй результат PBKDF2 в строку `pbkdf2$итерации$соль$хеш` и проверяй по ней.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Параметры берутся из строки, а не из констант.

</details>

<details><summary>Решение</summary>

```python
import hashlib
import hmac
import os

def make(password, iterations=600_000):
    salt = os.urandom(16)
    digest = hashlib.pbkdf2_hmac("sha256", password.encode(), salt, iterations)
    return f"pbkdf2${iterations}${salt.hex()}${digest.hex()}"

def check(password, record):
    _, iterations, salt, digest = record.split("$")
    candidate = hashlib.pbkdf2_hmac("sha256", password.encode(), bytes.fromhex(salt), int(iterations))
    return hmac.compare_digest(candidate.hex(), digest)

record = make("s3cret")
print(check("s3cret", record), check("secret", record))
```

```text
True False
```

Старые записи проверяются даже после повышения значения по умолчанию.

</details>

## 2. 🟡 Ограничение попыток

**Задача:** блокируй учётную запись на 60 секунд после трёх неудач. Время передавай параметром.

**Ожидаемый результат:**

```text
['fail', 'fail', 'fail', 'locked', 'ok']
```

<details><summary>Подсказка</summary>

Храни число неудач и время окончания блокировки.

</details>

<details><summary>Решение</summary>

```python
class Limiter:
    def __init__(self, attempts=3, lock_seconds=60):
        self.attempts, self.lock_seconds = attempts, lock_seconds
        self.failures, self.locked_until = 0, 0

    def try_login(self, correct, now):
        if now < self.locked_until:
            return "locked"
        if correct:
            self.failures = 0
            return "ok"
        self.failures += 1
        if self.failures >= self.attempts:
            self.failures, self.locked_until = 0, now + self.lock_seconds
        return "fail"

l = Limiter()
events = [(False, 0), (False, 1), (False, 2), (True, 3), (True, 100)]
print([l.try_login(ok, now) for ok, now in events])
```

```text
['fail', 'fail', 'fail', 'locked', 'ok']
```

Блокировка учётной записи позволяет злоумышленнику запирать чужие, поэтому на практике сочетают лимиты по записи и по источнику.

</details>

## 3. 🔴 Ключ из пароля для шифрования

**Задача:** зашифруй данные паролем: сохраняй соль и nonce рядом с шифротекстом.

**Ожидаемый результат:**

```text
b'diary'
wrong password
```

<details><summary>Подсказка</summary>

`hashlib.scrypt` даёт ключ, `AESGCM` шифрует.

</details>

<details><summary>Решение</summary>

```python
import hashlib
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def key_from(password, salt):
    return hashlib.scrypt(password.encode(), salt=salt, n=2**17, r=8, p=1, maxmem=2**28, dklen=32)

def seal(password, data):
    salt, nonce = os.urandom(16), os.urandom(12)
    return salt + nonce + AESGCM(key_from(password, salt)).encrypt(nonce, data, None)

def unseal(password, blob):
    salt, nonce, body = blob[:16], blob[16:28], blob[28:]
    return AESGCM(key_from(password, salt)).decrypt(nonce, body, None)

blob = seal("passphrase", b"diary")
print(unseal("passphrase", blob))
try:
    unseal("guess", blob)
except InvalidTag:
    print("wrong password")
```

```text
b'diary'
wrong password
```

Стойкость ограничена стойкостью пароля: медленная функция лишь удорожает перебор. В настоящем формате сохраняют и параметры.

</details>
