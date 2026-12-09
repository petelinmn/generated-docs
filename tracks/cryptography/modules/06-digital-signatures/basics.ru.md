---
title: "Цифровые подписи: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Цифровые подписи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асимметричная криптография](../05-asymmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Вы скачали обновление. Хеш рядом с файлом не поможет: кто подменил файл, подменит и хеш. Подпись проверяется открытым ключом издателя, который у вас уже есть, и без закрытого ключа её не создать.

## Подпись и проверка

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

publisher = ed25519.Ed25519PrivateKey.generate()
trusted = publisher.public_key()

def is_authentic(public_key, data, signature):
    try:
        public_key.verify(signature, data)
        return True
    except InvalidSignature:
        return False

data = b"installer bytes"
signature = publisher.sign(data)
forger = ed25519.Ed25519PrivateKey.generate()
print(is_authentic(trusted, data, signature))
print(is_authentic(trusted, data + b"!", signature))
print(is_authentic(trusted, data, forger.sign(data)))
```

```text
True
False
False
```

## Что подпись гарантирует и чего нет

| Гарантирует | Не гарантирует |
|---|---|
| подписал владелец закрытого ключа | что владелец тот, за кого себя выдаёт |
| данные не менялись | секретность данных |
| подписавшему труднее отрицать авторство | что сообщение свежее, а не повторено |

## Подпись или MAC

| | HMAC | Подпись |
|---|---|---|
| Ключи | один общий | пара |
| Кто может создать | любой, кто проверяет | только владелец закрытого ключа |
| Размер для SHA-256 / Ed25519 | 32 байта | 64 байта |
| Скорость | быстрее | медленнее |

## Ошибки новичка

- ❌ Брать открытый ключ из того же архива, что и подпись → ✅ доверенный ключ получают заранее.
- ❌ Проверять подпись после использования данных → ✅ сначала проверка.
- ❌ Ловить исключение и продолжать → ✅ отказ при любой ошибке проверки.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

- [cryptography: Ed25519 signing](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ed25519/)
- [RFC 8032: EdDSA](https://www.rfc-editor.org/rfc/rfc8032)
