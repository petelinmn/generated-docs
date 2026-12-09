---
title: "Атаки и типичные ошибки: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Атаки и типичные ошибки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [симметричное шифрование](../03-symmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Код с AES-256 может выглядеть правильно, проходить тесты и при этом отдавать открытый текст.

## Повтор nonce

В режимах CTR и GCM шифротекст — это открытый текст XOR поток ключа. Одинаковые ключ и nonce дают одинаковый поток.

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)

def encrypt(data):
    encryptor = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor()
    return encryptor.update(data)

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

c1 = encrypt(b"attack at dawn!!")
c2 = encrypt(b"retreat at noon!")
# knowing one plaintext reveals the other without the key
print(xor(xor(c1, c2), b"attack at dawn!!"))
```

```text
b'retreat at noon!'
```

## ECB показывает структуру

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

encryptor = Cipher(algorithms.AES(bytes(32)), modes.ECB()).encryptor()
data = b"SALARY=100000 $$" * 3 + b"SALARY=999999 $$"
out = encryptor.update(data)
blocks = [out[i:i + 16] for i in range(0, len(out), 16)]
print(len(blocks), len(set(blocks)))
```

```text
4 2
```

Одинаковые блоки открытого текста дают одинаковые блоки шифротекста.

## Подмена без ключа

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)
ct = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor().update(b"pay=0100")
forged = bytearray(ct)
forged[4] ^= ord("0") ^ ord("9")          # no key needed
print(Cipher(algorithms.AES(key), modes.CTR(nonce)).decryptor().update(bytes(forged)))
```

```text
b'pay=9100'
```

[AEAD](../03-symmetric-encryption/overview.ru.md) отверг бы такой шифротекст.

## Слабая случайность

Модуль `random` предсказуем по зерну и по выходам; для секретов — `secrets` и `os.urandom`.

```python
import random
import secrets

def weak_token(seed):
    return random.Random(seed).randbytes(8).hex()

print(weak_token(1700000000) == weak_token(1700000000))     # the "time of login" is guessable
print(len(secrets.token_hex(16)))
```

```text
True
32
```

## Ошибки новичка

- ❌ Постоянный IV «для простоты» → ✅ новый nonce на каждое сообщение.
- ❌ `random` для токенов и ключей → ✅ `secrets`.
- ❌ Свой «шифр» из XOR с паролем → ✅ AEAD из библиотеки.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)

## Источники

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [OWASP: Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)
