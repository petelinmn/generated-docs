---
title: "Прикладные протоколы"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 13-protocols
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Прикладные протоколы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Из примитивов собирают протоколы с более сильными свойствами: переписка, которую не читает даже сервер; секрет, разделённый между несколькими людьми; доказательство знания без раскрытия самого знания. Здесь — идеи этих конструкций на маленьких учебных примерах.

## Ключевые идеи

- Сквозное шифрование: ключи есть только у участников.
- «Храповик» меняет ключи с каждым сообщением.
- Разделение секрета: восстановить можно только вместе.
- Обязательство фиксирует выбор, не раскрывая его.
- Доказательство с нулевым разглашением убеждает, не сообщая секрет.
- Готовые протоколы и библиотеки надёжнее самодельных.

## Минимальный пример

```python
import os

def split(secret, parts):
    shares = [os.urandom(len(secret)) for _ in range(parts - 1)]
    last = secret
    for share in shares:
        last = bytes(a ^ b for a, b in zip(last, share))
    return shares + [last]

def join(shares):
    result = bytes(len(shares[0]))
    for share in shares:
        result = bytes(a ^ b for a, b in zip(result, share))
    return result

shares = split(b"launch-code", 3)
print(join(shares), join(shares[:2]) == b"launch-code")
```

```text
b'launch-code' False
```

## Когда применять, а когда нет

- ✅ Мессенджер или обмен документами, где сервер не должен читать содержимое.
- ✅ Разделение резервного ключа между несколькими хранителями.
- ❌ Самодельный мессенджерный протокол вместо проверенного.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сквозное шифрование, храповик, простое разделение секрета |
| [2. Продвинутая теория](advanced.ru.md) | Double Ratchet, X3DH, MLS, схема Шамира, обязательства |
| [3. Экспертная теория](expert.ru.md) | доказательство Шнорра, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 13-protocols level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 13-protocols level 6` |

## Связанные материалы

- Пререквизиты: [07 · Обмен ключами](../07-key-exchange/overview.ru.md), [10 · Управление ключами](../10-key-management/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- Распределённые системы: [архитектура и system design](../../../system-design/overview.ru.md)
