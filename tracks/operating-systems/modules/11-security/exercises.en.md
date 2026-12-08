---
title: "Exercises: OS protection and security"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: OS protection and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Permissions in octal

**Task:** convert `rwxr-xr-x` into a number.

**Expected result:**

```text
0o755 0o600
```

<details><summary>Hint</summary>

Each character is one bit.

</details>

<details><summary>Solution</summary>

```python
def to_octal(symbolic):
    value = 0
    for i, ch in enumerate(symbolic):
        value = value << 1 | (ch != "-")
    return oct(value)

print(to_octal("rwxr-xr-x"), to_octal("rw-------"))
```

```text
0o755 0o600
```

Groups of three bits give the octal digits.

</details>

## 2. 🟡 Access list

**Task:** implement a check where deny wins.

**Expected result:**

```text
True False False
```

<details><summary>Hint</summary>

No match also means refusal.

</details>

<details><summary>Solution</summary>

```python
def check(acl, user, groups, action):
    matches = [effect for who, act, effect in acl if act == action and who in {user, *groups}]
    return "deny" not in matches and "allow" in matches          # explicit deny wins

acl = [("devs", "read", "allow"), ("devs", "write", "allow"), ("intern", "write", "deny")]
print(check(acl, "intern", ["devs"], "read"), check(acl, "intern", ["devs"], "write"),
      check(acl, "guest", [], "read"))
```

```text
True False False
```

Real systems have subtler entry ordering rules.

</details>

## 3. 🔴 Safe opening

**Task:** allow only files inside the base directory.

**Expected result:**

```text
fine
outside the allowed directory
```

<details><summary>Hint</summary>

Compare resolved paths.

</details>

<details><summary>Solution</summary>

```python
from pathlib import Path
import tempfile

def open_user_file(base, name):
    base = Path(base).resolve()
    target = (base / name).resolve()
    if not target.is_relative_to(base):
        raise PermissionError("outside the allowed directory")
    return target.read_text()

with tempfile.TemporaryDirectory() as d:
    Path(d, "ok.txt").write_text("fine")
    print(open_user_file(d, "ok.txt"))
    try:
        open_user_file(d, "../ok.txt")
    except PermissionError as e:
        print(e)
```

```text
fine
outside the allowed directory
```

If an attacker can modify the directories, further protection against swapping between check and open is needed.

</details>
