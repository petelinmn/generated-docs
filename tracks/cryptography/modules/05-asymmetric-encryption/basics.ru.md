---
title: "Асимметричная криптография: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Асимметричная криптография: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [симметричное шифрование](../03-symmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Симметричному шифрованию нужен общий ключ, и его надо как-то передать. С парой ключей получатель публикует открытый, а отправитель шифрует им, ничего секретного заранее не зная.

## Пара ключей

```python
from cryptography.hazmat.primitives.asymmetric import rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
numbers = private_key.public_key().public_numbers()
print(private_key.key_size, numbers.e, numbers.n.bit_length())
```

```text
2048 65537 2048
```

Открытый ключ вычисляется из закрытого, обратное практически невозможно. Для RSA разумные размеры по умолчанию — 2048 или 4096 бит.

## Шифрование с OAEP

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

a = private_key.public_key().encrypt(b"yes", oaep)
b = private_key.public_key().encrypt(b"yes", oaep)
print(a == b)
print(private_key.decrypt(a, oaep), private_key.decrypt(b, oaep))
```

```text
False
b'yes' b'yes'
```

OAEP добавляет случайность: по шифротексту нельзя угадать, что два сообщения одинаковы.

## Только короткие сообщения

Для RSA-2048 с SHA-256 предел — 190 байт.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

public_key = rsa.generate_private_key(public_exponent=65537, key_size=2048).public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

print(len(public_key.encrypt(bytes(190), oaep)))
try:
    public_key.encrypt(bytes(191), oaep)
except ValueError:
    print("too long")
```

```text
256
too long
```

## Хранение ключей

Закрытый ключ сохраняют зашифрованным паролем, открытый — как есть.

```python
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import rsa

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
pem = key.private_bytes(serialization.Encoding.PEM, serialization.PrivateFormat.PKCS8,
                        serialization.BestAvailableEncryption(b"passphrase"))
public = key.public_key().public_bytes(serialization.Encoding.PEM,
                                       serialization.PublicFormat.SubjectPublicKeyInfo)
print(pem.decode().splitlines()[0])
print(public.decode().splitlines()[0])
restored = serialization.load_pem_private_key(pem, password=b"passphrase")
print(restored.private_numbers() == key.private_numbers())
```

```text
-----BEGIN ENCRYPTED PRIVATE KEY-----
-----BEGIN PUBLIC KEY-----
True
```

## Ошибки новичка

- ❌ Шифровать файл напрямую RSA → ✅ гибридная схема.
- ❌ Класть закрытый ключ в репозиторий → ✅ хранилище секретов.
- ❌ Считать, что раз ключ открытый, его можно брать откуда угодно → ✅ проверять подлинность.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность Linux (SSH-ключи)](../../../linux/modules/16-security/overview.ru.md)

## Источники

- [cryptography: RSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/)
- [cryptography: Key serialization](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/serialization/)
- [RFC 8017: PKCS #1](https://www.rfc-editor.org/rfc/rfc8017)
