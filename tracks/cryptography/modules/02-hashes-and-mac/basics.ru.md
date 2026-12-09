---
title: "Хеш-функции и MAC: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Хеш-функции и MAC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы криптографии](../01-crypto-basics/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Нужно понять, изменился ли файл, сообщение или запись — не сравнивая всё содержимое.

## Свойства

| Свойство | Что нельзя найти |
|---|---|
| стойкость к прообразу | данные по отпечатку |
| стойкость ко второму прообразу | другие данные с тем же отпечатком, что у заданных |
| стойкость к коллизиям | любую пару разных данных с одним отпечатком |

## SHA-256

```python
import hashlib

a = hashlib.sha256(b"hello").digest()
b = hashlib.sha256(b"hellp").digest()
print(a.hex()[:16], len(a) * 8)
print(b.hex()[:16])
print(sum((x ^ y).bit_count() for x, y in zip(a, b)))
```

```text
2cf24dba5fb0a30e 256
fdd7585e08c4e2af
131
```

Один изменённый символ — и отличается около половины из 256 бит.

Большие данные подают частями:

```python
import hashlib
import io

h = hashlib.sha256()
for chunk in (b"hello ", b"world"):
    h.update(chunk)
print(h.hexdigest() == hashlib.sha256(b"hello world").hexdigest())

stream = io.BytesIO(b"hello world")            # a file opened in "rb" works the same way
print(hashlib.file_digest(stream, "sha256").hexdigest() == h.hexdigest())
```

```text
True
True
```

## HMAC

Если атакующий может заменить и данные, и отпечаток, хеш не поможет. HMAC зависит от секретного ключа:

```python
import hmac
import secrets

key = secrets.token_bytes(32)

def sign(message):
    return hmac.digest(key, message, "sha256")

def verify(message, tag):
    return hmac.compare_digest(sign(message), tag)

tag = sign(b"user=ann")
print(verify(b"user=ann", tag), verify(b"user=admin", tag))
```

```text
True False
```

MAC не скрывает сообщение: он только защищает его от подмены.

## Ошибки новичка

- ❌ «Захешировали — значит зашифровали» → ✅ хеш не расшифровывается, а MAC не скрывает.
- ❌ Брать MD5 или SHA-1 → ✅ SHA-256 или SHA-3.
- ❌ Сравнивать теги `==` → ✅ `hmac.compare_digest`.

## Связанные материалы

- [Работа с файлами в Python](../../../python/modules/11-files-and-io/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
