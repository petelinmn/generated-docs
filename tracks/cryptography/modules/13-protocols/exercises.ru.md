---
title: "Упражнения: прикладные протоколы"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: прикладные протоколы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сообщения с храповиком

**Задача:** шифруй каждое сообщение своим ключом из цепочки.

**Ожидаемый результат:**

```text
b'hi'
b'bye'
```

<details><summary>Подсказка</summary>

Обе стороны делают одинаковое число шагов.

</details>

<details><summary>Решение</summary>

```python
import hmac
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

class Chain:
    def __init__(self, root):
        self.key, self.number = root, 0

    def next(self):
        message_key = hmac.digest(self.key, b"\x01", "sha256")
        self.key = hmac.digest(self.key, b"\x02", "sha256")
        nonce = self.number.to_bytes(12, "big")
        self.number += 1
        return AESGCM(message_key), nonce

sender, receiver = Chain(bytes(32)), Chain(bytes(32))
for text in (b"hi", b"bye"):
    aead, nonce = sender.next()
    box = aead.encrypt(nonce, text, None)
    aead, nonce = receiver.next()
    print(aead.decrypt(nonce, box, None))
```

```text
b'hi'
b'bye'
```

Настоящий протокол передаёт номер сообщения и хранит ключи пропущенных, чтобы переживать перестановки.

</details>

## 2. 🟡 Проверка долей

**Задача:** добавь к доле метку, обнаруживающую подмену.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

HMAC от номера и значения.

</details>

<details><summary>Решение</summary>

```python
import hashlib
import hmac

def tag(key, share):
    x, y = share
    return hmac.digest(key, f"{x}:{y}".encode(), "sha256")

def verify(key, share, expected):
    return hmac.compare_digest(tag(key, share), expected)

dealer_key = hashlib.sha256(b"dealer").digest()
share = (2, 110)
issued = tag(dealer_key, share)
print(verify(dealer_key, share, issued), verify(dealer_key, (2, 111), issued))
```

```text
True False
```

Это требует доверия тому, кто раздаёт доли и хранит ключ. Проверяемое разделение секрета обходится без этого.

</details>

## 3. 🔴 Подпись Шнорра

**Задача:** преврати доказательство в подпись сообщения.

**Ожидаемый результат:**

```text
True
```

<details><summary>Подсказка</summary>

Включи сообщение в хеш вызова.

</details>

<details><summary>Решение</summary>

```python
import hashlib
import secrets

p, q, g = 2039, 1019, 4

def challenge(y, t, message):
    return int.from_bytes(hashlib.sha256(f"{y},{t},".encode() + message).digest(), "big") % q

def sign(x, message):
    k = secrets.randbelow(q - 1) + 1
    t = pow(g, k, p)
    return t, (k + challenge(pow(g, x, p), t, message) * x) % q

def verify(y, message, signature):
    t, s = signature
    return pow(g, s, p) == t * pow(y, challenge(y, t, message), p) % p

x = 321
print(verify(pow(g, x, p), b"pay 10", sign(x, b"pay 10")))
```

```text
True
```

Так устроена идея подписей Шнорра и EdDSA. Группа здесь учебная и ничего не защищает.

</details>
