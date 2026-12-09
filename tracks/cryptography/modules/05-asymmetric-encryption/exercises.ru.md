---
title: "Упражнения: асимметричная криптография"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: асимметричная криптография

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Отпечаток ключа

**Задача:** напиши функцию отпечатка открытого ключа и проверь, что она даёт одно и то же для ключа и его PEM-копии, а для другого ключа — другое.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Хешируй DER в формате `SubjectPublicKeyInfo`.

</details>

<details><summary>Решение</summary>

```python
import hashlib
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import x25519

def fingerprint(public_key):
    der = public_key.public_bytes(serialization.Encoding.DER,
                                  serialization.PublicFormat.SubjectPublicKeyInfo)
    return hashlib.sha256(der).hexdigest()

key = x25519.X25519PrivateKey.generate().public_key()
pem = key.public_bytes(serialization.Encoding.PEM, serialization.PublicFormat.SubjectPublicKeyInfo)
other = x25519.X25519PrivateKey.generate().public_key()
print(fingerprint(key) == fingerprint(serialization.load_pem_public_key(pem)),
      fingerprint(key) == fingerprint(other))
```

```text
True False
```

Отпечаток считают от канонического двоичного представления, а не от текста PEM с его переносами строк.

</details>

## 2. 🟡 Несколько получателей

**Задача:** зашифруй данные один раз так, чтобы любой из двух получателей мог их прочитать.

**Ожидаемый результат:**

```text
b'quarterly report'
b'quarterly report'
```

<details><summary>Подсказка</summary>

Один ключ данных, обёрнутый HPKE для каждого.

</details>

<details><summary>Решение</summary>

```python
import os
from cryptography.hazmat.primitives import hpke
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

suite = hpke.Suite(hpke.KEM.X25519, hpke.KDF.HKDF_SHA256, hpke.AEAD.AES_128_GCM)

def seal(public_keys, data):
    key, nonce = AESGCM.generate_key(256), os.urandom(12)
    wrapped = {name: suite.encrypt(key, pk, info=name.encode()) for name, pk in public_keys.items()}
    return wrapped, nonce, AESGCM(key).encrypt(nonce, data, None)

def unseal(name, private_key, wrapped, nonce, body):
    key = suite.decrypt(wrapped[name], private_key, info=name.encode())
    return AESGCM(key).decrypt(nonce, body, None)

people = {n: x25519.X25519PrivateKey.generate() for n in ("alice", "bob")}
box = seal({n: k.public_key() for n, k in people.items()}, b"quarterly report")
for name, private_key in people.items():
    print(unseal(name, private_key, *box))
```

```text
b'quarterly report'
b'quarterly report'
```

Чтобы отозвать доступ к уже отданной копии, удаления обёртки мало: получатель мог сохранить ключ данных.

</details>

## 3. 🔴 Сломай «учебный» RSA

**Задача:** по открытому ключу `(n=3233, e=17)` и шифротексту `2790` найди открытый текст без `d`.

**Ожидаемый результат:**

```text
61 53 65
```

<details><summary>Подсказка</summary>

Модуль крошечный: переберите делители.

</details>

<details><summary>Решение</summary>

```python
def crack(n, e, c):
    p = next(i for i in range(2, n) if n % i == 0)
    q = n // p
    d = pow(e, -1, (p - 1) * (q - 1))
    return max(p, q), min(p, q), pow(c, d, n)

print(*crack(3233, 17, 2790))
```

```text
61 53 65
```

Вся защита — трудность разложения. Для модуля в 2048 бит такой перебор неосуществим.

</details>
