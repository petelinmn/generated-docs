---
title: "Exercises: digital signatures"
lang: en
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

# Exercises: digital signatures

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Several trusted keys

**Task:** verify a signature against a set of keys, choosing the key by identifier; an unknown identifier means refusal.

**Expected result:**

```text
True False False
```

<details><summary>Hint</summary>

A dictionary `id → public key`.

</details>

<details><summary>Solution</summary>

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

The identifier only selects among keys already trusted: a key itself must not be accepted from a message.

</details>

## 2. 🟡 Replay protection

**Task:** accept a signed command once and only within 60 seconds.

**Expected result:**

```text
ok
replayed
expired
bad signature
```

<details><summary>Hint</summary>

Sign a unique number and the time together with the command.

</details>

<details><summary>Solution</summary>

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

The time window limits how many numbers have to be remembered.

</details>

## 3. 🔴 Unambiguous encoding

**Task:** write an encoding of a list of fields in which different lists always give different bytes.

**Expected result:**

```text
False False
['alice', 'admin']
```

<details><summary>Hint</summary>

Write the length before every field.

</details>

<details><summary>Solution</summary>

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

A separator such as `:` works only if it cannot occur inside a field; a length prefix does not depend on the content.

</details>
