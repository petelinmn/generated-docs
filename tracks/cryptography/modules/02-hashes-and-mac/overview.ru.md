---
title: "Хеш-функции и коды аутентичности"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 02-hashes-and-mac
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Хеш-функции и коды аутентичности

🌐 **Русский** · [English](overview.en.md)

## Коротко

Криптографическая хеш-функция превращает данные любой длины в отпечаток фиксированной длины, по которому нельзя восстановить данные и под который нельзя подобрать другие. Отпечаток показывает, что данные не изменились случайно. Против злоумышленника нужен ключ: HMAC подтверждает, что сообщение создал тот, кто знает секрет.

## Ключевые идеи

- Стойкий хеш: нельзя найти прообраз, второй прообраз и коллизию.
- Изменение одного бита входа меняет около половины бит результата.
- Коллизию для `n`-битного хеша ищут примерно за `2^(n/2)` попыток.
- MD5 и SHA-1 для защиты не годятся: коллизии строятся на практике.
- Хеш без ключа не защищает от подмены: атакующий пересчитает его.
- HMAC — стандартный способ получить MAC из хеша.
- Коды аутентичности сравнивают функцией `hmac.compare_digest`.

## Минимальный пример

```python
import hashlib
import hmac

message = b"amount=100"
print(hashlib.sha256(message).hexdigest()[:16])

key = b"k" * 32
tag = hmac.new(key, message, hashlib.sha256).digest()
print(hmac.compare_digest(tag, hmac.digest(key, message, "sha256")))
print(hmac.compare_digest(tag, hmac.digest(key, b"amount=900", "sha256")))
```

```text
e95a8448fe0cd731
True
False
```

## Когда применять, а когда нет

- ✅ SHA-256 — проверка целостности файла по отпечатку из доверенного источника.
- ✅ HMAC — подпись вебхуков, cookie, ссылок.
- ❌ Быстрый хеш для паролей: нужны [Argon2id, scrypt или PBKDF2](../04-password-storage/overview.ru.md).
- ❌ `hash(key + message)` вместо HMAC.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | свойства хеша, SHA-256, файлы, HMAC |
| [2. Продвинутая теория](advanced.ru.md) | парадокс дней рождения, проверка вебхука, replay, дерево Меркла |
| [3. Экспертная теория](expert.ru.md) | конструкции, удлинение сообщения, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 02-hashes-and-mac level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 02-hashes-and-mac level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы криптографии](../01-crypto-basics/overview.ru.md)
- Дальше: [03 · Симметричное шифрование](../03-symmetric-encryption/overview.ru.md)
- Хеши в структурах данных (другая задача): [хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)
- [Византийские сбои](../../../distributed-systems/modules/15-byzantine-faults/overview.ru.md)
