---
title: "Упражнения: атаки и типичные ошибки"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: атаки и типичные ошибки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Подсмотренное слово

**Задача:** два сообщения зашифрованы одним потоком. Зная начало первого, восстанови начало второго.

**Ожидаемый результат:**

```text
b'password: '
```

<details><summary>Подсказка</summary>

XOR двух шифротекстов не зависит от ключа.

</details>

<details><summary>Решение</summary>

```python
def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

key = bytes(range(100, 116))
c1 = xor(b"meet me at 18:00", key)
c2 = xor(b"password: s3cr3t", key)

def crib(c1, c2, guess):
    return xor(xor(c1, c2), guess)

print(crib(c1, c2, b"meet me at"))
```

```text
b'password: '
```

Угадывая слова поочерёдно в обоих сообщениях, восстанавливают тексты целиком.

</details>

## 2. 🟡 Нет оракула

**Задача:** переведи «сервер» на AES-GCM и покажи, что на изменение любого байта ответ один.

**Ожидаемый результат:**

```text
{'bad request'}
```

<details><summary>Подсказка</summary>

Лови `InvalidTag`.

</details>

<details><summary>Решение</summary>

```python
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
import os

aead = AESGCM(AESGCM.generate_key(256))

def seal(data):
    nonce = os.urandom(12)
    return nonce + aead.encrypt(nonce, data, None)

def server(blob):
    try:
        aead.decrypt(blob[:12], blob[12:], None)
        return "ok"
    except (InvalidTag, ValueError):
        return "bad request"

blob = seal(b"PIN=4821")
answers = set()
for i in range(len(blob)):
    forged = bytearray(blob)
    forged[i] ^= 1
    answers.add(server(bytes(forged)))
print(answers)
```

```text
{'bad request'}
```

Одинаковый ответ и отказ до разбора открытого текста убирают канал утечки.

</details>

## 3. 🔴 Размер выдаёт символ

**Задача:** найди символы, при которых сжатый ответ самый короткий, и проверь, что верный среди них.

**Ожидаемый результат:**

```text
True
```

<details><summary>Подсказка</summary>

Перебери алфавит.

</details>

<details><summary>Решение</summary>

```python
import zlib

SECRET = b"token=9f3k"
ALPHABET = b"0123456789abcdefghijklmnopqrstuvwxyz"

def length(reflected):
    return len(zlib.compress(SECRET + b"|" + reflected, 9))

def candidates(prefix):
    sizes = {c: length(prefix + bytes([c])) for c in ALPHABET}
    best = min(sizes.values())
    return bytes(c for c, size in sizes.items() if size == best)

print(ord("9") in candidates(b"token="))
```

```text
True
```

Из-за округления до байта кандидатов может быть несколько; настоящие атаки уточняют их дополнительными запросами.

</details>
