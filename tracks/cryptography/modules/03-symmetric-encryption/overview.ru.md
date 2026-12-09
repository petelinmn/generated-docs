---
title: "Симметричное шифрование"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 03-symmetric-encryption
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Симметричное шифрование

🌐 **Русский** · [English](overview.en.md)

## Коротко

При симметричном шифровании один и тот же секретный ключ шифрует и расшифровывает. Современный выбор — аутентифицированное шифрование (AEAD), которое одновременно скрывает данные и обнаруживает любое изменение: AES-GCM или ChaCha20-Poly1305. Главное правило эксплуатации: пара «ключ и nonce» не должна повторяться.

## Ключевые идеи

- AES — блочный шифр с блоком 128 бит и ключом 128, 192 или 256 бит.
- Режим определяет, как шифр применяется к длинным данным; ECB раскрывает повторы.
- AEAD возвращает шифротекст с тегом и отвергает изменённые данные.
- Nonce не секретен, но уникален для каждого сообщения с этим ключом.
- Связанные данные (AAD) не шифруются, но защищены от подмены.
- Ключ — случайные байты, а не пароль.
- Для простых задач есть высокоуровневый `Fernet`.

## Минимальный пример

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
nonce = os.urandom(12)                       # new for every message
box = AESGCM(key)

sealed = box.encrypt(nonce, b"secret", b"user=42")
print(len(sealed), box.decrypt(nonce, sealed, b"user=42"))
```

```text
22 b'secret'
```

22 байта — это 6 байт шифротекста и 16 байт тега.

## Когда применять, а когда нет

- ✅ Данные, которые шифрует и читает одна система или стороны с общим ключом.
- ✅ Быстрое шифрование больших объёмов.
- ❌ Передача по сети: используй TLS.
- ❌ Пароли пользователей: их не шифруют, а хешируют медленной функцией.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | AES-GCM, nonce, тег, `Fernet` |
| [2. Продвинутая теория](advanced.ru.md) | режимы, опасность повтора nonce, AAD, формат записи, ротация ключей |
| [3. Экспертная теория](expert.ru.md) | устройство GCM, лимиты, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 03-symmetric-encryption level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 03-symmetric-encryption level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы криптографии](../01-crypto-basics/overview.ru.md), [02 · Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)
- Дальше: [04 · Хранение паролей и вывод ключей](../04-password-storage/overview.ru.md)
- Шифрование в инфраструктуре: [безопасность в облаке](../../../cloud/modules/14-security/overview.ru.md), [безопасность PostgreSQL](../../../postgresql/modules/13-security/overview.ru.md)
