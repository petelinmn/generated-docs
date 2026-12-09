---
title: "Упражнения: хеш-функции и MAC"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Упражнения: хеш-функции и MAC

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Поиск дубликатов

**Задача:** по словарю «имя — содержимое» найди группы файлов с одинаковым содержимым.

**Ожидаемый результат:**

```text
[['a.txt', 'c.txt']]
```

<details><summary>Подсказка</summary>

Группируй по отпечатку.

</details>

<details><summary>Решение</summary>

```python
import hashlib
from collections import defaultdict

def duplicates(files):
    groups = defaultdict(list)
    for name, content in files.items():
        groups[hashlib.sha256(content).digest()].append(name)
    return [names for names in groups.values() if len(names) > 1]

print(duplicates({"a.txt": b"1", "b.txt": b"2", "c.txt": b"1"}))
```

```text
[['a.txt', 'c.txt']]
```

Сравнивать отпечатки дешевле, чем каждую пару файлов.

</details>

## 2. 🟡 Подписанный токен

**Задача:** сделай токен `payload.signature` и функцию, возвращающую payload только при верной подписи.

**Ожидаемый результат:**

```text
user=ann
None
```

<details><summary>Подсказка</summary>

`base64.urlsafe_b64encode` и `rpartition`.

</details>

<details><summary>Решение</summary>

```python
import base64
import hmac

KEY = b"demo-key-for-the-exercise"

def issue(payload):
    body = base64.urlsafe_b64encode(payload.encode()).decode()
    return f"{body}.{hmac.new(KEY, body.encode(), 'sha256').hexdigest()}"

def read(token):
    body, _, signature = token.rpartition(".")
    expected = hmac.new(KEY, body.encode(), "sha256").hexdigest()
    if not hmac.compare_digest(expected.encode(), signature.encode()):
        return None
    return base64.urlsafe_b64decode(body).decode()

token = issue("user=ann")
print(read(token))
forged = base64.urlsafe_b64encode(b"user=admin").decode() + "." + token.split(".")[1]
print(read(forged))
```

```text
user=ann
None
```

Подпись проверяется до декодирования. В настоящем коде добавь срок действия и бери готовую библиотеку.

</details>

## 3. 🔴 Доказательство включения

**Задача:** для дерева Меркла из 4 блоков проверь блок по двум соседним отпечаткам.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Для каждого соседа нужно знать, слева он или справа.

</details>

<details><summary>Решение</summary>

```python
import hashlib

def h(data):
    return hashlib.sha256(data).digest()

def leaf(b):
    return h(b"\x00" + b)

def node(left, right):
    return h(b"\x01" + left + right)

def verify(block, proof, root):
    current = leaf(block)
    for side, sibling in proof:
        current = node(sibling, current) if side == "left" else node(current, sibling)
    return current == root

l = [leaf(b) for b in (b"a", b"b", b"c", b"d")]
root = node(node(l[0], l[1]), node(l[2], l[3]))
proof_for_c = [("right", l[3]), ("left", node(l[0], l[1]))]
print(verify(b"c", proof_for_c, root), verify(b"x", proof_for_c, root))
```

```text
True False
```

Нужно `log₂ n` соседей, а не все блоки.

</details>
