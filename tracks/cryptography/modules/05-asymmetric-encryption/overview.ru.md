---
title: "Асимметричная криптография"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 05-asymmetric-encryption
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Асимметричная криптография

🌐 **Русский** · [English](overview.en.md)

## Коротко

В асимметричной криптографии ключей два: открытый можно раздавать всем, закрытый остаётся у владельца. Зашифрованное открытым ключом расшифрует только владелец закрытого. Это решает проблему передачи общего секрета, но работает медленно и с маленькими сообщениями, поэтому на практике шифрование гибридное: данные — симметричным ключом, а сам ключ — асимметрично.

## Ключевые идеи

- Открытый ключ не секретен, но должен быть подлинным.
- RSA шифрует только короткие сообщения и только с набивкой OAEP.
- Эллиптические кривые дают ту же стойкость при гораздо меньших ключах.
- Большие данные шифруют гибридной схемой.
- HPKE — готовый стандарт гибридного шифрования.
- Шифрование открытым ключом не говорит, кто отправитель.
- Достаточно мощный квантовый компьютер сломал бы и RSA, и эллиптические кривые.

## Минимальный пример

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
public_key = private_key.public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

ciphertext = public_key.encrypt(b"session key", oaep)
print(len(ciphertext))
print(private_key.decrypt(ciphertext, oaep))
```

```text
256
b'session key'
```

## Когда применять, а когда нет

- ✅ Отправить секрет тому, с кем нет общего ключа.
- ✅ Шифрование в сторону получателя: резервные копии, файлы, сообщения (через HPKE).
- ❌ Шифрование больших данных напрямую.
- ❌ Своя схема там, где подходит [TLS](../09-tls/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пара ключей, RSA-OAEP, ограничения, хранение ключей |
| [2. Продвинутая теория](advanced.ru.md) | эллиптические кривые, гибридное шифрование, HPKE, подлинность ключей |
| [3. Экспертная теория](expert.ru.md) | математика RSA, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 05-asymmetric-encryption level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 05-asymmetric-encryption level 6` |

## Связанные материалы

- Пререквизиты: [03 · Симметричное шифрование](../03-symmetric-encryption/overview.ru.md)
- Дальше: [06 · Цифровые подписи](../06-digital-signatures/overview.ru.md)
- Ключи на практике: [безопасность Linux (SSH)](../../../linux/modules/16-security/overview.ru.md)
- Математика: [теория чисел](../../../theory-of-computation/modules/05-number-theory/overview.ru.md) (модульная арифметика, RSA в миниатюре)
