---
title: "Цифровые подписи"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 06-digital-signatures
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Цифровые подписи

🌐 **Русский** · [English](overview.en.md)

## Коротко

Цифровая подпись создаётся закрытым ключом и проверяется открытым. Она доказывает, что сообщение подписал владелец ключа и что с тех пор оно не менялось. В отличие от [MAC](../02-hashes-and-mac/overview.ru.md), проверяющему не нужен секрет, а значит, он не может подделать подпись. Подписи стоят за сертификатами, обновлениями программ, токенами и коммитами.

## Ключевые идеи

- Подписывает закрытый ключ, проверяет открытый.
- Подпись не скрывает содержимое.
- Ed25519 — простой выбор по умолчанию; RSA-PSS и ECDSA — для совместимости.
- Проверка либо молча проходит, либо бросает исключение.
- Подпись надёжна ровно настолько, насколько доверен открытый ключ.
- Подписывать нужно точные байты и нужный контекст.
- Алгоритм проверки выбирает получатель, а не подписанные данные.

## Минимальный пример

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

private_key = ed25519.Ed25519PrivateKey.generate()
public_key = private_key.public_key()

signature = private_key.sign(b"release 1.4.0")
print(len(signature))
public_key.verify(signature, b"release 1.4.0")
try:
    public_key.verify(signature, b"release 1.4.1")
except InvalidSignature:
    print("tampered")
```

```text
64
tampered
```

## Когда применять, а когда нет

- ✅ Проверяющих много или им нельзя доверить секрет.
- ✅ Нужно доказать происхождение: релизы, обновления, документы, токены между сервисами.
- ❌ Обе стороны — один и тот же сервис: [HMAC](../02-hashes-and-mac/overview.ru.md) проще и быстрее.
- ❌ Нужна секретность: это задача [шифрования](../05-asymmetric-encryption/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подпись и проверка, Ed25519, отличие от MAC |
| [2. Продвинутая теория](advanced.ru.md) | RSA-PSS, ECDSA, подпись файлов и токенов |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 06-digital-signatures level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 06-digital-signatures level 6` |

## Связанные материалы

- Пререквизиты: [02 · Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md), [05 · Асимметричная криптография](../05-asymmetric-encryption/overview.ru.md)
- Дальше: [07 · Обмен ключами](../07-key-exchange/overview.ru.md)
- Подпись артефактов: [безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md), [безопасность Docker](../../../docker/modules/13-security-deep-dive/overview.ru.md)
- [Идентификация · Токены и JWT](../../../identity/modules/04-tokens-and-jwt/overview.ru.md)
- [Византийские сбои](../../../distributed-systems/modules/15-byzantine-faults/overview.ru.md)
