---
title: "Хранение паролей и вывод ключей"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 04-password-storage
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Хранение паролей и вывод ключей

🌐 **Русский** · [English](overview.en.md)

## Коротко

Пароли не шифруют и не хешируют обычным SHA-256. Их пропускают через намеренно медленную и требовательную к памяти функцию с уникальной солью — Argon2id, scrypt или PBKDF2, — чтобы перебор украденной базы был дорогим. Для получения ключей из уже случайного секрета нужна другая, быстрая функция — HKDF.

## Ключевые идеи

- База с хешами должна оставаться полезной атакующему как можно меньше даже после кражи.
- Соль уникальна для каждого пароля и не секретна.
- Стоимость задаётся параметрами и повышается со временем.
- Argon2id — первый выбор; scrypt и PBKDF2 — когда он недоступен или нужна сертификация.
- Параметры и соль хранятся вместе с хешем.
- Перец (pepper) — общий секрет вне базы, дополнительный слой.
- HKDF — для ключей из случайного материала, но не из паролей.

## Минимальный пример

```python
import os
from cryptography.exceptions import InvalidKey
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

kdf = Argon2id(salt=os.urandom(16), length=32, iterations=2, lanes=1, memory_cost=19456)
record = kdf.derive_phc_encoded(b"correct horse")
print(record.split("$")[1:4])

Argon2id.verify_phc_encoded(b"correct horse", record)
try:
    Argon2id.verify_phc_encoded(b"wrong", record)
except InvalidKey:
    print("rejected")
```

```text
['argon2id', 'v=19', 'm=19456,t=2,p=1']
rejected
```

## Когда применять, а когда нет

- ✅ Argon2id для паролей пользователей.
- ✅ HKDF, чтобы получить несколько ключей из одного случайного секрета.
- ❌ SHA-256, даже с солью, для паролей.
- ❌ Своя схема входа там, где можно взять внешнего провайдера или готовую библиотеку фреймворка.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | соль, scrypt, PBKDF2, Argon2id, проверка пароля |
| [2. Продвинутая теория](advanced.ru.md) | параметры, обновление хешей, перец, правила паролей, HKDF |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 04-password-storage level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 04-password-storage level 6` |

## Связанные материалы

- Пререквизиты: [02 · Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)
- Дальше: [05 · Асимметричная криптография](../05-asymmetric-encryption/overview.ru.md)
- Аутентификация в приложениях: [архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md), [безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md)
- [Безопасность интерфейса на Blazor](../../../blazor/modules/18-security/overview.ru.md)
- [Идентификация · Пароли и многофакторная аутентификация](../../../identity/modules/02-passwords-and-mfa/overview.ru.md)
