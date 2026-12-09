---
title: "Атаки и типичные ошибки"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 11-attacks-and-pitfalls
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Атаки и типичные ошибки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Криптографию обычно ломают не взломом AES, а ошибками вокруг него: повторенный nonce, расшифровка без проверки подлинности, различимые сообщения об ошибках, слабый генератор случайных чисел. Разбор атак показывает, почему правила из предыдущих модулей именно такие. Примеры атакуют только собственные игрушечные функции.

## Ключевые идеи

- Атакуют самое слабое звено, а это редко алгоритм.
- Повтор nonce разрушает потоковое шифрование.
- Шифрование без аутентификации позволяет менять данные.
- Любое различие в ответах — это информация.
- Случайность должна быть криптографической.
- Старые варианты протокола нужно отключать, а не оставлять «на всякий случай».

## Минимальный пример

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)
ct = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor().update(b"pay=0100")
forged = bytearray(ct)
forged[4] ^= ord("0") ^ ord("9")          # no key needed
print(Cipher(algorithms.AES(key), modes.CTR(nonce)).decryptor().update(bytes(forged)))
```

```text
b'pay=9100'
```

## Когда применять, а когда нет

- ✅ Для ревью кода и проектирования: проверить себя по списку.
- ✅ В учебной среде и в тестах своих систем.
- ❌ Против чужих систем без письменного разрешения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | повтор nonce, ECB, слабая случайность, подмена |
| [2. Продвинутая теория](advanced.ru.md) | padding oracle, утечка через сжатие и время, понижение версии |
| [3. Экспертная теория](expert.ru.md) | повтор k в ECDSA, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 11-attacks-and-pitfalls level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 11-attacks-and-pitfalls level 6` |

## Связанные материалы

- Пререквизиты: [03 · Симметричное шифрование](../03-symmetric-encryption/overview.ru.md), [06 · Цифровые подписи](../06-digital-signatures/overview.ru.md)
- Дальше: [12 · Постквантовая криптография](../12-post-quantum/overview.ru.md)
- Атаки на приложения: [безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md)
