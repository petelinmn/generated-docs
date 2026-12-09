---
title: "Хранение паролей: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Хранение паролей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Параметры

Минимумы из OWASP Password Storage Cheat Sheet:

| Функция | Минимальные параметры |
|---|---|
| Argon2id | 19 МиБ памяти, 2 прохода, параллелизм 1 |
| scrypt | `N = 2¹⁷`, `r = 8`, `p = 1` (128 МиБ) |
| bcrypt (только старые системы) | фактор не меньше 10, пароль не длиннее 72 байт |
| PBKDF2-HMAC-SHA256 | 600 000 итераций |

Это нижняя граница. Подбирай стоимость на своём оборудовании так, чтобы вход оставался быстрым, а сервер выдерживал пик одновременных входов: память умножается на число параллельных проверок.

## Обновление хешей

Параметры записаны в строке, поэтому их можно повышать постепенно: при успешном входе пароль известен, и хеш пересчитывают.

```python
import os
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

CURRENT = "m=19456,t=2,p=1"

def make(password, iterations=2, memory=19456):
    return Argon2id(salt=os.urandom(16), length=32, iterations=iterations,
                    lanes=1, memory_cost=memory).derive_phc_encoded(password)

def login(password, record):
    Argon2id.verify_phc_encoded(password, record)       # raises InvalidKey on mismatch
    if record.split("$")[3] != CURRENT:
        return make(password)                           # upgrade on successful login
    return record

old = make(b"pw", iterations=1, memory=8192)
new = login(b"pw", old)
print(old.split("$")[3], "->", new.split("$")[3])
```

```text
m=8192,t=1,p=1 -> m=19456,t=2,p=1
```

## Перец

Перец — общий секрет, хранящийся не в базе (хранилище секретов, HSM). Украв только базу, атакующий не сможет перебирать пароли.

```python
import hashlib
import hmac

def peppered(password, salt, pepper):
    mixed = hmac.digest(pepper, password, "sha256")
    return hashlib.pbkdf2_hmac("sha256", mixed, salt, 10_000)    # use 600_000+ in real code

a = peppered(b"pw", b"salt-of-16-bytes", b"pepper-one")
b = peppered(b"pw", b"salt-of-16-bytes", b"pepper-two")
print(a == b)
```

```text
False
```

Перец дополняет соль и медленную функцию, но не заменяет их. Его смена потребует сброса паролей или многослойной схемы.

## Правила для паролей (NIST SP 800-63B-4)

- не менее 15 символов, если пароль — единственный фактор; не менее 8 в составе многофакторного входа;
- разрешать не менее 64 символов, пробелы и Unicode;
- не требовать «цифру и спецсимвол»;
- не заставлять менять по расписанию, только при признаках утечки;
- проверять по списку распространённых и утёкших паролей.

Кроме хеширования нужны ограничение попыток и второй фактор.

## HKDF: ключи из случайного секрета

HKDF быстро получает из одного случайного секрета несколько независимых ключей; параметр `info` разделяет назначения.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def derive(master, purpose):
    return HKDF(algorithm=hashes.SHA256(), length=32, salt=None, info=purpose).derive(master)

master = bytes(range(32))
print(derive(master, b"encryption") != derive(master, b"mac"))
print(derive(master, b"mac") == derive(master, b"mac"))
```

```text
True
True
```

HKDF не замедляет перебор, поэтому для паролей он не годится.

## Лучшие практики

- Одно и то же сообщение об ошибке для неверного логина и пароля.
- Не писать пароли в логи и трассировки.
- Ограничивать длину входа разумным верхним пределом, чтобы не получить отказ в обслуживании.

## Частые ошибки

- ❌ Быстрый хеш с «тысячей раундов своими руками» → ✅ стандартная функция.
- ❌ Молча обрезать длинный пароль → ✅ принимать целиком или отвергать.
- ❌ Параметры в конфигурации отдельно от хеша → ✅ хранить в записи.

## Сравнение с другими треками

В .NET есть `Rfc2898DeriveBytes.Pbkdf2`; в ASP.NET Core Identity — готовый `PasswordHasher`.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Web API в ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [RFC 5869: HKDF](https://www.rfc-editor.org/rfc/rfc5869)
- [.NET: Rfc2898DeriveBytes.Pbkdf2](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2)
