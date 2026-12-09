---
title: "Хеш-функции и MAC: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Хеш-функции и MAC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Парадокс дней рождения

Найти коллизию намного проще, чем прообраз. Для укороченного до 24 бит хеша достаточно тысяч попыток, а не миллионов:

```python
import hashlib

seen = {}
i = 0
while True:
    short = hashlib.sha256(str(i).encode()).digest()[:3]     # 24 bits
    if short in seen:
        break
    seen[short] = i
    i += 1
print(500 < i < 20_000, seen[short] != i)
```

```text
True True
```

Поэтому `n`-битный хеш даёт лишь `n/2` бит стойкости к коллизиям, и отпечатки не стоит укорачивать без расчёта.

## Проверка вебхука

Подписывают тело запроса вместе с отметкой времени: так старый запрос нельзя отправить повторно позже.

```python
import hmac

SECRET = b"demo-secret"

def sign(body, timestamp):
    return hmac.new(SECRET, f"{timestamp}.".encode() + body, "sha256").hexdigest()

def verify(body, timestamp, signature, now, tolerance=300):
    if abs(now - timestamp) > tolerance:
        return False
    return hmac.compare_digest(sign(body, timestamp), signature)

signature = sign(b'{"paid":true}', 1000)
print(verify(b'{"paid":true}', 1000, signature, now=1100))
print(verify(b'{"paid":false}', 1000, signature, now=1100))
print(verify(b'{"paid":true}', 1000, signature, now=2000))
```

```text
True
False
False
```

Окно времени ограничивает повтор, но внутри окна нужно ещё помнить идентификаторы обработанных событий.

## Однозначное кодирование

Подписывать склеенные поля опасно:

```python
import hmac
import json

key = b"k" * 32
print(hmac.digest(key, b"ab" + b"c", "sha256") == hmac.digest(key, b"a" + b"bc", "sha256"))

first = json.dumps(["ab", "c"]).encode()
second = json.dumps(["a", "bc"]).encode()
print(hmac.digest(key, first, "sha256") == hmac.digest(key, second, "sha256"))
```

```text
True
False
```

## Дерево Меркла

Хешируют блоки, затем пары отпечатков, пока не останется корень. Чтобы проверить один блок, нужны только `log n` соседних отпечатков. Так устроены Git-подобные хранилища, журналы прозрачности сертификатов и блокчейны.

```python
import hashlib

def h(data):
    return hashlib.sha256(data).digest()

def merkle_root(blocks):
    level = [h(b"\x00" + b) for b in blocks]                 # leaf prefix
    while len(level) > 1:
        if len(level) % 2:
            level.append(level[-1])
        level = [h(b"\x01" + level[i] + level[i + 1]) for i in range(0, len(level), 2)]
    return level[0]

print(merkle_root([b"a", b"b", b"c"]) != merkle_root([b"a", b"b", b"d"]))
```

```text
True
```

Разные префиксы для листьев и узлов не дают выдать узел за блок. Дублирование последнего отпечатка здесь упрощение: в настоящих схемах оно требует дополнительной защиты.

## Лучшие практики

- Для разных назначений — разные ключи.
- Ключ HMAC — не короче выхода хеша, из `secrets`.
- Проверяй подпись по тем байтам, что получил, а не по заново сериализованному объекту.

## Частые ошибки

- ❌ Отпечаток файла с того же сайта, что и файл → ✅ он должен приходить доверенным путём или быть подписан.
- ❌ Подпись без срока действия → ✅ включать время и идентификатор.
- ❌ Использовать `hash()` из Python → ✅ это не криптографический хеш.

## Сравнение с другими треками

В .NET это `SHA256.HashData`, `HMACSHA256.HashData` и `CryptographicOperations.FixedTimeEquals`.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Идемпотентность и надёжность](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Python: hmac](https://docs.python.org/3/library/hmac.html)
- [RFC 2104: HMAC](https://www.rfc-editor.org/rfc/rfc2104)
- [RFC 6962: Certificate Transparency](https://www.rfc-editor.org/rfc/rfc6962)
- [.NET: CryptographicOperations.FixedTimeEquals](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals)
