---
title: "Упражнения: цифровые подписи"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: цифровые подписи

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Несколько доверенных ключей

**Задача:** проверь подпись по набору ключей, выбирая ключ по идентификатору; неизвестный идентификатор — отказ.

**Ожидаемый результат:**

```text
True False False
```

<details><summary>Подсказка</summary>

Словарь `id → открытый ключ`.

</details>

<details><summary>Решение</summary>

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

old, new = ed25519.Ed25519PrivateKey.generate(), ed25519.Ed25519PrivateKey.generate()
trusted = {"2025": old.public_key(), "2026": new.public_key()}

def check(key_id, data, signature):
    public_key = trusted.get(key_id)
    if public_key is None:
        return False
    try:
        public_key.verify(signature, data)
        return True
    except InvalidSignature:
        return False

signature = new.sign(b"v2")
print(check("2026", b"v2", signature), check("2025", b"v2", signature), check("1999", b"v2", signature))
```

```text
True False False
```

Идентификатор лишь выбирает из уже доверенных ключей: принимать сам ключ из сообщения нельзя.

</details>

## 2. 🟡 Защита от повтора

**Задача:** принимай подписанную команду один раз и только в течение 60 секунд.

**Ожидаемый результат:**

```text
ok
replayed
expired
bad signature
```

<details><summary>Подсказка</summary>

Подпиши вместе с командой уникальный номер и время.

</details>

<details><summary>Решение</summary>

```python
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

key = ed25519.Ed25519PrivateKey.generate()
seen = set()

def make(command, nonce, now):
    body = json.dumps({"command": command, "nonce": nonce, "time": now}).encode()
    return body, key.sign(body)

def accept(body, signature, now):
    try:
        key.public_key().verify(signature, body)
    except InvalidSignature:
        return "bad signature"
    message = json.loads(body)
    if now - message["time"] > 60:
        return "expired"
    if message["nonce"] in seen:
        return "replayed"
    seen.add(message["nonce"])
    return "ok"

body, signature = make("restart", "n1", now=0)
print(accept(body, signature, now=1))
print(accept(body, signature, now=2))
print(accept(*make("restart", "n2", now=0), now=100))
print(accept(body + b" ", signature, now=1))
```

```text
ok
replayed
expired
bad signature
```

Окно времени ограничивает, сколько номеров нужно помнить.

</details>

## 3. 🔴 Однозначное кодирование

**Задача:** напиши кодирование списка полей, при котором разные списки всегда дают разные байты.

**Ожидаемый результат:**

```text
False False
['alice', 'admin']
```

<details><summary>Подсказка</summary>

Перед каждым полем запиши его длину.

</details>

<details><summary>Решение</summary>

```python
def encode(fields):
    out = b""
    for field in fields:
        data = field.encode()
        out += len(data).to_bytes(4, "big") + data
    return out

def decode(blob):
    fields = []
    while blob:
        size = int.from_bytes(blob[:4], "big")
        fields.append(blob[4:4 + size].decode())
        blob = blob[4 + size:]
    return fields

print(encode(["alice", "admin"]) == encode(["alicea", "dmin"]),
      encode(["a", ""]) == encode(["a"]))
print(decode(encode(["alice", "admin"])))
```

```text
False False
['alice', 'admin']
```

Разделитель вроде `:` подходит, только если он не может встретиться внутри поля; префикс длины не зависит от содержимого.

</details>
