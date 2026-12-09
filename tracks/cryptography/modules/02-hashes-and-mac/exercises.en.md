---
title: "Exercises: hash functions and MAC"
lang: en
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

# Exercises: hash functions and MAC

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Finding duplicates

**Task:** given a "name — content" dictionary, find groups of files with the same content.

**Expected result:**

```text
[['a.txt', 'c.txt']]
```

<details><summary>Hint</summary>

Group by fingerprint.

</details>

<details><summary>Solution</summary>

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

Comparing fingerprints is cheaper than comparing every pair of files.

</details>

## 2. 🟡 A signed token

**Task:** make a `payload.signature` token and a function that returns the payload only if the signature is correct.

**Expected result:**

```text
user=ann
None
```

<details><summary>Hint</summary>

`base64.urlsafe_b64encode` and `rpartition`.

</details>

<details><summary>Solution</summary>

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

The signature is checked before decoding. In real code add an expiry and use a ready library.

</details>

## 3. 🔴 Proof of inclusion

**Task:** for a Merkle tree of 4 blocks, verify a block using two neighbouring fingerprints.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

For each neighbour you need to know whether it is on the left or on the right.

</details>

<details><summary>Solution</summary>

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

You need `log₂ n` neighbours, not all the blocks.

</details>
