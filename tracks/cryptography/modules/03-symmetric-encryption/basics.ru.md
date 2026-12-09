---
title: "Симметричное шифрование: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Симметричное шифрование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы криптографии](../01-crypto-basics/basics.ru.md), `pip install cryptography` · **Время:** ~1 ч

## Зачем это нужно

Файл, резервную копию или поле базы нужно хранить так, чтобы без ключа они были бесполезны.

## AES-GCM

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
box = AESGCM(key)
nonce = os.urandom(12)
sealed = box.encrypt(nonce, b"balance=100", None)

tampered = bytes([sealed[0] ^ 1]) + sealed[1:]
try:
    box.decrypt(nonce, tampered, None)
except InvalidTag:
    print("InvalidTag")
print(box.decrypt(nonce, sealed, None))
```

```text
InvalidTag
b'balance=100'
```

Изменён один бит — расшифрование отвергает всё сообщение.

Для расшифровки нужны ключ, nonce и шифротекст. Nonce хранят рядом с шифротекстом, ключ — отдельно.

## ChaCha20-Poly1305

Тот же интерфейс, другой шифр; он быстр там, где нет аппаратной поддержки AES.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import ChaCha20Poly1305

box = ChaCha20Poly1305(ChaCha20Poly1305.generate_key())
nonce = os.urandom(12)
print(box.decrypt(nonce, box.encrypt(nonce, b"hi", None), None))
```

```text
b'hi'
```

## Fernet: всё уже выбрано

```python
from cryptography.fernet import Fernet, InvalidToken

f = Fernet(Fernet.generate_key())
token = f.encrypt(b"secret")
print(f.decrypt(token))
try:
    Fernet(Fernet.generate_key()).decrypt(token)
except InvalidToken:
    print("InvalidToken")
```

```text
b'secret'
InvalidToken
```

Nonce и формат библиотека берёт на себя.

## Ошибки новичка

- ❌ Использовать пароль как ключ → ✅ ключ из `generate_key`, а из пароля — только через функцию вывода ключа.
- ❌ Один nonce на все сообщения → ✅ новый на каждое.
- ❌ Ключ рядом с зашифрованными данными → ✅ хранить отдельно.

## Связанные материалы

- [Пакеты Python и uv](../../../python/modules/04-modules-and-packages/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [cryptography: Fernet](https://cryptography.io/en/latest/fernet/)
