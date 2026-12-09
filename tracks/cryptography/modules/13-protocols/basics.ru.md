---
title: "Прикладные протоколы: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Прикладные протоколы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [обмен ключами](../07-key-exchange/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

[TLS](../09-tls/overview.ru.md) защищает путь до сервера, но сервер видит всё. Иногда доверять серверу или одному человеку нельзя.

## Сквозное шифрование

```mermaid
flowchart LR
    A["Alice: encrypts"] --> S["Server: forwards ciphertext"] --> B["Bob: decrypts"]
```

Ключи создаются на устройствах. Слабое место — подлинность открытых ключей: их раздаёт тот же сервер, поэтому участники должны иметь способ сверить отпечатки.

## Симметричный храповик

Из ключа цепочки получают ключ сообщения и следующий ключ цепочки. Обратно вычислить нельзя, поэтому кража текущего состояния не раскрывает прошлые сообщения.

```python
import hmac

def step(chain_key):
    message_key = hmac.digest(chain_key, b"\x01", "sha256")
    next_chain = hmac.digest(chain_key, b"\x02", "sha256")
    return next_chain, message_key

alice = bob = bytes(32)                    # agreed during the key exchange
for number in range(3):
    alice, key_a = step(alice)             # the old chain key is overwritten
    bob, key_b = step(bob)
    print(number, key_a == key_b, key_a.hex()[:8])
```

```text
0 True 3d7afb66
1 True e43cd1fa
2 True 7718295d
```

## Разделение секрета: все из всех

Простейший вариант: случайные доли и их XOR. Нужны все доли; меньше — ничего не известно.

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

## Ошибки новичка

- ❌ Называть сквозным шифрование, где ключи у сервера → ✅ это шифрование в пути и на диске.
- ❌ Разрезать ключ на куски и раздать → ✅ часть ключа раскрывает часть секрета; нужны настоящие доли.
- ❌ Хранить все доли в одном месте → ✅ смысл теряется.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)

## Источники

- [Signal: The Double Ratchet Algorithm](https://signal.org/docs/specifications/doubleratchet/)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
