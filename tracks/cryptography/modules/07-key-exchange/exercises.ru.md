---
title: "Упражнения: обмен ключами"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: обмен ключами

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Зашифрованное сообщение

**Задача:** после обмена X25519 и HKDF зашифруй сообщение на одной стороне и расшифруй на другой.

**Ожидаемый результат:**

```text
b'hello bob'
```

<details><summary>Подсказка</summary>

`AESGCM` и ключ из HKDF.

</details>

<details><summary>Решение</summary>

```python
import os
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def derive(private_key, peer):
    return HKDF(hashes.SHA256(), 32, None, b"ex1").derive(private_key.exchange(peer))

alice, bob = x25519.X25519PrivateKey.generate(), x25519.X25519PrivateKey.generate()
nonce = os.urandom(12)
box = AESGCM(derive(alice, bob.public_key())).encrypt(nonce, b"hello bob", None)
print(AESGCM(derive(bob, alice.public_key())).decrypt(nonce, box, None))
```

```text
b'hello bob'
```

Nonce не секретен и передаётся вместе с шифротекстом.

</details>

## 2. 🟡 Короткий код проверки

**Задача:** получи из транскрипта шестизначный код, который собеседники могут сравнить голосом. Покажи, что при посреднике коды расходятся.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Хешируй два открытых ключа в фиксированном порядке.

</details>

<details><summary>Решение</summary>

```python
import hashlib
from cryptography.hazmat.primitives.asymmetric import x25519

def code(a, b):
    data = b"".join(sorted([a.public_bytes_raw(), b.public_bytes_raw()]))
    return f"{int.from_bytes(hashlib.sha256(data).digest()[:4], 'big') % 10**6:06d}"

alice, bob, mallory = (x25519.X25519PrivateKey.generate().public_key() for _ in range(3))
honest = code(alice, bob) == code(bob, alice)
attacked = code(alice, mallory) == code(mallory, bob)
print(honest, attacked)
```

```text
True False
```

Так сверяют ключи в мессенджерах. Совпадение при атаке возможно с вероятностью около одной миллионной на попытку; чтобы посредник не подбирал ключи заранее, настоящие протоколы сначала фиксируют обязательство.

</details>

## 3. 🔴 Взлом маленькой группы

**Задача:** по `p = 23`, `g = 5`, `A = 8`, `B = 19` найди общий секрет перебором.

**Ожидаемый результат:**

```text
6 2
```

<details><summary>Подсказка</summary>

Найди `a`, для которого `g^a ≡ A`.

</details>

<details><summary>Решение</summary>

```python
def crack(p, g, A, B):
    a = next(x for x in range(1, p) if pow(g, x, p) == A)
    return a, pow(B, a, p)

print(*crack(23, 5, 8, 19))
```

```text
6 2
```

Время перебора растёт с `p` экспоненциально от числа бит; настоящие группы имеют тысячи бит.

</details>
