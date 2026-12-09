---
title: "Упражнения: симметричное шифрование"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: симметричное шифрование

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Запечатать и вскрыть

**Задача:** напиши `seal(key, data)`, возвращающую `nonce + шифротекст`, и `unseal(key, blob)`.

**Ожидаемый результат:**

```text
b'hello'
```

<details><summary>Подсказка</summary>

Nonce занимает первые 12 байт.

</details>

<details><summary>Решение</summary>

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def seal(key, data):
    nonce = os.urandom(12)
    return nonce + AESGCM(key).encrypt(nonce, data, None)

def unseal(key, blob):
    return AESGCM(key).decrypt(blob[:12], blob[12:], None)

key = AESGCM.generate_key(256)
print(unseal(key, seal(key, b"hello")))
```

```text
b'hello'
```

Вызывающий код не управляет nonce, поэтому не может повторить его по ошибке.

</details>

## 2. 🟡 Конвертное шифрование

**Задача:** зашифруй данные случайным ключом данных, а его — главным ключом. Смени главный ключ без перешифрования данных.

**Ожидаемый результат:**

```text
b'big payload' True
```

<details><summary>Подсказка</summary>

При смене главного ключа перешифровывается только ключ данных.

</details>

<details><summary>Решение</summary>

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def seal(key, data):
    nonce = os.urandom(12)
    return nonce + AESGCM(key).encrypt(nonce, data, None)

def unseal(key, blob):
    return AESGCM(key).decrypt(blob[:12], blob[12:], None)

master = AESGCM.generate_key(256)
data_key = AESGCM.generate_key(256)
record = {"key": seal(master, data_key), "body": seal(data_key, b"big payload")}

new_master = AESGCM.generate_key(256)
body_before = record["body"]
record["key"] = seal(new_master, unseal(master, record["key"]))

print(unseal(unseal(new_master, record["key"]), record["body"]), record["body"] == body_before)
```

```text
b'big payload' True
```

Ротация затрагивает только маленький зашифрованный ключ.

</details>

## 3. 🔴 Фрагменты без перестановок

**Задача:** зашифруй список фрагментов так, чтобы перестановка и отсечение последнего обнаруживались.

**Ожидаемый результат:**

```text
ok
reordered: InvalidTag
truncated: InvalidTag
```

<details><summary>Подсказка</summary>

Помести в AAD номер фрагмента и признак последнего.

</details>

<details><summary>Решение</summary>

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(256))           # one key per file

def aad(i, last):
    return i.to_bytes(8, "big") + bytes([last])

def nonce(i):
    return i.to_bytes(12, "big")                 # safe: the key is used for one file

def seal(chunks):
    return [box.encrypt(nonce(i), c, aad(i, i == len(chunks) - 1)) for i, c in enumerate(chunks)]

def unseal(parts):
    return [box.decrypt(nonce(i), p, aad(i, i == len(parts) - 1)) for i, p in enumerate(parts)]

parts = seal([b"one", b"two", b"three"])
print("ok" if unseal(parts) == [b"one", b"two", b"three"] else "bad")
for name, damaged in (("reordered", [parts[1], parts[0], parts[2]]), ("truncated", parts[:2])):
    try:
        unseal(damaged)
    except InvalidTag:
        print(f"{name}: InvalidTag")
```

```text
ok
reordered: InvalidTag
truncated: InvalidTag
```

Счётчик в качестве nonce допустим только потому, что для каждого файла создаётся новый ключ.

</details>
