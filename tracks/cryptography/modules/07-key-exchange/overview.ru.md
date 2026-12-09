---
title: "Обмен ключами"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 07-key-exchange
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Обмен ключами

🌐 **Русский** · [English](overview.en.md)

## Коротко

Протокол Диффи — Хеллмана позволяет двум сторонам получить общий секрет по открытому каналу: подслушивающий видит всё, что передано, но секрет вычислить не может. Сегодня это обычно ECDH на кривой X25519. Сам по себе обмен не говорит, с кем вы его проводите, поэтому его всегда соединяют с аутентификацией.

## Ключевые идеи

- Стороны обмениваются только открытыми значениями.
- Сырой общий секрет пропускают через KDF.
- Без аутентификации возможна атака «человек посередине».
- Одноразовые (эфемерные) ключи дают прямую секретность.
- X25519 — выбор по умолчанию.
- Транскрипт обмена связывают с получаемыми ключами и подписью.
- От квантового компьютера защищают гибридные схемы с ML-KEM.

## Минимальный пример

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()

secret_a = alice.exchange(bob.public_key())
secret_b = bob.exchange(alice.public_key())
print(secret_a == secret_b, len(secret_a))
```

```text
True 32
```

## Когда применять, а когда нет

- ✅ Нужно установить сеансовые ключи между двумя участниками на связи.
- ✅ Нужна прямая секретность.
- ❌ Получатель не в сети и нужно просто зашифровать для него: удобнее [HPKE](../05-asymmetric-encryption/overview.ru.md).
- ❌ Свой протокол поверх обмена там, где подходит [TLS](../09-tls/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | идея Диффи — Хеллмана, X25519, KDF, человек посередине |
| [2. Продвинутая теория](advanced.ru.md) | аутентифицированный обмен, прямая секретность, транскрипт |
| [3. Экспертная теория](expert.ru.md) | группы и кривые, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 07-key-exchange level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 07-key-exchange level 6` |

## Связанные материалы

- Пререквизиты: [05 · Асимметричная криптография](../05-asymmetric-encryption/overview.ru.md), [04 · HKDF](../04-password-storage/overview.ru.md)
- Дальше: [08 · PKI и сертификаты](../08-pki-and-certificates/overview.ru.md)
- Где это работает: [компьютерные сети](../../../networks/overview.ru.md), [SSH в Linux](../../../linux/modules/16-security/overview.ru.md)
