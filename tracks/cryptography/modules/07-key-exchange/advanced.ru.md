---
title: "Обмен ключами: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Обмен ключами: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Аутентифицированный обмен

Каждая сторона имеет долговременный ключ подписи, а для сеанса создаёт эфемерный ключ обмена и подписывает его. Так устроено в TLS и SSH.

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519, x25519

server_identity = ed25519.Ed25519PrivateKey.generate()
trusted = server_identity.public_key()            # known to the client in advance

client_share = x25519.X25519PrivateKey.generate().public_key().public_bytes_raw()
server_ephemeral = x25519.X25519PrivateKey.generate()
server_share = server_ephemeral.public_key().public_bytes_raw()
signature = server_identity.sign(b"v1|" + client_share + server_share)

def accept(share):
    try:
        trusted.verify(signature, b"v1|" + client_share + share)
        return True
    except InvalidSignature:
        return False

mallory_share = x25519.X25519PrivateKey.generate().public_key().public_bytes_raw()
print(accept(server_share), accept(mallory_share))
```

```text
True False
```

Подписывается не только свой ключ, но и ключ собеседника: старую подпись нельзя повторить в другом сеансе.

## Прямая секретность

**Прямая секретность (forward secrecy)**: кража долговременного ключа не раскрывает ранее записанные сеансы. Её дают эфемерные ключи, которые удаляются после сеанса; долговременный ключ только подписывает.

```python
from cryptography.hazmat.primitives.asymmetric import x25519

def session():
    client, server = x25519.X25519PrivateKey.generate(), x25519.X25519PrivateKey.generate()
    return client.exchange(server.public_key())   # private keys are dropped on return

print(session() != session())
```

```text
True
```

| Схема | Прямая секретность |
|---|---|
| ключ сеанса зашифрован открытым ключом сервера (старый RSA в TLS) | нет |
| статический ECDH с обеих сторон | нет |
| эфемерный ECDH с подписью | да |

## Связывание с транскриптом

В `info` кладут всё, о чём стороны должны быть согласны: версию протокола и оба открытых ключа в фиксированном порядке. Расхождение даст разные ключи, и подмена обнаружится.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def keys(shared, version, client_share, server_share):
    info = b"|".join([version, client_share, server_share])
    return HKDF(hashes.SHA256(), length=32, salt=None, info=info).derive(shared)

shared, c, s = b"\x07" * 32, b"C" * 32, b"S" * 32
print(keys(shared, b"v2", c, s) == keys(shared, b"v2", c, s))
print(keys(shared, b"v2", c, s) == keys(shared, b"v1", c, s))
```

```text
True
False
```

## ECDH на кривых NIST

```python
from cryptography.hazmat.primitives.asymmetric import ec

a = ec.generate_private_key(ec.SECP256R1())
b = ec.generate_private_key(ec.SECP256R1())
print(a.exchange(ec.ECDH(), b.public_key()) == b.exchange(ec.ECDH(), a.public_key()))
```

```text
True
```

## Лучшие практики

- Эфемерные ключи на каждый сеанс.
- Брать готовый протокол: TLS 1.3, SSH, Noise, HPKE.
- Удалять эфемерные ключи и не писать секреты в логи.

## Частые ошибки

- ❌ Подписать только свой эфемерный ключ → ✅ весь транскрипт.
- ❌ Один ключ на оба направления → ✅ раздельные ключи: меньше риск повтора nonce.
- ❌ Переиспользовать «эфемерный» ключ ради скорости → ✅ прямая секретность теряется.

## Сравнение с другими треками

SSH проверяет ключ сервера по `known_hosts`, TLS — по [сертификату](../08-pki-and-certificates/overview.ru.md); обмен ключами в обоих случаях эфемерный.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [NIST SP 800-56A Rev. 3: Key-Establishment Schemes](https://csrc.nist.gov/pubs/sp/800/56/a/r3/final)
- [cryptography: Elliptic curves](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ec/)
- [RFC 5869: HKDF](https://www.rfc-editor.org/rfc/rfc5869)
