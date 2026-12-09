---
title: "Прикладные протоколы: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Прикладные протоколы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Double Ratchet

Протокол Signal соединяет симметричный храповик с храповиком Диффи — Хеллмана: время от времени в корневой ключ подмешивается новый обмен. После этого атакующий, укравший прежнее состояние, снова перестаёт читать переписку.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def mix(root, private_key, peer):
    return HKDF(hashes.SHA256(), 32, root, b"ratchet").derive(private_key.exchange(peer))

stolen_root = bytes(32)                    # the attacker has the current state
alice, bob = x25519.X25519PrivateKey.generate(), x25519.X25519PrivateKey.generate()

alice_root = mix(stolen_root, alice, bob.public_key())
bob_root = mix(stolen_root, bob, alice.public_key())
attacker = x25519.X25519PrivateKey.generate()
print(alice_root == bob_root, mix(stolen_root, attacker, bob.public_key()) == alice_root)
```

```text
True False
```

Начальный секрет с собеседником, который не в сети, даёт X3DH, а в постквантовом варианте — PQXDH: получатель заранее публикует набор открытых ключей.

## Группы

Попарное шифрование плохо растёт с числом участников. MLS (Messaging Layer Security, RFC 9420) строит групповой ключ на дереве: добавление и удаление участника требуют порядка `log n` операций.

## Схема Шамира: k из n

Секрет — свободный член случайного многочлена степени `k − 1`, доли — его точки. Любые `k` точек восстанавливают многочлен, `k − 1` не дают ничего.

```python
import secrets

P = 2**127 - 1                             # a prime larger than the secret

def split(secret, threshold, parts):
    coefficients = [secret] + [secrets.randbelow(P) for _ in range(threshold - 1)]
    def f(x):
        return sum(c * pow(x, i, P) for i, c in enumerate(coefficients)) % P
    return [(x, f(x)) for x in range(1, parts + 1)]

def join(shares):
    secret = 0
    for x_i, y_i in shares:
        weight = 1
        for x_j, _ in shares:
            if x_j != x_i:
                weight = weight * x_j * pow(x_j - x_i, -1, P) % P
        secret = (secret + y_i * weight) % P
    return secret

shares = split(123456789, threshold=3, parts=5)
print(join(shares[:3]), join([shares[0], shares[2], shares[4]]))
print(join(shares[:2]) == 123456789)
```

```text
123456789 123456789
False
```

## Обязательства

Сначала публикуют обязательство, позже раскрывают значение. Оно должно скрывать значение и не давать подменить его.

```python
import hashlib
import hmac
import secrets

def commit(value):
    opening = secrets.token_bytes(32)
    return hmac.digest(opening, value, "sha256"), opening

def check(commitment, value, opening):
    return hmac.compare_digest(commitment, hmac.digest(opening, value, "sha256"))

commitment, opening = commit(b"heads")     # published before the coin is tossed
print(check(commitment, b"heads", opening), check(commitment, b"tails", opening))
```

```text
True False
```

## Лучшие практики

- Брать проверенные реализации Signal Protocol или MLS.
- Давать пользователям сверять отпечатки и сообщать о смене ключа.
- Проверять восстановление из долей до того, как оно понадобится.

## Частые ошибки

- ❌ Резервная копия переписки без шифрования на ключе пользователя → ✅ она обходит всё сквозное шифрование.
- ❌ Порог 1 из n «для удобства» → ✅ это просто n копий секрета.
- ❌ Обязательство от значения из малого набора без случайности → ✅ добавить случайность.

## Сравнение с другими треками

Идея порога знакома по [распределённым системам](../../../system-design/overview.ru.md): кворум терпит отказ части участников, а разделение секрета — ещё и их нечестность в пределах порога.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Постквантовая криптография](../12-post-quantum/overview.ru.md)

## Источники

- [Signal: X3DH](https://signal.org/docs/specifications/x3dh/)
- [Signal: PQXDH](https://signal.org/docs/specifications/pqxdh/)
- [RFC 9420: Messaging Layer Security](https://www.rfc-editor.org/rfc/rfc9420)
