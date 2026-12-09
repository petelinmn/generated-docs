---
title: "Обмен ключами: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Обмен ключами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асимметричная криптография](../05-asymmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Двум программам нужен общий ключ шифрования, а между ними — сеть, которую кто-то может прослушивать. Передать ключ открыто нельзя, но можно сделать так, чтобы каждая сторона вычислила его сама.

## Идея на маленьких числах

Есть открытые `p` и `g`. Каждый выбирает секретное число и отправляет `g` в этой степени по модулю `p`.

```python
p, g = 23, 5                 # public
a, b = 6, 15                 # secrets of Alice and Bob
A, B = pow(g, a, p), pow(g, b, p)
print(A, B)
print(pow(B, a, p), pow(A, b, p))
```

```text
8 19
2 2
```

Обе стороны получили `2`. Подслушивающий видит `23, 5, 8, 19`; чтобы найти секрет, ему нужен дискретный логарифм, а для больших чисел это практически невозможно.

## X25519

Современный вариант того же на эллиптической кривой:

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
print(len(alice.public_key().public_bytes_raw()))
print(alice.exchange(bob.public_key()) == bob.exchange(alice.public_key()))
```

```text
32
True
```

## Из секрета — ключи

Результат обмена не используют как ключ напрямую: его пропускают через [HKDF](../04-password-storage/advanced.ru.md), заодно получая отдельный ключ на каждое направление.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
shared = alice.exchange(bob.public_key())

okm = HKDF(hashes.SHA256(), length=64, salt=None, info=b"chat-v1").derive(shared)
client_to_server, server_to_client = okm[:32], okm[32:]
print(len(client_to_server), client_to_server != server_to_client)
```

```text
32 True
```

## Человек посередине

Если открытые значения ничем не подтверждены, атакующий проводит два отдельных обмена и пересылает сообщения, читая их.

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice, bob, mallory = (x25519.X25519PrivateKey.generate() for _ in range(3))

# Mallory replaces both public keys with her own
alice_secret = alice.exchange(mallory.public_key())
bob_secret = bob.exchange(mallory.public_key())

print(alice_secret == mallory.exchange(alice.public_key()))
print(bob_secret == mallory.exchange(bob.public_key()))
print(alice_secret == bob_secret)
```

```text
True
True
False
```

Алиса и Боб считают, что говорят друг с другом, а на деле каждый — с Мэллори.

## Ошибки новичка

- ❌ Использовать общий секрет как ключ AES → ✅ сначала KDF.
- ❌ Считать, что обмен ключами защищает от подмены → ✅ нужна аутентификация.
- ❌ Придумывать свои `p` и `g` → ✅ стандартные группы или X25519.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [cryptography: X25519 key exchange](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/x25519/)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
