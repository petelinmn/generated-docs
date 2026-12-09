---
title: "Асимметричная криптография: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Асимметричная криптография: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Эллиптические кривые

Криптография на эллиптических кривых (ECC) опирается на другую трудную задачу, и ключи получаются гораздо короче:

```python
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import ec, rsa, x25519

def spki_size(private_key):
    return len(private_key.public_key().public_bytes(
        serialization.Encoding.DER, serialization.PublicFormat.SubjectPublicKeyInfo))

print("RSA-3072:", spki_size(rsa.generate_private_key(public_exponent=65537, key_size=3072)))
print("P-256:   ", spki_size(ec.generate_private_key(ec.SECP256R1())))
print("X25519:  ", spki_size(x25519.X25519PrivateKey.generate()))
```

```text
RSA-3072: 422
P-256:    91
X25519:   44
```

Все три дают примерно 128 бит стойкости. У ключей на кривых нет метода «зашифровать»: ими договариваются о [общем секрете](../07-key-exchange/overview.ru.md) (ECDH) или подписывают.

## Гибридное шифрование

1. Сгенерировать случайный симметричный ключ.
2. Зашифровать им данные ([AEAD](../03-symmetric-encryption/overview.ru.md)).
3. Зашифровать этот ключ открытым ключом получателя.

```python
import os
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

OAEP = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

def seal(public_key, data):
    key, nonce = AESGCM.generate_key(256), os.urandom(12)
    return public_key.encrypt(key, OAEP), nonce, AESGCM(key).encrypt(nonce, data, None)

def unseal(private_key, wrapped, nonce, body):
    return AESGCM(private_key.decrypt(wrapped, OAEP)).decrypt(nonce, body, None)

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
parts = seal(key.public_key(), b"x" * 100_000)
print([len(p) for p in parts])
print(len(unseal(key, *parts)))
```

```text
[256, 12, 100016]
100000
```

Несколько получателей — один шифротекст данных и по обёрнутому ключу на каждого.

## HPKE

HPKE (Hybrid Public Key Encryption, RFC 9180) собирает обмен ключами, вывод ключа и AEAD в один стандартный вызов:

```python
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives import hpke
from cryptography.hazmat.primitives.asymmetric import x25519

suite = hpke.Suite(hpke.KEM.X25519, hpke.KDF.HKDF_SHA256, hpke.AEAD.AES_128_GCM)
private_key = x25519.X25519PrivateKey.generate()

ciphertext = suite.encrypt(b"x" * 1000, private_key.public_key(), info=b"backup-v1")
print(len(ciphertext))
print(len(suite.decrypt(ciphertext, private_key, info=b"backup-v1")))
try:
    suite.decrypt(ciphertext, private_key, info=b"other")
except InvalidTag:
    print("wrong context")
```

```text
1048
1000
wrong context
```

Накладные расходы здесь — 32 байта одноразового открытого ключа и 16 байт тега.

## Подлинность открытого ключа

Если атакующий подменит открытый ключ своим, вы зашифруете для него. Способы проверки: сертификаты (PKI), сверка отпечатка по другому каналу, закрепление ключа при первом использовании (как в SSH).

```python
import hashlib
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import x25519

public_key = x25519.X25519PrivateKey.from_private_bytes(bytes(range(32))).public_key()
der = public_key.public_bytes(serialization.Encoding.DER, serialization.PublicFormat.SubjectPublicKeyInfo)
print(hashlib.sha256(der).hexdigest()[:32])
```

```text
c30703c0c265fc4a73267bf1ca5e77ff
```

## Лучшие практики

- Для нового кода брать HPKE или готовый инструмент, а не собирать гибрид вручную.
- Разные пары ключей для шифрования и подписи.
- Хранить рядом с шифротекстом идентификатор ключа, чтобы ключи можно было менять.

## Частые ошибки

- ❌ PKCS#1 v1.5 для шифрования → ✅ OAEP.
- ❌ Считать расшифрованное сообщение подлинным → ✅ зашифровать мог любой; нужна [подпись](../06-digital-signatures/overview.ru.md).
- ❌ Один и тот же ключ на всех клиентов → ✅ пара на каждого владельца.

## Сравнение с другими треками

TLS и SSH используют асимметричные ключи для аутентификации и договора о ключе, а трафик шифруют симметрично.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Безопасность в Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [RFC 9180: HPKE](https://www.rfc-editor.org/rfc/rfc9180)
- [cryptography: HPKE](https://cryptography.io/en/latest/hazmat/primitives/hpke/)
- [cryptography: Elliptic curves](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ec/)
- [cryptography: X25519](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/x25519/)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
