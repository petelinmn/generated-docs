---
title: "Основы криптографии: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Основы криптографии: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модель угроз

Четыре вопроса перед выбором средств:

1. Что защищаем (пароли, переписку, деньги) и сколько лет это должно оставаться тайной?
2. Кто атакует: случайный прохожий, сотрудник, провайдер, государство?
3. Что он может: читать сеть, менять сообщения, получить копию базы, выполнить код на сервере?
4. Что считается провалом?

| Угроза | Защита | Чего она не даёт |
|---|---|---|
| прослушивание сети | TLS | защиты на самом сервере |
| кража диска или копии | шифрование хранилища | защиты от работающего приложения с ключом |
| кража базы паролей | медленное хеширование с солью | защиты слабых паролей от перебора |
| подмена сообщения | MAC или подпись | защиты от повторной отправки |

## XOR и одноразовый блокнот

XOR с ключом обратим: повторный XOR восстанавливает данные.

```python
import secrets

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

message = b"attack at dawn"
key = secrets.token_bytes(len(message))
print(xor(xor(message, key), key))
```

```text
b'attack at dawn'
```

Если ключ случаен, не короче сообщения и используется один раз, шифр теоретически невзламываем (одноразовый блокнот). Повторное использование всё разрушает: XOR двух шифротекстов равен XOR двух сообщений.

```python
def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

key = bytes([7, 91, 200, 13, 44, 129])
c1 = xor(b"attack", key)
c2 = xor(b"defend", key)
print(xor(c1, c2) == xor(b"attack", b"defend"))
print(xor(xor(c1, c2), b"attack"))     # knowing one message reveals the other
```

```text
True
b'defend'
```

## Шифрование не даёт целостности

Атакующий может менять биты шифротекста, не зная ключа:

```python
import secrets

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

key = secrets.token_bytes(8)
ciphertext = xor(b"pay=0100", key)
change = xor(b"pay=0100", b"pay=9100")      # attacker knows the format
print(xor(xor(ciphertext, change), key))
```

```text
b'pay=9100'
```

Поэтому используют аутентифицированное шифрование (AEAD) — [модуль 03](../03-symmetric-encryption/overview.ru.md).

## Лучшие практики

- Бери высокоуровневые средства: TLS, AEAD, готовые библиотеки.
- Храни ключи отдельно от данных.
- Заранее продумай замену алгоритма и ротацию ключей.

## Частые ошибки

- ❌ Защищаться от неописанной угрозы → ✅ сначала модель угроз.
- ❌ Ключ в репозитории → ✅ переменные окружения или хранилище секретов.
- ❌ Считать зашифрованное неизменяемым → ✅ проверять целостность.

## Сравнение с другими треками

В .NET криптографический генератор — класс `RandomNumberGenerator`, в браузере и Node.js — `crypto.getRandomValues`.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Секреты в Kubernetes](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)

## Источники

- [OWASP: Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)
- [.NET: RandomNumberGenerator](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.randomnumbergenerator)
- [MDN: Crypto.getRandomValues](https://developer.mozilla.org/en-US/docs/Web/API/Crypto/getRandomValues)
