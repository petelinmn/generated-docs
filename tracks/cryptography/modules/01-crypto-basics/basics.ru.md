---
title: "Основы криптографии: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Основы криптографии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** байты и строки в Python · **Время:** ~1 ч

## Зачем это нужно

Данные идут по чужим сетям и лежат на чужих дисках. Нужно, чтобы их не прочитали и не изменили.

| Свойство | Вопрос | Чем достигается |
|---|---|---|
| конфиденциальность | кто может прочитать? | шифрование |
| целостность | не изменили ли? | MAC, подпись, AEAD |
| подлинность | кто отправил? | MAC, подпись, сертификаты |
| неотказуемость | можно ли отрицать отправку? | цифровая подпись |

## Три разные операции

```python
import base64
import hashlib

data = b"card=4111"
encoded = base64.b64encode(data)
print(encoded, base64.b64decode(encoded))
print(hashlib.sha256(data).hexdigest()[:32])
```

```text
b'Y2FyZD00MTEx' b'card=4111'
c4391dbf1a3e98b112af757abec5e24f
```

| Операция | Ключ | Обратима | Для чего |
|---|---|---|---|
| кодирование | нет | да, кем угодно | передать байты текстом |
| хеширование | нет | нет | отпечаток данных |
| шифрование | есть | да, с ключом | скрыть содержимое |

## Принцип Керкгоффса

Считай, что атакующий знает алгоритм и код. Секретным должен быть только ключ. Открытые алгоритмы вроде AES годами проверяются всем миром.

## Случайность

Модуль `random` предсказуем: зная состояние, можно повторить все значения.

```python
import random

random.seed(1234)
first = [random.randrange(100) for _ in range(5)]
random.seed(1234)
print(first == [random.randrange(100) for _ in range(5)])
```

```text
True
```

Для секретов есть `secrets`:

```python
import secrets
import string

token = secrets.token_urlsafe(32)
password = "".join(secrets.choice(string.ascii_letters + string.digits) for _ in range(16))
print(len(token), len(password), len(secrets.token_hex(16)))
```

```text
43 16 32
```

## Ошибки новичка

- ❌ «Данные в Base64, значит скрыты» → ✅ это только формат записи.
- ❌ `random.randint` для кода подтверждения → ✅ `secrets.randbelow`.
- ❌ Секретный «свой алгоритм» → ✅ стандартный алгоритм и секретный ключ.

## Связанные материалы

- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [Python: base64](https://docs.python.org/3/library/base64.html)
