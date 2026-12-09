---
title: "Постквантовая криптография: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Постквантовая криптография: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асимметричная криптография](../05-asymmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Квантового компьютера, способного взломать RSA-2048, пока нет. Но перехваченный сегодня трафик можно сохранить и расшифровать, когда он появится, а замена алгоритмов в больших системах занимает годы.

## Что под угрозой

| Алгоритм | Квантовая атака | Итог |
|---|---|---|
| RSA, DH, ECDH, ECDSA, Ed25519 | Шор | ломаются |
| AES, ChaCha20 | Гровер | стойкость условно уменьшается вдвое в битах |
| SHA-2, SHA-3 | Гровер и поиск коллизий | достаточно длинный выход устойчив |

```python
for bits in (128, 256):
    print(f"AES-{bits}: about 2^{bits // 2} quantum steps")
```

```text
AES-128: about 2^64 quantum steps
AES-256: about 2^128 quantum steps
```

Это оценка сверху в пользу атакующего: алгоритм Гровера плохо распараллеливается. AES-256 даёт большой запас.

## ML-KEM: инкапсуляция ключа

Отправитель по открытому ключу получает общий секрет и шифротекст; получатель извлекает тот же секрет закрытым ключом.

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
public_key = receiver.public_key()

shared, ciphertext = public_key.encapsulate()
print(len(public_key.public_bytes_raw()), len(ciphertext), len(shared))
print(receiver.decapsulate(ciphertext) == shared)
```

```text
1184 1088 32
True
```

## ML-DSA: подпись

Интерфейс такой же, как у [обычной подписи](../06-digital-signatures/overview.ru.md).

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import mldsa

key = mldsa.MLDSA65PrivateKey.generate()
signature = key.sign(b"firmware 2.0")
print(len(key.public_key().public_bytes_raw()), len(signature))
key.public_key().verify(signature, b"firmware 2.0")
try:
    key.public_key().verify(signature, b"firmware 2.1")
except InvalidSignature:
    print("tampered")
```

```text
1952 3309
tampered
```

## Ошибки новичка

- ❌ «Квантовых компьютеров нет, можно не думать» → ✅ учитывать срок секретности данных.
- ❌ «Нужно заменить и AES» → ✅ срочнее всего асимметричная часть.
- ❌ Путать постквантовую криптографию с квантовой → ✅ первая работает на обычном оборудовании.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Обмен ключами](../07-key-exchange/overview.ru.md)

## Источники

- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [cryptography: ML-KEM](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mlkem/)
- [cryptography: ML-DSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mldsa/)
