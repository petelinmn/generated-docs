---
title: "Атаки и типичные ошибки: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Атаки и типичные ошибки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Оракул набивки (padding oracle)

Сервер расшифровывает CBC и по-разному отвечает на неверную набивку и на всё остальное. Этого достаточно, чтобы восстановить открытый текст, не зная ключа: атакующий подбирает «предыдущий блок», пока набивка не станет верной.

```python
import os
from cryptography.hazmat.primitives import padding
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

KEY = os.urandom(32)

def encrypt(data):
    iv, padder = os.urandom(16), padding.PKCS7(128).padder()
    encryptor = Cipher(algorithms.AES(KEY), modes.CBC(iv)).encryptor()
    return iv, encryptor.update(padder.update(data) + padder.finalize()) + encryptor.finalize()

def padding_is_valid(iv, block):              # all the attacker can ask the "server"
    decryptor = Cipher(algorithms.AES(KEY), modes.CBC(iv)).decryptor()
    plain = decryptor.update(block) + decryptor.finalize()
    unpadder = padding.PKCS7(128).unpadder()
    try:
        unpadder.update(plain) + unpadder.finalize()
        return True
    except ValueError:
        return False

def recover(previous, block):
    middle = bytearray(16)
    for position in range(15, -1, -1):
        pad = 16 - position
        for guess in range(256):
            fake = bytearray(16)
            fake[position] = guess
            for i in range(position + 1, 16):
                fake[i] = middle[i] ^ pad
            if not padding_is_valid(bytes(fake), block):
                continue
            if position == 15:                # rule out an accidental longer padding
                fake[14] ^= 1
                if not padding_is_valid(bytes(fake), block):
                    continue
            middle[position] = guess ^ pad
            break
    return bytes(m ^ p for m, p in zip(middle, previous))

iv, body = encrypt(b"PIN=4821")
print(recover(iv, body[:16]))
```

```text
b'PIN=4821\x08\x08\x08\x08\x08\x08\x08\x08'
```

Лечение: AEAD. Если CBC неизбежен — сначала проверить MAC от шифротекста и отвечать на любую ошибку одинаково.

## Утечка по времени

Сравнение, прекращающееся на первом несовпадении, выполняет тем больше шагов, чем длиннее верное начало.

```python
def naive_equal(a, b):
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return len(a) == len(b), steps

secret = b"4f9a1c"
for guess in (b"000000", b"4f0000", b"4f9a10"):
    print(guess, naive_equal(secret, guess)[1])
```

```text
b'000000' 1
b'4f0000' 3
b'4f9a10' 6
```

Используйте [`hmac.compare_digest`](../02-hashes-and-mac/overview.ru.md).

## Утечка через сжатие

Если секрет и данные атакующего сжимаются вместе, совпадение уменьшает размер. Так работали атаки CRIME и BREACH.

```python
import zlib

SECRET = b"Cookie: session=7Hq2xLp9Vn4T"

def observed_length(reflected):
    return len(zlib.compress(SECRET + b" | query=" + reflected))

right = observed_length(b"session=7Hq2xLp9Vn4T")
wrong = observed_length(b"session=aaaaaaaaaaaa")
print(right < wrong)
```

```text
True
```

## Понижение версии

Посредник мешает согласованию так, чтобы стороны выбрали слабый вариант. Защита — подписывать всё согласование и отключать старые варианты; в [TLS](../09-tls/overview.ru.md) 1.3 это встроено.

## Расширение длины и повтор

`SHA256(secret + message)` позволяет дописать данные без знания секрета — нужен [HMAC](../02-hashes-and-mac/overview.ru.md). А подлинное сообщение можно отправить повторно, если нет номера или срока.

## Лучшие практики

- Высокоуровневые конструкции вместо сборки из примитивов.
- Одна и та же ошибка на любой сбой расшифровки.
- Не сжимать секреты вместе с чужими данными.
- Проверять свой код на тестовых векторах и отрицательных случаях: подмена обязана отвергаться.

## Частые ошибки

- ❌ Подробное «неверная набивка» в ответе API → ✅ общий отказ, детали в логе без секретов.
- ❌ «Атака требует тысяч запросов, это неважно» → ✅ автоматике это секунды.
- ❌ Оставить старый протокол для одного клиента на всех → ✅ изолировать исключение.

## Сравнение с другими треками

Те же принципы действуют в вебе: различимые ответы выдают, какие пользователи существуют.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [OWASP WSTG: Testing for Padding Oracle](https://owasp.org/www-project-web-security-testing-guide/stable/4-Web_Application_Security_Testing/09-Testing_for_Weak_Cryptography/02-Testing_for_Padding_Oracle)
- [Python: hmac.compare_digest](https://docs.python.org/3/library/hmac.html#hmac.compare_digest)
- [RFC 7457: Summarizing Known Attacks on TLS](https://www.rfc-editor.org/rfc/rfc7457)
- [RFC 7507: TLS Fallback SCSV](https://www.rfc-editor.org/rfc/rfc7507)
