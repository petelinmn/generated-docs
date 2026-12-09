---
title: "Симметричное шифрование: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Симметричное шифрование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Почему не ECB

Режим ECB шифрует каждый блок независимо, поэтому одинаковые блоки видны:

```python
import os
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

encryptor = Cipher(algorithms.AES(os.urandom(32)), modes.ECB()).encryptor()
out = encryptor.update(b"A" * 16 + b"A" * 16 + b"B" * 16) + encryptor.finalize()
print(out[:16] == out[16:32], out[:16] == out[32:48])
```

```text
True False
```

## Режимы

| Режим | Целостность | Замечание |
|---|---|---|
| ECB | нет | раскрывает структуру, не использовать |
| CBC | нет | нужен случайный непредсказуемый IV, набивка и отдельный MAC |
| CTR | нет | превращает блочный шифр в потоковый |
| GCM | да | CTR плюс аутентификация |

## Повтор nonce

Это самая опасная ошибка с GCM и ChaCha20-Poly1305: одинаковая пара «ключ, nonce» даёт одинаковый поток, и XOR шифротекстов раскрывает XOR сообщений.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

box = AESGCM(AESGCM.generate_key(128))
nonce = os.urandom(12)                         # reused on purpose
c1 = box.encrypt(nonce, b"attack", None)[:6]
c2 = box.encrypt(nonce, b"defend", None)[:6]
print(xor(c1, c2) == xor(b"attack", b"defend"))
```

```text
True
```

Для GCM повтор к тому же позволяет подделывать теги.

## Связанные данные

AAD привязывает шифротекст к контексту: запись одного пользователя нельзя подставить другому.

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(256))
nonce = os.urandom(12)
sealed = box.encrypt(nonce, b"salary=100", b"user=1")
try:
    box.decrypt(nonce, sealed, b"user=2")
except InvalidTag:
    print("InvalidTag")
```

```text
InvalidTag
```

## Формат записи и ротация ключей

Сохраняй идентификатор ключа и nonce вместе с шифротекстом:

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

keys = {1: AESGCM.generate_key(256)}

def seal(data, key_id):
    nonce = os.urandom(12)
    header = bytes([key_id])
    return header + nonce + AESGCM(keys[key_id]).encrypt(nonce, data, header)

def unseal(blob):
    header, nonce, body = blob[:1], blob[1:13], blob[13:]
    return AESGCM(keys[header[0]]).decrypt(nonce, body, header)

old = seal(b"v1 data", 1)
keys[2] = AESGCM.generate_key(256)              # rotate
new = seal(b"v2 data", 2)
print(unseal(old), unseal(new))
```

```text
b'v1 data' b'v2 data'
```

Заголовок передан как AAD, поэтому подменить его незаметно нельзя.

## Лучшие практики

- Только AEAD.
- Nonce генерирует функция шифрования, а не вызывающий код.
- Ограничивай объём данных на ключ и меняй ключи.

## Частые ошибки

- ❌ Счётчик nonce, сбрасывающийся после перезапуска → ✅ сохранять состояние или брать случайный nonce с новым ключом по расписанию.
- ❌ Показывать пользователю, почему расшифрование не удалось → ✅ одна общая ошибка.
- ❌ Сжимать секрет вместе с чужими данными перед шифрованием → ✅ длина выдаёт содержимое.

## Сравнение с другими треками

В .NET это классы `AesGcm` и `ChaCha20Poly1305`: тег там возвращается отдельным буфером, а не приклеивается к шифротексту.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Секреты в Kubernetes](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)

## Источники

- [cryptography: Symmetric encryption modes](https://cryptography.io/en/latest/hazmat/primitives/symmetric-encryption/)
- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [.NET: AesGcm](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm)
